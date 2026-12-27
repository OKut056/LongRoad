using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;

namespace LongRoad {
public static class Refund {
    static Hero pending;
    static string pendingPlan;
    internal static void Cancel() { pending = null; }
    internal static IEnumerable<Hero> Members() {
        if(Campaign.Current == null || Clan.PlayerClan == null) yield break;
        Clan clan = Clan.PlayerClan;
        foreach(Hero h in clan.Heroes.Concat(clan.Companions).Distinct())
            if(h != null && h != Hero.MainHero && h.Clan == clan && h.IsAlive && !h.IsChild && h.HeroDeveloper != null)
                yield return h;
    }
    [CommandLineFunctionality.CommandLineArgumentFunction("list","longroad")]
    public static string ListMembers(List<string> args) {
        string[] names = Members().Select(h => h.StringId + "  " + h.Name + "  Lv." + h.Level).ToArray();
        return names.Length == 0 ? "没有可洗点的成年家族成员" : string.Join("\n",names);
    }
    [CommandLineFunctionality.CommandLineArgumentFunction("refund","longroad")]
    public static string Points(List<string> args) {
        if(args.Count < 1 || args.Count > 2) return "longroad.list 查看成员，longroad.refund ID 预览";
        var matches = Members().Where(h => string.Equals(h.StringId,args[0],StringComparison.OrdinalIgnoreCase)).ToArray();
        if(matches.Length != 1) return "找不到唯一的家族成员，请用 longroad.list 核对 ID";
        var hero = matches[0];
        var d = hero.HeroDeveloper;
        var attrs = Attributes.All.Distinct().Select(a => new { Key=a, N=Math.Max(0,hero.GetAttributeValue(a)-2) }).ToArray();
        var skills = Skills.All.Distinct().Select(s => new { Key=s, N=Math.Max(0,d.GetFocus(s)) }).ToArray();
        int aTotal = attrs.Sum(x=>x.N), fTotal = skills.Sum(x=>x.N);
        string plan = hero.Name + "  属性返还 " + aTotal + "，专精返还 " + fTotal;
        if(aTotal + fTotal == 0) return "没有可返还的点数";
        if(args.Count == 1) {
            pending = hero;
            pendingPlan = plan;
            return plan + "。属性保留至多2点，专精归零。确认请输入 longroad.refund " + hero.StringId + " confirm";
        }
        if(args[1] != "confirm" || pending != hero || pendingPlan != plan) return "请先重新预览 longroad.refund " + hero.StringId;
        if(CampaignOptions.AutoAllocateClanMemberPerks) return "请先关闭家族成员自动分配，再确认。";
        pending = null;
        foreach(var x in attrs) if(x.N>0) {
            d.RemoveAttribute(x.Key,x.N);
            d.UnspentAttributePoints += x.N;
        }
        foreach(var x in skills) if(x.N>0) {
            d.RemoveFocus(x.Key,x.N);
            d.UnspentFocusPoints += x.N;
        }
        return "已返还 " + plan + "。重新打开角色界面分配。";
    }
}
}

