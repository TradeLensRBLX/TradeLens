using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

class BotRule17 {
 public long user;
 public string[] ids=new string[0];
 public bool upgrade, enabled=true;
 public int gain;
 public string wanted="";
 public BotRule17 Copy(){return (BotRule17)MemberwiseClone();}
 public string Direction {get{return upgrade?"Upgrade":"Downgrade";}}
 public bool Valid(){
  return user>0&&ids!=null&&ids.Length>=(upgrade?2:1)&&ids.Length<=(upgrade?4:3)&&gain>=0&&gain<=500;
 }
 public bool Accept(int count,long cost,long value){
  return Valid()&&cost>0&&count>=1&&count<=4&&(upgrade?count<ids.Length:count>ids.Length)&&value*100m>=cost*(100m+gain);
 }
 public IEnumerable<Match15> Find(TradeAd[] ads,Dictionary<string,Item> prices,string[] banned,long now){
  if(!Valid()||!enabled||ids.Any(id=>!prices.ContainsKey(id)||prices[id].projected||prices[id].hyped||prices[id].Price<=0))yield break;
  long cost=ids.Sum(id=>prices[id].Price);
  foreach(var m in Match15.Find(ads,prices,ids,user,cost,0,wanted??"",banned,now,this))yield return m;
 }
}
partial class TradeLens {
 CheckBox useRules17;
 Button editRules17,route17;
 BotRule17[] active17;
 bool Ready17(BotRule17 rule,bool sending){
  if(rule==null||!rule.Valid()||!rule.enabled||sample||currentUid!=rule.user||Copies.unknown)return false;
  foreach(var g in rule.ids.GroupBy(id=>id)){
   Item x;
   if(!db.TryGetValue(g.Key,out x)||Locked(x)||x.Price<=0||x.hyped||x.projected)return false;
   int count=Copies.live.Count(id=>id==g.Key);
   if(count<g.Count()||sending&&count!=g.Count()||count-Copies.hidden.Count(id=>id==g.Key)<g.Count())return false;
  }
  return true;
 }
 IEnumerable<BotRule17> Rules17(){return extra.rules17.Where(r=>r.user==currentUid);}
 string Description17(BotRule17 rule){
  return rule.Direction+"   "+String.Join(" + ",rule.ids.Select(Name13))+"   /   min +"+rule.gain+"%"+(String.IsNullOrEmpty(rule.wanted)?"":"   /   "+rule.wanted);
 }
 bool Still17(){
  return active17==null?selected15!=null&&Match15.Same(selected15,Checked15()):active17.All(r=>Ready17(r,auto15.Checked));
 }
 void Reset17(){
  active17=null;selected15=null;matches15.Items.Clear();auto15.Checked=false;Progress19("Ready to search. Click Find owners.");
  target15.Enabled=tolerance15.Enabled=wanted15.Enabled=!useRules17.Checked;
  note15.Text=useRules17.Checked?"All enabled rules scan together. Highest percentage gain wins. One send ends the entire session.":"Using checked Planner items with the target and tolerance above.";
 }
 void Webhook17(){
  using(var f=new Form{Text="Trade Bot   /   Discord receipts",ClientSize=new Size(575,202),StartPosition=FormStartPosition.CenterParent,Icon=Icon,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false}){
   Caption(f,"Optional Discord webhook for confirmed trades only",16,12,545,32,12,ink,true);
   var input=Place(f,new TextBox{UseSystemPasswordChar=true,Text=extra.receipt17??"",MaxLength=512},17,58,540,30);
   var help=Caption(f,"Leave blank to use the Webhooks tab. Enable receipts in Trade Bot.",16,91,540,44,10,muted);
   Act(f,"Clear",17,145,110,36,()=>input.Clear());
   Act(f,"Cancel",293,145,122,36,()=>f.Close());
   Act(f,"Save",430,145,127,36,()=>{
    string url=input.Text.Trim();
    if(url!=""&&!WatchState.Valid(url)){help.Text="Enter a valid Discord webhook URL or leave blank.";return;}
    extra.receipt17=url;route17.Text=url==""?"Webhook":"Webhook *";SaveInputs();f.Close();
   });
   PaintTree(f,themes[1]);f.ShowDialog(bot15);
  }
 }
 string Hook17(){return !notify15.Checked?"":String.IsNullOrWhiteSpace(extra.receipt17)?hookUrl.Text.Trim():extra.receipt17;}
 void Editor17(){
  if(sample||currentUid<=0||Copies.unknown){note15.Text="Load a verified inventory in Planner before creating rules.";return;}
  long uid=currentUid;
  using(var f=new Form{Text="Trade Bot   /   Item rules   /   "+(String.IsNullOrEmpty(currentUser)?uid.ToString():currentUser),ClientSize=new Size(872,558),StartPosition=FormStartPosition.CenterParent,Icon=Icon,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false}){
   Caption(f,"Available items",18,10,340,35,15,ink,true);
   Caption(f,"Trade rules",393,10,440,35,15,ink,true);
   var filter=Place(f,new TextBox{Font=new Font("Segoe UI",10),AccessibleName="Filter available items"},18,56,352,28);
   var bag17=Place(f,new CheckedListBox{CheckOnClick=true,Font=new Font("Segoe UI",10),IntegralHeight=false,HorizontalScrollbar=true,BorderStyle=BorderStyle.None},18,95,352,263);
   var list=Place(f,new ListBox{Font=new Font("Segoe UI",10),IntegralHeight=false,HorizontalScrollbar=true,BorderStyle=BorderStyle.None},393,56,459,207);
   var label=Caption(f,"",393,268,460,86,10,muted);
   var kind=Place(f,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},18,375,176,33);
   kind.Items.AddRange(new[]{"Downgrade","Upgrade"});kind.SelectedIndex=0;
   Caption(f,"Min gain %",207,372,89,32,10,ink,true);
   var gain=Place(f,new NumericUpDown{Maximum=500,Value=5},298,375,72,30);
   Caption(f,"Must include (optional item name, acronym or ID)",18,407,360,32,9,muted);
   var wanted=Place(f,new TextBox{MaxLength=100},18,442,352,29);
   var hint=Caption(f,"",393,409,455,72,10,muted);
   var items=PlannerCopies.Minus(Copies.live,Copies.hidden).Where(db.ContainsKey).Select(id=>db[id]).Where(x=>!Locked(x)&&!x.projected&&!x.hyped&&x.Price>0).OrderByDescending(x=>x.Price).ToArray();
   var chosen=new HashSet<int>();var visible=new List<int>();bool filling=false;
   Action summary=()=>{
    long cost=chosen.Sum(i=>items[i].Price);
    hint.Text=chosen.Count+" selected   /   Est. "+Num(cost)+"   /   Min. "+Num((long)Math.Ceiling(cost*(100+gain.Value)/100))+"\n"+(kind.SelectedIndex==0?"Give 1-3 items for more items.":"Give 2-4 items for fewer items.");
   };
   Action fill=()=>{
    filling=true;bag17.BeginUpdate();visible.Clear();bag17.Items.Clear();
    var match=Item.Matcher(filter.Text.Trim().ToLowerInvariant());
    for(int i=0;i<items.Length;i++)if(filter.Text.Trim()==""||match(items[i])){
     visible.Add(i);bag17.Items.Add(items[i].name+"   /   "+Num(items[i].Price),chosen.Contains(i));
    }
    bag17.EndUpdate();filling=false;summary();
   };
   bag17.ItemCheck+=(s,e)=>{
    if(filling)return;
    int index=visible[e.Index];
    if(e.NewValue==CheckState.Checked){
     if(chosen.Count==4){e.NewValue=CheckState.Unchecked;hint.Text="Select at most four copies.";return;}
     chosen.Add(index);
    }else chosen.Remove(index);
    summary();
   };
   gain.ValueChanged+=(s,e)=>summary();kind.SelectedIndexChanged+=(s,e)=>summary();filter.TextChanged+=(s,e)=>fill();
   var rows=extra.rules17.Where(r=>r.user==uid).Select(r=>r.Copy()).ToList();
   Func<BotRule17> pick=()=>list.SelectedIndex<0?null:rows[list.SelectedIndex];
   Action describe=()=>{
    var r=pick();
    label.Text=r==null?"Choose items, direction and minimum gain. Add another rule to reuse a group member on its own.":Description17(r)+"\n"+(!r.enabled?"Paused":!Ready17(r,false)?"Unavailable. Check inventory or locks.":Ready17(r,true)?"Eligible for scanning":"Preview only. Select all available copies of each limited for auto-send.");
   };
   list.SelectedIndexChanged+=(s,e)=>describe();
   Action refresh=()=>{
    int idx=list.SelectedIndex;list.Items.Clear();
    foreach(var r in rows)list.Items.Add((r.enabled?"On   ":"Off   ")+Description17(r));
    if(rows.Count>0)list.SelectedIndex=Math.Max(0,Math.Min(idx,rows.Count-1));describe();
   };
   Act(f,"Load rule",393,362,140,35,()=>{
    var r=pick();if(r==null)return;
    chosen.Clear();foreach(var id in r.ids){int j=Enumerable.Range(0,items.Length).Where(k=>items[k].id==id&&!chosen.Contains(k)).DefaultIfEmpty(-1).First();if(j>=0)chosen.Add(j);}
    filter.Clear();kind.SelectedIndex=r.upgrade?1:0;gain.Value=r.gain;wanted.Text=r.wanted;fill();
    if(chosen.Count!=r.ids.Length)hint.Text="Some copies are unavailable. Review before replacing.";
   });
   Act(f,"Pause / resume",543,362,158,35,()=>{var r=pick();if(r==null)return;r.enabled=!r.enabled;refresh();});
   Act(f,"Remove",711,362,141,35,()=>{var r=pick();if(r==null)return;rows.Remove(r);refresh();});
   Action<bool> add=replace=>{
    var old=pick();if(replace&&old==null){hint.Text="Select the rule to replace.";return;}
    var r=new BotRule17{user=uid,ids=chosen.OrderBy(i=>i).Select(i=>items[i].id).ToArray(),gain=(int)gain.Value,upgrade=kind.SelectedIndex==1,wanted=wanted.Text.Trim().ToLowerInvariant()};
    if(!r.Valid()){hint.Text="Downgrades need 1-3 items. Upgrades need 2-4.";return;}
    if(!Ready17(r,false)){hint.Text="Inventory changed. Reopen item rules.";return;}
    if(rows.Any(x=>(!replace||x!=old)&&x.upgrade==r.upgrade&&Match15.Same(x.ids,r.ids)&&x.gain==r.gain&&x.wanted==r.wanted)){hint.Text="That rule already exists.";return;}
    if(replace){r.enabled=old.enabled;rows[rows.IndexOf(old)]=r;}else rows.Add(r);
    refresh();list.SelectedIndex=rows.IndexOf(r);chosen.Clear();filter.Clear();wanted.Clear();fill();
   };
   Act(f,"Add rule",18,496,139,40,()=>add(false));
   Act(f,"Replace selected",166,496,204,40,()=>add(true));
   Act(f,"Save rules",674,496,178,40,()=>{
    if(currentUid!=uid){hint.Text="Account changed. Reopen item rules.";return;}
    extra.rules17=extra.rules17.Where(r=>r.user!=uid).Concat(rows).ToArray();useRules17.Checked=rows.Any(r=>r.enabled);Reset17();SaveInputs();f.Close();
   });
   Act(f,"Cancel",540,496,122,40,()=>f.Close());
   fill();refresh();PaintTree(f,themes[1]);f.ShowDialog(bot15);
  }
 }
}
