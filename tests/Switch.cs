using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using HarmonyLib;
public class SwitchTest {
    static object live;
    static T Current<T>() { return (T)live; }
    static void Assert(bool ok) { if(!ok)throw new Exception("Mode check failed"); }
    static void Main(string[] paths) {
        AppDomain.CurrentDomain.AssemblyResolve+=(o,e)=>{
            foreach(string p in paths) {
                string f=Path.Combine(p,new AssemblyName(e.Name).Name+".dll");
                if(File.Exists(f)) return Assembly.LoadFrom(f);
            }
            return null;
        };
        try {
            var core=Assembly.LoadFrom(Path.Combine(paths[0],"LongRoad.dll"));
            Assert(!core.GetReferencedAssemblies().Any(a=>a.Name=="MCMv5"));
            core.GetTypes();
            var menu=core.GetType("LongRoad.Menu",true);
            var connect=AccessTools.Method(menu,"Connect");
            var status=AccessTools.Method(menu,"Status");
            Func<string> report=()=> (string)status.Invoke(null,new object[]{new List<string>{"45"}});
            AccessTools.Method(core.GetType("LongRoad.Pace"),"Load").Invoke(null,new object[]{new string[]{"45=8","Family=2"}});
            connect.Invoke(null,null);
            Console.WriteLine(report());
            Assert(report().StartsWith("TXT") && report().Contains("16x"));
            Assert(!AppDomain.CurrentDomain.GetAssemblies().Any(a=>a.GetName().Name=="LongRoad.Menu"));
            if(paths.Length==2) return;
            Assembly.LoadFrom(Path.Combine(paths[2],"MCMv5.dll"));
            connect.Invoke(null,null);
            var opt=AppDomain.CurrentDomain.GetAssemblies().Single(a=>a.GetName().Name=="LongRoad.Menu").GetType("LongRoad.Options",true);
            live=Activator.CreateInstance(opt);
            Assert(opt.GetProperties().Count(p=>p.DeclaringType==opt && p.CanWrite && p.GetCustomAttributes(false).Length>=2 && p.GetValue(live,null)!=null)==9);
            var field=AccessTools.Field(opt.Assembly.GetType("LongRoad.Adapter"),"current");
            field.SetValue(null,Delegate.CreateDelegate(field.FieldType,AccessTools.Method(typeof(SwitchTest),"Current").MakeGenericMethod(opt)));
            Console.WriteLine(report());
            Assert(report().StartsWith("MCM") && report().Contains("6x"));
            opt.GetProperty("Level45").SetValue(live,10f,null);
            Assert(report().Contains("15x"));
            live=null;
            Assert(report().StartsWith("TXT") && report().Contains("16x"));
            Console.WriteLine("Live settings and fallback OK");
        } catch(Exception e) {Console.WriteLine(e);Environment.ExitCode=1;}
    }
}

