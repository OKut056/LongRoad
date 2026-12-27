using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace LongRoad {
internal static class Menu {
    static Func<int,bool,double> read;
    internal static void Connect() {
        if(read != null) return;
        foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies()) {
            if(assembly.IsDynamic || assembly.GetName().Name != "MCMv5") continue;
            try {
                var folder = Path.GetDirectoryName(typeof(Menu).Assembly.Location);
                var adapter = Assembly.LoadFrom(Path.Combine(folder, "Optional", "LongRoad.Menu.dll"));
                var method = adapter.GetType("LongRoad.Adapter",true).GetMethod("Rate");
                read = (Func<int,bool,double>)Delegate.CreateDelegate(typeof(Func<int,bool,double>), method);
            } catch(Exception e) { Fallback(e); }
            break;
        }
    }
    static void Fallback(Exception e) {
        read = null;
        System.Diagnostics.Trace.WriteLine("LongRoad: TXT fallback. " + e);
    }
    internal static double Rate(int level,bool family) {
        bool active;
        return Rate(level,family,out active);
    }
    static double Rate(int level,bool family,out bool active) {
        active = false;
        if(read != null) {
            try {
                double value = read(level,family);
                if(value >= 1 && value <= 10000) { active = true; return value; }
            } catch(Exception e) { Fallback(e); }
        }
        return Pace.Multiplier(level) * (family ? Pace.Family : 1);
    }
    [CommandLineFunctionality.CommandLineArgumentFunction("status","longroad")]
    public static string Status(List<string> args) {
        int level = 45;
        if(args.Count > 0 && (!int.TryParse(args[0],out level) || level < 1)) return "longroad.status 45";
        bool mcm;
        double player = Rate(level,false,out mcm), clan = Rate(level,true);
        return string.Format("{0} | Lv.{1} | 主角 {2:0.##}x | 本家族其他成员 {3:0.##}x",mcm ? "MCM" : Pace.Source,level,player,clan);
    }
}
}

