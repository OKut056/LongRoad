using System;
using System.IO;
using HarmonyLib;
using TaleWorlds.MountAndBlade;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("LongRoad.Menu")]
namespace LongRoad {
public class Entry : MBSubModuleBase {
    protected override void OnSubModuleLoad() {
        base.OnSubModuleLoad();
        string path = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(Entry).Assembly.Location), @"..\..\multipliers.txt"));
        try { Pace.Load(File.ReadAllLines(path)); }
        catch (Exception ex) {
            Pace.Source = "Defaults";
            System.Diagnostics.Trace.WriteLine("LongRoad defaults: " + ex.Message);
            Pace.Load(new string[]{"40=2","45=4","50=10","55=25","60=60","62=80"});
        }
        Menu.Connect();
        Gain.Bind();
        new Harmony("local.longroad.player").PatchAll(typeof(Entry).Assembly);
    }
}
internal static class Pace {
    internal const int Base = 2027685990, Span = 10000000;
    // Extrapolate the vanilla level 61 cost by one step. Keep the same
    // post-cap save interval as 1.0, converting only incoming experience.
    internal const double ExtendedCost = 405599173.0;
    static System.Collections.Generic.KeyValuePair<int,double>[] stages;
    internal static string Source = "TXT";
    internal static double Family = 1.5;
    internal static void Load(string[] lines) {
        Family = 1.5;
        var table = new System.Collections.Generic.SortedDictionary<int,double>();
        foreach(string line in lines) {
            if(line.Trim().Length == 0 || line.TrimStart().StartsWith("#")) continue;
            string[] p = line.Split('=');
            int level;
            double multiplier;
            if(p.Length == 2 && p[0].Trim().Equals("Family",StringComparison.OrdinalIgnoreCase)) {
                if(!double.TryParse(p[1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out Family) || !(Family >= 1 && Family <= 10))
                    throw new FormatException("LongRoad Family");
                continue;
            }
            if(p.Length != 2 || !int.TryParse(p[0],out level) || level < 1 ||
               !double.TryParse(p[1], System.Globalization.NumberStyles.Float,
                 System.Globalization.CultureInfo.InvariantCulture, out multiplier) ||
               !(multiplier >= 1 && multiplier <= 1000))
                throw new FormatException("LongRoad multipliers.txt: " + line);
            table[level] = multiplier;
        }
        stages = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<int,double>>(table).ToArray();
    }
    internal static double Multiplier(int level) {
        double result = 1;
        foreach(var pair in stages) {
            if(pair.Key > level) break;
            result = pair.Value;
        }
        return result;
    }
    internal static bool Eligible(HeroDeveloper d) {
        if(d.Hero == null || Campaign.Current == null || TaleWorlds.Core.Game.Current == null || CharacterObject.PlayerCharacter == null) return false;
        if(d.Hero == Hero.MainHero) return true;
        Clan clan = Clan.PlayerClan;
        return clan != null && d.Hero.Clan == clan;
    }
}
[HarmonyPatch(typeof(HeroDeveloper),"GetXpRequiredForLevel")]
internal static class Bar {
    static bool Prefix(HeroDeveloper __instance, int level, ref int __result) {
        if(level < 62 || !Pace.Eligible(__instance) || __instance.Hero.Level < 62) return true;
        // The save stores progress above level 62 in one reusable interval.
        __result = level <= __instance.Hero.Level ? Pace.Base : Pace.Base + Pace.Span;
        return false;
    }
}
[HarmonyPatch(typeof(HeroDeveloper),"GainRawXp")]
internal static class Gain {
    sealed class Fraction { internal double Value; }
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<HeroDeveloper,Fraction> fractions =
        new System.Runtime.CompilerServices.ConditionalWeakTable<HeroDeveloper,Fraction>();
    static Action<HeroDeveloper,bool> award;
    internal static void Bind() {
        award = (Action<HeroDeveloper,bool>)Delegate.CreateDelegate(typeof(Action<HeroDeveloper,bool>),
            AccessTools.Method(typeof(HeroDeveloper),"OnGainLevel",new Type[]{typeof(bool)}));
    }
    static bool Prefix(HeroDeveloper __instance, float rawXp, bool shouldNotify, ref int ____totalXp) {
        HeroDeveloper d = __instance;
        if(!Pace.Eligible(d) || !(rawXp > 0) || float.IsInfinity(rawXp)) return true;
        double left = Math.Min((double)rawXp, int.MaxValue);
        while(left > 0) {
            int level = d.Hero.Level;
            if(level == int.MaxValue) return false;
            double multiplier = Menu.Rate(level, d.Hero != Hero.MainHero);
            if(level < 62 && multiplier == 1 && left == rawXp && (double)____totalXp + rawXp < d.GetXpRequiredForLevel(level+1)) return true;
            int low = level >= 62 ? Pace.Base : d.GetXpRequiredForLevel(level);
            int high = level >= 62 ? Pace.Base + Pace.Span : d.GetXpRequiredForLevel(level+1);
            if(high <= low || ____totalXp < low || ____totalXp >= high) return left == rawXp && level < 62;
            int gap = high - ____totalXp;
            double rate = level < 62 ? multiplier : multiplier * Pace.Span / Pace.ExtendedCost;
            Fraction carry = (level >= 62 || d.Hero != Hero.MainHero) ? fractions.GetOrCreateValue(d) : null;
            double earned = left*rate + (carry == null ? 0 : carry.Value);
            double amount = carry == null ? Math.Round(earned,MidpointRounding.AwayFromZero) : Math.Floor(earned);
            if(carry != null) carry.Value = amount < gap ? earned - amount : 0;
            if(amount < gap) {
                ____totalXp += (int)amount;
                return false;
            }
            left = (earned-gap)/rate;
            if(level < 62) {
                ____totalXp = high;
                d.CheckLevel(shouldNotify);
                if(d.Hero.Level <= level) break;
            } else {
                ____totalXp = Pace.Base;
                d.Hero.Level++;
                award(d,shouldNotify);
            }
        }
        return false;
    }
}
}








