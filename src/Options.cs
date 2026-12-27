using System;
using System.Linq;
using System.Collections.Generic;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using TaleWorlds.Library;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;

namespace LongRoad {
public static class Adapter {
    private static Func<Options> current = () => Options.Instance;
    public static double Rate(int level, bool family) {
        var settings = current();
        if(settings == null) return 0;
        return settings.ForLevel(level) * (family ? settings.Family : 1);
    }
}
public sealed class Options : AttributeGlobalSettings<Options> {
    public override string Id {get{return "LongRoad_v12";}}
    public override string DisplayName {get{return "长路 · 家族成长";}}
    public override string FolderName {get{return "LongRoad";}}
    public override string FormatType {get{return "json2";}}
    private float family = 1.5f;
    [SettingPropertyGroup("家族成员")]
    [SettingPropertyFloatingInteger("其他成员额外倍率",1f,5f,"0.00",Order=0,RequireRestart=false,HintText="成员按自己的等级查表，再乘此值。主角不享受额外倍率。")]
    public float Family {get{return family;} set{family=value;}}
    private float x1 = 1f;
    [SettingPropertyGroup("角色经验倍率")]
    [SettingPropertyFloatingInteger("1～39 级",1f,10f,"0.00",Order=0,RequireRestart=false,HintText="仅影响新获得的角色经验。技能熟练度不变。")]
    public float Level1 {get{return x1;} set{x1=value;}}
    private float x40 = 2f;
    [SettingPropertyGroup("角色经验倍率")]
    [SettingPropertyFloatingInteger("40～44 级",1f,10f,"0.00",Order=1,RequireRestart=false,HintText="仅影响新获得的角色经验。技能熟练度不变。")]
    public float Level40 {get{return x40;} set{x40=value;}}
    private float x45 = 4f;
    [SettingPropertyGroup("角色经验倍率")]
    [SettingPropertyFloatingInteger("45～49 级",1f,20f,"0.00",Order=2,RequireRestart=false,HintText="仅影响新获得的角色经验。技能熟练度不变。")]
    public float Level45 {get{return x45;} set{x45=value;}}
    private float x50 = 10f;
    [SettingPropertyGroup("角色经验倍率")]
    [SettingPropertyFloatingInteger("50～54 级",1f,50f,"0.00",Order=3,RequireRestart=false,HintText="仅影响新获得的角色经验。技能熟练度不变。")]
    public float Level50 {get{return x50;} set{x50=value;}}
    private float x55 = 25f;
    [SettingPropertyGroup("角色经验倍率")]
    [SettingPropertyFloatingInteger("55～59 级",1f,100f,"0.00",Order=4,RequireRestart=false,HintText="仅影响新获得的角色经验。技能熟练度不变。")]
    public float Level55 {get{return x55;} set{x55=value;}}
    private float x60 = 60f;
    [SettingPropertyGroup("角色经验倍率")]
    [SettingPropertyFloatingInteger("60～61 级",1f,200f,"0.00",Order=5,RequireRestart=false,HintText="仅影响新获得的角色经验。技能熟练度不变。")]
    public float Level60 {get{return x60;} set{x60=value;}}
    private float x62 = 80f;
    [SettingPropertyGroup("角色经验倍率")]
    [SettingPropertyFloatingInteger("62 及以上 级",1f,300f,"0.00",Order=6,RequireRestart=false,HintText="仅影响新获得的角色经验。技能熟练度不变。")]
    public float Level62 {get{return x62;} set{x62=value;}}
    internal double ForLevel(int level) {
        if(level>=62) return x62;
        if(level>=60) return x60;
        if(level>=55) return x55;
        if(level>=50) return x50;
        if(level>=45) return x45;
        if(level>=40) return x40;
        return x1;
    }
    [SettingPropertyGroup("家族成员")]
    [SettingPropertyButton("重新分配属性和专精",1,false,"读档后在大地图暂停时使用。保留等级、技能熟练度及特技。确认后立即生效。",Content="选择成员")]
    public Action Respec { get {return Open;} set {} }
    static void Info(string msg) {
        InformationManager.ShowInquiry(new InquiryData("长路",msg,true,false,"知道了","",null,null));
    }
    static void Open() {
        var choices = Refund.Members().Select(h=> new InquiryElement(h,h.Name+"  Lv."+h.Level,null,true,h.StringId)).ToList();
        if(choices.Count==0) { Info("请先读取战役存档。仅可为本家族其他成年成员洗点。"); return; }
        MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("选择家族成员","预览后再决定是否返还点数。",choices,true,1,1,"预览","取消",Preview,null));
    }
    static void Preview(List<InquiryElement> selection) {
        if(selection==null || selection.Count!=1) return;
        Hero hero = (Hero)selection[0].Identifier;
        var args = new List<string>{hero.StringId};
        var text = Refund.Points(args);
        int i = text.IndexOf("确认请输入",StringComparison.Ordinal);
        if(i<0) {Info(text);return;}
        InformationManager.ShowInquiry(new InquiryData("确认洗点",text.Substring(0,i)+"等级、熟练度和特技保留。此操作立即生效，取消设置不会撤销。",true,true,"返还点数","取消",delegate {
            args.Add("confirm");
            Info(Refund.Points(args));
        },Refund.Cancel));
    }
}
}



