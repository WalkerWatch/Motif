using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Xunit;
namespace Motif.Integration;

public class SmokeTests
{
    [Fact]
    public void RunInPluginOrder()
    {
        var root = Environment.GetEnvironmentVariable("MotifRoot")!;
        var dev = Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory);
        var original = Environment.CurrentDirectory;
        try {
            Environment.CurrentDirectory = root;
            foreach(var name in File.ReadLines(Path.Combine(root,"Integration/Subject/obj/cases.txt"))) {
                var method = typeof(Plugin).GetMethod(name, BindingFlags.Public | BindingFlags.Static)
                    ?? throw new MissingMethodException(name);
                var args = method.GetParameters().Select(p => (object)(p.Name=="d" ? dev :
                    Directory.CreateTempSubdirectory("Motif-").FullName)).ToArray();
                try { method.Invoke(null, args); }
                finally { foreach(string path in args) if(path!=dev && Directory.Exists(path)) Directory.Delete(path,true); }
            }
            var key = Environment.GetEnvironmentVariable("MOTIF_HOST_KEY")!;
            const string url="http://127.0.0.1:17893";
            Plugin.Live710(url,key);
            Plugin.DemoCompletion(url,key);
            var temp=Directory.CreateTempSubdirectory("Motif-live-");
            try { Plugin.Live720(url,key,temp.FullName);
                  Plugin.RelayRecovery(url,key,Path.Combine(temp.FullName,"recovery")); }
            finally { temp.Delete(true); }
        } finally { Environment.CurrentDirectory=original; }
    }
}