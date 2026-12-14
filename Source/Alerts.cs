using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using Dict=System.Collections.Generic.Dictionary<string,object>;

class Delivery {
 public string url,body;
}
partial class TradeLens {
 void AlertSettings(){
  if(watch!=null){Note("Stop monitoring in Webhooks to change alert settings.",18,17,852,60,true);Do("Open Webhooks",18,98,185,OpenHooks);toolFoot.Text="Your current settings stay active until monitoring stops.";return;}
  Note("Discord destinations",17,5,385,36,true);
  Note("Leave blank to use the main URL in Webhooks.",396,5,484);
  Note("Inventory exits",17,45,154);Entry(extra.exitUrl,174,45,699,s=>extra.exitUrl=s,true);
  Note("Reports & goals",17,83,155);Entry(extra.reportUrl,174,83,699,s=>extra.reportUrl=s,true);
  Option("Daily summary",extra.daily,17,126,171,b=>extra.daily=b);
  Note("Local hour (0–23)",190,126,149);var hour=NumberBox(340,126,70,0,23,extra.hour);hour.ValueChanged+=(s,e)=>extra.hour=(int)hour.Value;
  Option("Windows notifications",extra.desktop,460,126,350,b=>extra.desktop=b);
  Option("Value milestones",extra.celebrate,17,166,190,b=>extra.celebrate=b);
  Entry(extra.milestones,215,166,410,s=>extra.milestones=s);Note("Comma-separated totals",637,164,237);
  Note("Price crossings   /   "+(focusItem==null?"Choose a limited":focusItem.name),17,213,856,36,true);
  var type=Place(desk,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},17,258,185,34);
  type.Items.AddRange(new[]{"RAP rises to","RAP falls to","Value rises to","Value falls to"});type.SelectedIndex=0;
  var amount=NumberBox(211,257,178,1,999999999999m,1);
  Func<string> key=()=>focusItem==null?"":focusItem.id+"/"+type.SelectedIndex;
  var rules=Note("",17,293,850,43);
  Action update=()=>{long n;bool exists=extra.levels.TryGetValue(key(),out n);amount.Value=exists?n:1;rules.Text=extra.levels.Count+" saved rules   •   "+(exists?"Active at "+Num(n):"No rule for this item and direction")+". Crossings work even for unowned items.";};
  type.SelectedIndexChanged+=(s,e)=>update();update();
  Do("Save rule",404,252,133,()=>{if(focusItem!=null){extra.levels[key()]=(long)amount.Value;update();SaveInputs();}});
  Do("Remove",551,252,125,()=>{extra.levels.Remove(key());update();SaveInputs();});
  Do("View rules",691,252,178,()=>{var all=extra.levels.Select(p=>{var a=p.Key.Split('/');return (db.ContainsKey(a[0])?db[a[0]].name:a[0])+"  "+type.Items[int.Parse(a[1])]+" "+Num(p.Value);});MessageBox.Show(extra.levels.Count==0?"No rules saved.":String.Join("\n",all),"Price crossings");});
  Note("Card branding",17,341,800,34,true);
  Note("Name",17,384,65);Entry(extra.signature,85,384,211,s=>extra.signature=s).MaxLength=50;
  Note("HTTPS icon URL",320,384,139);Entry(extra.icon,462,384,409,s=>extra.icon=s);
  for(int i=0;i<3;i++){
   int k=i;var b=Do(new[]{"Gains","Losses","Departures"}[k],17+i*174,439,162,()=>{});
   b.Tag=Color.FromArgb(extra.colors[k]|unchecked((int)0xff000000));
   b.Click+=(s,e)=>{using(var color=new ColorDialog{Color=b.BackColor})if(color.ShowDialog(this)==DialogResult.OK){b.Tag=color.Color;extra.colors[k]=color.Color.ToArgb()&0xffffff;StyleTools();}};
  }
  Do("Back to Webhooks",656,439,214,OpenHooks);
  toolFoot.Text="Test webhook checks the primary URL. Extra destinations receive their selected alerts after you start monitoring.";
 }
 object Brand(object raw){
  var embed=(Dict)raw;int col=(int)embed["color"];
  embed["color"]=extra.colors[col==AlertCard.Green?0:col==AlertCard.Red?1:2];
  var author=new Dict{{"name",(String.IsNullOrWhiteSpace(extra.signature)?"TradeLens":extra.signature)+"  •  Rolimon's"},{"url","https://www.rolimons.com/"}};
  Uri icon;if(Uri.TryCreate(extra.icon,UriKind.Absolute,out icon)&&icon.Scheme=="https"&&icon.UserInfo==""&&extra.icon.Length<=512)author["icon_url"]=icon.AbsoluteUri;
  embed["author"]=author;return embed;
 }
 void QueueNotice(string title,string text){
  string url=extra.reportUrl==""?hookUrl.Text.Trim():extra.reportUrl;
  outbox.Enqueue(new Delivery{url=url,body=WatchState.Payload(Brand(new Dict{{"title",title},{"description",text},{"color",AlertCard.Blue}}))});
  if(extra.desktop)Desktop(title,text);
 }
 void Desktop(string title,string text){
  tray.Text="TradeLens - Monitoring every 3 minutes";tray.Visible=true;
  tray.ShowBalloonTip(5000,title,text.Length>220?text.Substring(0,220):text,ToolTipIcon.Info);
 }
 void ExtraAlerts(WatchState state,IEnumerable<string> ids,Dictionary<string,Item> prices,long uid,DateTime now){
  foreach(var rule in extra.levels){
   var parts=rule.Key.Split('/');int code=int.Parse(parts[1]);Item item;
   if(!prices.TryGetValue(parts[0],out item))continue;
   long v=code<2?item.rap:item.value,old;if(v<=0)continue;
   if(state.previous.TryGetValue(rule.Key,out old)&&(code%2==0?old<rule.Value&&v>=rule.Value:old>rule.Value&&v<=rule.Value))
    QueueNotice("Price target reached",item.name+"   •   "+(code<2?"RAP":"Value")+" "+Num(old)+" → "+Num(v)+"\nTarget "+Num(rule.Value));
   state.previous[rule.Key]=v;
  }
  var all=ids.ToArray();if(all.Any(id=>!prices.ContainsKey(id)))return;
  long total=all.Sum(id=>prices[id].Price),rapTotal=all.Sum(id=>Math.Max(0,prices[id].rap));
  string day=uid+"-"+now.ToString("yyyyMMdd");
  if(extra.daily&&now.Hour>=extra.hour&&extra.summaryKey!=day){
   QueueNotice("Daily inventory summary","Roblox ID "+uid+"   •   "+all.Length+" copies\nEstimated value **"+Num(total)+"**   •   RAP **"+Num(rapTotal)+"**\nRAP fills missing values.");
   extra.summaryKey=day;SaveInputs();
  }
  if(extra.celebrate&&state.totalBefore.HasValue){
   var hits=extra.milestones.Split(',').Select(t=>{long value;return long.TryParse(t.Trim(),out value)?value:0;}).Distinct().Where(n=>n>state.totalBefore.Value&&n<=total).OrderBy(n=>n).ToArray();
   if(hits.Length>0)QueueNotice("Inventory milestone","Roblox ID "+uid+" crossed "+String.Join(", ",hits.Take(12).Select(Num))+". Estimated value **"+Num(total)+"**");
  }
  state.totalBefore=total;
 }
}
