// SPDX-License-Identifier: AGPL-3.0-only
using Motif;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System.Text.Json;

record Song(string RelativeFile);
record Clip(Song Song,int Ms,int InMs=0,int SourceMs=0,float FadeIn=0,float FadeOut=0);
record Set(Guid Id,Clip[] Audio,int StartMs=0);
record Catalog(int Version,Set[] Sets);

static class Compiler {
    public const int Rate=44100;
    // Round absolute positions once so many short cuts cannot accumulate drift.
    public static long Frames(long ms)=>(ms*Rate+500)/1000;
    static string Resolve(string root,string name){
        if(string.IsNullOrWhiteSpace(name)||Path.IsPathRooted(name)||name.Contains(':'))
            throw new InvalidDataException("Expected a relative library path.");
        var file=Path.GetFullPath(name,root);
        var rel=Path.GetRelativePath(root,file);
        var current=root;
        foreach(var part in rel.Split(Path.DirectorySeparatorChar)){
            if(part==".."||Path.IsPathRooted(part))throw new InvalidDataException("Outside the library.");
            current=Path.Combine(current,part);
            if(File.GetAttributes(current).HasFlag(FileAttributes.ReparsePoint))
                throw new InvalidDataException("Linked files are unsupported.");
        }
        return file;
    }
    public static int Render(Set set,string library,string output,CancellationToken token){
        if(set.Audio is not {Length:>0})throw new InvalidDataException("This set has no music.");
        var root=Path.GetFullPath(library);
        var temp=output+"."+Guid.NewGuid()+".partial";
        int at=0;
        int start=set.StartMs;
        if(start<0)throw new InvalidDataException("Select a position within the soundtrack.");
        long total=set.Audio.Sum(x=>(long)(x?.Ms??0));
        if(total>3600000)throw new InvalidDataException("A PlayerSync soundtrack can be up to one hour long.");
        if(total<=start)throw new InvalidDataException("Check soundtrack length and start position.");
        long written=0,target=2*Frames(total-start);
        try{
            using(var writer=new WaveFileWriter(temp,new WaveFormat(Rate,16,2))){
                var buffer=new float[8192];
                foreach(var c in set.Audio){
                    token.ThrowIfCancellationRequested();
                    if(c?.Song==null||c.InMs<0||c.Ms<=0||c.SourceMs<0||
                       !float.IsFinite(c.FadeIn)||!float.IsFinite(c.FadeOut)||c.FadeIn<0||c.FadeOut<0||
                       c.FadeIn>c.Ms/1000f||c.FadeOut>c.Ms/1000f)
                        throw new InvalidDataException("Invalid clip or fade.");
                    int end=checked(c.InMs+c.Ms),next=checked(at+c.Ms);
                    if(next>3600000)throw new InvalidDataException("A PlayerSync soundtrack can be up to one hour long.");
                    if(next<=start){at=next;continue;}
                    var file=Resolve(root,c.Song.RelativeFile);
                    if((c.SourceMs!=0&&end>c.SourceMs)||end>Sound.Length(file))
                        throw new InvalidDataException("Clip extends past the source.");
                    var mix=new Mix(0,"",file,c.Ms/1000f,c.InMs/1000f,c.Ms,false,end){FadeIn=c.FadeIn,FadeOut=c.FadeOut};
                    using var score=new Score(mix,false);
                    ISampleProvider audio=score;
                    if(audio.WaveFormat.Channels==1)audio=new MonoToStereoSampleProvider(audio);
                    if(audio.WaveFormat.SampleRate!=Rate)audio=new WdlResamplingSampleProvider(audio,Rate);
                    long left=2*(Frames(next)-Frames(at));
                    // Decode the first partial clip from its trim point so the
                    // resampler and fades keep their original phase.
                    long skip=2*Math.Max(0,Frames(start)-Frames(at));
                    while(left>0){
                        token.ThrowIfCancellationRequested();
                        int want=(int)Math.Min(buffer.Length,left),n=audio.Read(buffer,0,want);
                        if(n==0){
                            if(left>4)throw new InvalidDataException("Unexpected end of decoded audio.");
                            Array.Clear(buffer,0,want);n=want;
                        }
                        int offset=(int)Math.Min(skip,n);
                        skip-=offset;
                        int count=(int)Math.Min(n-offset,target-written);
                        if(count>0)writer.WriteSamples(buffer,offset,count);
                        written+=count;
                        left-=n;
                    }
                    at=next;
                    if(at==total){
                        // Duration and absolute endpoints can round one frame apart.
                        long expected=2*Frames(at-start);
                        if(written<expected)writer.WriteSamples(new float[2],0,2);
                    }
                }
            }
            token.ThrowIfCancellationRequested();

            File.Move(temp,output);
            return at-start;
        }finally{File.Delete(temp);}
    }
    static void Main(string[] args){
        if(args.Length==1&&args[0]=="--test"){Checks.Run();return;}
        if(args.Length==2&&args[0]=="--demo"){Checks.DemoSet(args[1]);return;}
        if(args.Length!=4)throw new ArgumentException("sets.json set-guid music-root new-output.wav");
        var id=Guid.Parse(args[1]);
        var catalog=JsonSerializer.Deserialize<Catalog>(File.ReadAllText(args[0]))!;
        if(catalog.Version!=1||id==Guid.Empty)throw new InvalidDataException("Unsupported set catalog or ID.");
        var set=catalog.Sets.Single(s=>s.Id==id);
        using var cancel=new CancellationTokenSource();
        Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;cancel.Cancel();};
        Console.WriteLine(Render(set,args[2],args[3],cancel.Token));
    }
}
