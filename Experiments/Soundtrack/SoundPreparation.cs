// SPDX-License-Identifier: AGPL-3.0-only
#nullable disable
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

// Rendering, file staging and upload observation run off-thread. Penumbra, validation, redraw and teardown stay on the game thread.
sealed class SoundPreparation(string root,Func<Guid> context,Func<Guid,string,Dictionary<string,string>,int> add,
    Func<Guid,string,int> remove,Func<string,string> resolve,Action redraw,Func<string> modDirectory){
    readonly string journal=Path.Combine(root,"active");
    static readonly string[] names=["beam.tmb","smirk.tmb","preload.tmb","match.scd","set.scd","mix.wav","mix.wav.partial","mix.ogg"];
    Guid collection,token;
    string Tag=>"Motif.Sound."+token.ToString("N");
    string Folder=>Path.Combine(root,token.ToString("N"));
    string mods,logPath;
    string Published=>Path.Combine(mods,"Motif-Soundtrack-"+token.ToString("N"));
    public Func<bool> SlotsPending {get;set;}
    // PlayerSync may ignore PAPs outside the mod root. Keep each bound copy
    // alongside this session's published audio, never inside the source pack.
    public string ReplacementPath(Guid owner,Guid id){
        if(!Ready||owner!=collection||owner!=context()||id==Guid.Empty)
            throw new IOException("Restore and prepare this collection again.");
        CheckRoot();
        if(File.GetAttributes(Published).HasFlag(FileAttributes.ReparsePoint))
            throw new IOException("Unexpected link in temporary folder.");
        var path=Path.Combine(Published,id.ToString("N")+".pap");
        if(File.Exists(path))throw new IOException("Temporary movement already exists.");
        File.AppendAllText(Path.Combine(Folder,"slots"),id.ToString("N")+Environment.NewLine);
        return path;
    }
    bool staged;
    string ModRoot()=>Path.TrimEndingDirectorySeparator(Path.GetFullPath(modDirectory()));
    void CheckRoot(){
        if(!string.Equals(mods,ModRoot(),StringComparison.OrdinalIgnoreCase))
            throw new IOException("Penumbra folder changed. Prepare again.");
    }
    CancellationTokenSource cancel;
    Task task;
    bool restoring,registered;
    long deadline,retry;
    Dictionary<string,string> paths;
    const string SmirkPath="chara/action/facial/pose/bossy.tmb";
    long? verifiedAt,sentAt,redrawnAt;
    Func<bool> pendingCue;
    public string CueStatus{get;private set;}="";
    public UploadWatch Watch{get;private set;}
    public long ReadySince{get;private set;}
    public bool Busy=>task!=null||registered||restoring;
    public bool Ready{get;private set;}
    public string Status{get;private set;}="";
    public void Recover(){
        if(!File.Exists(journal))return;
        var ids=File.ReadAllText(journal).Split('/');
        if(ids.Length!=2||!Guid.TryParseExact(ids[0],"N",out collection)||collection==Guid.Empty||
            !Guid.TryParseExact(ids[1],"N",out token)||token==Guid.Empty)throw new IOException("Invalid soundtrack recovery file.");
        registered=restoring=true;
        Stop("Recovered previous soundtrack.");
    }
    public void Start(Guid id,Action<string,CancellationToken> render,string log=null,Func<bool> cue=null){
        if(Busy||id==Guid.Empty||id!=context()||File.Exists(journal))throw new IOException("Check the collection and restore previous changes.");
        logPath=log;mods=ModRoot();
        if(!Directory.Exists(mods))throw new IOException("Penumbra folder unavailable.");
        collection=id;token=Guid.NewGuid();retry=0;
        Directory.CreateDirectory(Folder);
        if(Directory.Exists(Published))throw new IOException("Temporary folder already exists.");
        paths=new(){
            ["chara/action/facial/pose/satisfied.tmb"]=Path.Combine(Published,"beam.tmb"),
            [SmirkPath]=Path.Combine(Published,"smirk.tmb"),
            ["sound/sfx/mtplay.scd"]=Path.Combine(Published,"set.scd"),
            ["sound/sfx/mtquit.scd"]=Path.Combine(Published,"match.scd")};
        cancel=new();var ct=cancel.Token;var folder=Folder;
        staged=false;
        pendingCue=cue;
        CueStatus=cue==null?"":"Waiting for redraw before the preload test.";
        task=Task.Run(()=>render(folder,ct),ct);
        Status="Compiling soundtrack…";
    }
    public void Tick(long now,bool valid,bool idle){
        if(!Busy)return;
        if(restoring){if(now>=retry)Stop(Status);return;}
        if(!valid){Stop("Soundtrack preparation closed.");return;}
        try{
            if(task!=null){
                if(!task.IsCompleted)return;
                task.GetAwaiter().GetResult();task=null;
                if(!idle)throw new IOException("Return to idle and prepare again.");
                if(context()!=collection)throw new IOException("Collection changed.");
                CheckRoot();
                if(!staged){
                    // Leave the intermediate WAV and Ogg in private scratch storage. Copy only
                    // finished files after rechecking the collection on the framework thread.
                    var ct=cancel.Token;
                    var ticket=Path.Combine(Folder,"ticket");
                    File.WriteAllText(ticket,collection.ToString("N")+"/"+token.ToString("N"));
                    File.Move(ticket,journal);
                    File.WriteAllText(Path.Combine(Folder,"published"),mods);
                    staged=true;

                    task=Task.Run(()=>{
                        Directory.CreateDirectory(Published);
                        foreach(string dst in paths.Values){
                            ct.ThrowIfCancellationRequested();
                            File.Copy(Path.Combine(Folder,Path.GetFileName(dst)),dst,false);
                        }

                        if(logPath!=null){
                            var watch=new UploadWatch(logPath,paths["sound/sfx/mtplay.scd"],ct);
                            Watch=watch;
                            _=Task.Run(()=>watch.Follow(ct));
                        }
                    },ct);
                    Status="Staging finished files for Penumbra…";
                    return;
                }
                if(paths.Values.Any(p=>!File.Exists(p)))throw new IOException("Incomplete soundtrack.");
                registered=true;
                if(add(collection,Tag,paths)!=0)throw new IOException("Penumbra refused the soundtrack.");
                deadline=now+10000;redraw();Status="Checking the four temporary sound and expression paths…";
                return;
            }
            if(now<retry)return;
            retry=now+500;
            if(context()!=collection)throw new IOException("Collection changed.");
            CheckRoot();
            if(paths.All(x=>string.Equals(resolve(x.Key)?.Replace('/','\\'),x.Value.Replace('/','\\'),StringComparison.OrdinalIgnoreCase))){
                if(pendingCue!=null){
                    verifiedAt??=now;
                    Status="Preloading. Stay idle for /beam and a second redraw.";
                    if(!idle||now-verifiedAt.Value>5000)throw new IOException("Preload cancelled. Stand idle and prepare again.");
                    if(now-verifiedAt.Value<2000)return;
                    var send=pendingCue;pendingCue=null;
                    if(!send())throw new IOException("Preload expression declined. Prepare again without preload.");
                    sentAt=now;
                    Status="Sent the preload /beam. Stay idle for the automatic redraw.";
                    return;
                }
                if(sentAt is long sent){
                    if(now-sent<2000)return;
                    // Keep the same expression and bank through redraw.
                    sentAt=null;redrawnAt=now;deadline=now+10000;
                    redraw();Status="Redrawing to interrupt the preload. Do not use /beam yet.";
                    return;
                }
                if(redrawnAt is long redrawn){
                    if(now-redrawn<10000){
                        Status="Waiting after the preload redraw. If music starts, use /smirk.";
                        return;
                    }
                    redrawnAt=null;
                    CueStatus="Preload redraw requested. Check listener transfers before starting.";
                }
                if(!Ready)ReadySince=now;
                Ready=true;Status="Ready locally.";
            }else if(Ready||verifiedAt!=null&&redrawnAt==null||now>=deadline) throw new IOException("Soundtrack paths did not resolve. Disable previous test packs.");
        }catch(Exception e){Stop(e.GetBaseException().Message);}
    }
    public void Stop(string message,bool wait=false){
        verifiedAt=sentAt=redrawnAt=null;pendingCue=null;CueStatus="";Ready=false;restoring=true;Status=message;
        cancel?.Cancel();
        if(task!=null){
            if(!wait&&!task.IsCompleted){Status="Cancelling soundtrack…";return;}
            try{task.GetAwaiter().GetResult();}catch(Exception){/* The user has cancelled or the error was shown by Tick. */}
            task=null;
        }
        cancel?.Dispose();cancel=null;Watch=null;ReadySince=0;
        try{
            if(registered){
                if(remove(collection,Tag) is not (0 or 1 or 2))throw new IOException("Penumbra removal pending.");
                registered=false;
                try{if(context()==collection)redraw();}catch{Status="Soundtrack removed. Redraw manually.";}
            }
            if(token!=Guid.Empty&&Directory.Exists(Folder)){
                var marker=Path.Combine(Folder,"published");
                if(File.Exists(marker)){
                    var cleanupRoot=mods??ModRoot();
                    if(!string.Equals(cleanupRoot,File.ReadAllText(marker),StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Check the original Penumbra folder.");
                    mods=cleanupRoot;
                    if(Directory.Exists(Published)){
                        if(File.GetAttributes(Published).HasFlag(FileAttributes.ReparsePoint))
                            throw new IOException("Unexpected link in temporary folder.");
                        foreach(var name in new[]{"beam.tmb","smirk.tmb","preload.tmb","match.scd","set.scd"})
                            File.Delete(Path.Combine(Published,name));
                        // ReleaseSlots normally removes the copies first. Recover
                        // interrupted runs only after Penumbra releases redirects.
                        var ledger=Path.Combine(Folder,"slots");
                        if(File.Exists(ledger)){
                            if(SlotsPending?.Invoke()==true)throw new IOException("Waiting for replacement restoration.");
                            foreach(var entry in File.ReadAllLines(ledger)){
                                if(!Guid.TryParseExact(entry,"N",out var id))throw new IOException("Invalid slot record.");
                                File.Delete(Path.Combine(Published,id.ToString("N")+".pap"));
                            }
                            File.Delete(ledger);
                        }
                        Directory.Delete(Published);
                    }
                    File.Delete(marker);
                }
                foreach(var name in names)File.Delete(Path.Combine(Folder,name));
                File.Delete(Path.Combine(Folder,"ticket"));
                Directory.Delete(Folder);
            }
            if(File.Exists(journal)&&File.ReadAllText(journal)==collection.ToString("N")+"/"+token.ToString("N"))File.Delete(journal);
            token=Guid.Empty;restoring=false;staged=false;mods=null;
        }catch(Exception e){Status="Retrying soundtrack cleanup. "+e.Message;retry=Environment.TickCount64+3000;}
    }
}

// Frame 180 gives the preparation redraw a four-second margin. This changes
// the manual start time too. It does not guarantee that a remote redraw occurs.
static class PreloadCue {
    public static byte[] Build(byte[] beam){
        if(beam.Length!=260||BitConverter.ToInt32(beam,8)!=8||
            BitConverter.ToUInt16(beam,182)!=0||!beam.AsSpan(172,4).SequenceEqual("C063"u8)||
            !beam.AsSpan(239).SequenceEqual("sound/sfx/mtplay.scd\0"u8))
            throw new InvalidDataException("Unexpected beam timeline.");
        var output=(byte[])beam.Clone();
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(output.AsSpan(182),PerformanceClock.CueFrame);
        return output;
    }
}
