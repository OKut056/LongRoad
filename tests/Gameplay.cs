using System.Collections.Generic;using System;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
namespace TaleWorlds.MountAndBlade {public class MBSubModuleBase { protected virtual void OnSubModuleLoad(){} }}
namespace TaleWorlds.Library {public static class CommandLineFunctionality { public class CommandLineArgumentFunction:Attribute {public CommandLineArgumentFunction(string a,string b){} } }}
namespace TaleWorlds.Core {public class Game {public static Game Current=new Game();}}
namespace TaleWorlds.CampaignSystem.Extensions { public class Attributes {public static int[] All={1,2};}public class Skills {public static int[] All={1,2};}}
namespace TaleWorlds.CampaignSystem {
public class CharacterObject {public static CharacterObject PlayerCharacter=new CharacterObject();} public class Campaign {public static Campaign Current=new Campaign();}
public class CampaignOptions {public static bool AutoAllocateClanMemberPerks;}
public class Clan {public static Clan PlayerClan=new Clan();public List<Hero> Heroes=new List<Hero>(),Companions=new List<Hero>();}
public class Hero {public int Level; public static Hero MainHero;public Clan Clan;public string Name="Test",StringId="lord_1";public bool IsAlive=true,IsChild; public HeroDeveloper HeroDeveloper;public int[] attr={0,6,1};public int GetAttributeValue(int i){return attr[i];}}}
namespace TaleWorlds.CampaignSystem.CharacterDevelopment {
public class HeroDeveloper {
 public int UnspentFocusPoints=2,UnspentAttributePoints=1; int[] focus={0,2,5};
 public int GetFocus(int i){return focus[i];}public void RemoveAttribute(int i,int n){Hero.attr[i]-=n;} public void RemoveFocus(int i,int n){focus[i]-=n;}
 public Hero Hero;
 private int _totalXp;
 public int awards;
 public int TotalXp {get{return _totalXp;}}
 public HeroDeveloper(int level,int xp){Hero=new Hero{Level=level,HeroDeveloper=this};_totalXp=xp;}
 [MethodImpl(MethodImplOptions.NoInlining)]
 public int GetXpRequiredForLevel(int level){
 if(level>62)return int.MaxValue;
 int t=1,delta=1000;
 for(int i=2;i<=level;i++){t+=delta;delta+=1000+delta/5;}
 return t;
 }
 [MethodImpl(MethodImplOptions.NoInlining)]
 private void GainRawXp(float rawXp,bool shouldNotify){_totalXp+=(int)rawXp;CheckLevel(shouldNotify);}
 public void Add(float xp){GainRawXp(xp,true);}
 public void CheckLevel(bool shouldNotify){
 int total=_totalXp;
 while(total>=GetXpRequiredForLevel(Hero.Level+1)){Hero.Level++;OnGainLevel(shouldNotify);}
 }
 private void OnGainLevel(bool notify){awards++;}
}}
class Test {
 static void Assert(bool b){if(!b) throw new Exception("failed");}
 static void Main(){
 LongRoad.Pace.Load(System.IO.File.ReadAllLines(@"module\multipliers.txt"));
 LongRoad.Gain.Bind();
 new HarmonyLib.Harmony("test.longroad").PatchAll(typeof(Test).Assembly);
 var d=new HeroDeveloper(45,106802576); Hero.MainHero=d.Hero;
 d.CheckLevel(false);Assert(d.Hero.Level==45 && d.TotalXp==106802576);
 d.Add(658475);Assert(d.Hero.Level==45); d.Add(1);Assert(d.Hero.Level==46 && d.awards==1);
 Console.WriteLine("45 -> 46 OK, xp="+d.TotalXp);
 var npc=new HeroDeveloper(45,106802576);npc.Add(100);Assert(npc.TotalXp==106802676);
 d=new HeroDeveloper(61,d.GetXpRequiredForLevel(61));Hero.MainHero=d.Hero;
 d.Add(15773288);Assert(d.Hero.Level==64 && d.awards==3);
 d=new HeroDeveloper(64,2027685990); Hero.MainHero=d.Hero; for(int i=0;i<1000;i++)d.Add(5069990);
 d.Add(2534995);Assert(d.Hero.Level==1064 && d.awards==1000);
 d=new HeroDeveloper(d.Hero.Level,d.TotalXp);Hero.MainHero=d.Hero;
 d.CheckLevel(false);Assert(d.TotalXp-d.GetXpRequiredForLevel(1064)>=5000000);
 d.Add(2534995);Assert(d.Hero.Level==1065 && d.awards==1);
 var clan=Clan.PlayerClan;
 var c=new HeroDeveloper(45,106802576); c.Hero.Clan=clan;clan.Companions.Add(c.Hero);
 c.Add(100);Assert(c.TotalXp==106803176);c.Hero.Clan=new Clan(); c.Add(100);Assert(c.TotalXp==106803276); c.Hero.Clan=clan;
 var young=new HeroDeveloper(10,c.GetXpRequiredForLevel(10));young.Hero.Clan=clan;int prior=young.TotalXp;young.Add(1);young.Add(1);Assert(young.TotalXp==prior+3);
 var lord=new HeroDeveloper(62,2027685990);lord.Hero.Clan=clan;lord.Add(3380000);Assert(lord.Hero.Level==63);
 var check=new List<string>{"lord_1","confirm"};
 LongRoad.Refund.Points(check);Assert(c.GetFocus(1)==2);
 LongRoad.Refund.Points(new List<string>{"lord_1"});CampaignOptions.AutoAllocateClanMemberPerks=true;
 LongRoad.Refund.Points(check);Assert(c.GetFocus(1)==2);
 CampaignOptions.AutoAllocateClanMemberPerks=false;
 LongRoad.Refund.Points(check);LongRoad.Refund.Points(check);
 Assert(c.UnspentFocusPoints==9 && c.UnspentAttributePoints==5 && c.GetFocus(1)==0 && c.Hero.attr[2]==1 && c.Hero.attr[1]==2 && c.TotalXp==106803276);
 Console.WriteLine("family, leave, fractional, Lv63 and refund checks OK");
 LongRoad.Pace.Load(new string[]{"62=1"});
 d=new HeroDeveloper(62,2027685990);Hero.MainHero=d.Hero;
 for(int i=0;i<1000;i++)d.Add(1);
 Assert(d.TotalXp==2027686014);
 Console.WriteLine("NPC, 61 -> 64 -> 1064 -> reload fields -> 1065 OK");
 }}





