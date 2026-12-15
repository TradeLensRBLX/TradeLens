using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;

class AlertCard {
 public bool fromWatchlist; public string id,title,metric;
 public long oldValue,newValue,value,rap;
 public const int Green=0x57CF66,Red=0xE03349,Blue=0x418BF4;
 public int ColorCode{get{return metric=="Copies"?Blue:newValue>oldValue?Green:Red;}}
 public object Embed(string uid,string image){
  bool exit=metric=="Copies",gain=newValue>oldValue;
  string heading=exit?"Left inventory":metric+(gain?" increased":" decreased");
  string desc=(fromWatchlist?"**Watchlist**  •  ":"")+"**"+heading+"**\n\u2696\uFE0F Current Value **"+Market.Number(value)+"**\n";
  if(exit)desc+="\uD83D\uDD35 Possible sale or trade. Cause unconfirmed.";
  else desc+=(gain?"\uD83D\uDFE2 ":"\uD83D\uDD34 ")+metric+" Change **"+(gain?"+":"")+((newValue-oldValue)*100.0/oldValue).ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+"%**";
  var fields=new List<object>();
  fields.Add(new{name="Old "+metric,value=oldValue.ToString("N0"),inline=true});
  fields.Add(new{name="New "+metric,value=newValue.ToString("N0"),inline=true});
  long estimate=oldValue+10*(newValue-oldValue);
  if(metric=="RAP")fields.Add(new{name="Estimated Sale Price",value=estimate>0?estimate.ToString("N0"):"Unavailable",inline=true});
  else fields.Add(new{name="RAP",value=Market.Number(rap),inline=true});
  string footer=uid==null?"TradeLens webhook test · Sample data":"TradeLens · Roblox ID "+uid;
  if(metric=="RAP")footer+=" · Estimate assumes one sale";
  var embed=new Dictionary<string,object>{{"author",new{name="TradeLens  •  Rolimon's",url="https://www.rolimons.com/"}},{"title",title},{"description",desc},{"color",ColorCode},{"fields",fields},{"footer",new{text=footer}}};
  if(id!=null)embed["url"]=LimitedIndex.Link(id);
  if(image!=null)embed["thumbnail"]=new{url=image};
  return embed;
 }
}
class WatchState {
 public long? totalBefore;public Dictionary<string,long> previous=new Dictionary<string,long>();
 internal Dictionary<string,int> counts=new Dictionary<string,int>();
 Dictionary<string,Item> values=new Dictionary<string,Item>();
 HashSet<string> pending=new HashSet<string>();
 internal bool ready;
 Dictionary<string,Item> watched=new Dictionary<string,Item>();
 internal void AddWatched(List<AlertCard> cards,IEnumerable<string> ids,Dictionary<string,Item> prices,bool up,bool down){
  var next=new Dictionary<string,Item>();
  foreach(var id in ids){
   Item x,old;if(!prices.TryGetValue(id,out x))continue;
   next[id]=x;
   if(!watched.TryGetValue(id,out old))continue;
   foreach(var key in new[]{"Value","RAP"}){
    long a=key=="Value"?old.value:old.rap,b=key=="Value"?x.value:x.rap;
    if(a<=0||b<=0||a==b||(b>a?!up:!down)||cards.Any(c=>c.id==id&&c.metric==key))continue;
    cards.Add(new AlertCard{id=id,title=x.name,metric=key,value=x.value,rap=x.rap,oldValue=a,newValue=b,fromWatchlist=true});
   }
  }
  watched=next;
 }
 internal List<AlertCard> Scan(IEnumerable<string> inventory,Dictionary<string,Item> prices,bool up,bool down,bool exits){
  var messages=new List<AlertCard>();
  var current=inventory.GroupBy(x=>x).ToDictionary(g=>g.Key,g=>g.Count());
  foreach(string id in counts.Keys.Union(current.Keys).ToList()){
   int old=counts.ContainsKey(id)?counts[id]:0,now=current.ContainsKey(id)?current[id]:0;
   Item last,price;values.TryGetValue(id,out last);prices.TryGetValue(id,out price);
   string name=(price??last)==null?"Asset "+id:(price??last).name;
   if(name.Length>120)name=name.Substring(0,120);
   if(now<old){
    string key=id+"/"+now;
    if(!pending.Contains(key)){pending.RemoveWhere(x=>x.StartsWith(id+"/"));pending.Add(key);}
    else{
     if(exits)messages.Add(new AlertCard{id=id,title=name,metric="Copies",oldValue=old,newValue=now,value=(price??last)==null?0:(price??last).value,rap=(price??last)==null?0:(price??last).rap});
     pending.Remove(key);counts[id]=now;
    }
   }else{counts[id]=now;pending.RemoveWhere(x=>x.StartsWith(id+"/"));}
   if(now>0&&old>0&&price!=null&&last!=null){

    Action<string,long,long> diff=(label,a,b)=>{
     if(a<=0||b<=0||a==b||(b>a?!up:!down))return;
     messages.Add(new AlertCard{id=id,title=name,metric=label,oldValue=a,newValue=b,value=price.value,rap=price.rap});
    };
    diff("Value",last.value,price.value);diff("RAP",last.rap,price.rap);

   }
   if(now>0&&price!=null)values[id]=price;
   if(counts[id]==0){counts.Remove(id);values.Remove(id);}
  }
  ready=true;return messages;
 }
 public static bool Valid(string url){
  return Regex.IsMatch(url,@"\Ahttps://(?:canary\.|ptb\.)?discord(?:app)?\.com/api/(?:v\d+/)?webhooks/[0-9]{15,22}/[a-zA-Z0-9_.-]{20,250}\z");
 }
 public static string Payload(params object[] cards){return Market.Json().Serialize(new{embeds=cards,allowed_mentions=new{parse=new string[0]}});}
}
partial class TradeLens {
 Panel hooks;Button hookTab,watchButton,testWebhook;TextBox hookUrl,watchId,watchLog;Label watchStatus;
 CheckBox notifyStars,rises,falls,departures;Timer watchTimer;
 WatchState watch;bool polling;Queue<Delivery> outbox=new Queue<Delivery>();
 static HttpClient senderClient=new HttpClient(new HttpClientHandler{UseCookies=false,AllowAutoRedirect=false}){Timeout=TimeSpan.FromSeconds(15)};
 void SetupHooks(){
  hooks=new Panel{Bounds=planner.Bounds,BackColor=bg,Anchor=wide|AnchorStyles.Bottom,Visible=false};
  Controls.Add(hooks);hooks.SendToBack();
  Act(hooks,"Alert settings",899,15,209,36,()=>OpenTools(6));
  Caption(hooks,"Discord webhooks",22,12,700,44,19,ink,true);
  Caption(hooks,"Checks run every 3 minutes. Monitoring continues in the tray and resumes on next launch until you stop it.",22,53,1086,39,11,muted);
  var settings=Place(hooks,new Panel{BackColor=panel},22,106,525,470);
  Caption(settings,"Roblox user ID",20,13,470,29,11,ink,true);
  watchId=Place(settings,new TextBox{MaxLength=19,BackColor=tile,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",12)},20,49,485,32);
  Caption(settings,"Discord webhook URL",20,94,480,28,11,ink,true);
  hookUrl=Place(settings,new TextBox{UseSystemPasswordChar=true,BackColor=tile,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",12)},20,129,485,32);
  Caption(settings,"Saved with Windows encryption. Clear the field to forget it.",20,165,490,29,9,muted);
  CheckBox[] options=new CheckBox[3];
  for(int i=0;i<3;i++)options[i]=Place(settings,new CheckBox{Checked=true,ForeColor=i==0?green:i==1?red:ink,Text=new[]{"Value or RAP increases","Value or RAP decreases","Copies leave inventory (possible sale or trade)"}[i]},20,194+i*32,490,31);
  notifyStars=Place(settings,new CheckBox{Text="Include watchlist price changes",ForeColor=mint},20,290,490,31);
  rises=options[0];falls=options[1];departures=options[2];
  watchButton=Act(settings,"Start monitoring",20,335,276,42,ToggleWatch);watchButton.BackColor=mint;watchButton.ForeColor=bg;
  testWebhook=Act(settings,"Test webhook",306,335,197,42,RunWebhookTest);
  Caption(settings,"Starting sends future alerts to the selected Discord channel.\nTest webhook sends one sample message immediately.",20,389,486,65,10,muted);
  var log=Place(hooks,new Panel{BackColor=panel},566,106,542,470);
  Caption(log,"Monitor status",19,13,475,33,13,ink,true);
  watchStatus=Caption(log,"Stopped",19,47,504,58,10,mint,true);
  watchLog=Place(log,new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BorderStyle=BorderStyle.None,BackColor=tile,ForeColor=ink},19,113,504,217);
  Caption(log,"A lower copy count must appear in two consecutive scans.\nPublic inventories cannot confirm a sale or trade.\nAlerts compare snapshots and can miss changes between scans.",19,341,508,114,10,muted);
  watchTimer=new Timer{Interval=180000};watchTimer.Tick+=(s,e)=>PollWatch();
  FormClosed+=(s,e)=>{watch=null;watchTimer.Dispose();};
 }
 void HideHooks(){hooks.Visible=false;hookTab.BackColor=panel;hookTab.ForeColor=ink;}
 void OpenHooks(){
  PresenceTab("Webhooks");planner.Visible=assistant.Visible=catalog.Visible=false;hooks.Visible=true;
  foreach(var b in new[]{plannerTab,searchTab,assistTab}){b.BackColor=panel;b.ForeColor=ink;}
  hookTab.BackColor=mint;hookTab.ForeColor=bg;HeaderColors(activeTab);
  
 }
 async void RunWebhookTest(){
  await TestDiscordHook(senderClient.PostAsync,true);
 }
 internal async Task TestDiscordHook(Func<string,HttpContent,Task<HttpResponseMessage>> post,bool loadImage=false){
  if(!testWebhook.Enabled)return;
  string url=hookUrl.Text.Trim();
  if(!WatchState.Valid(url)){LogWatch("Test skipped. Enter a valid Discord webhook URL.");return;}
  testWebhook.Enabled=false;testWebhook.Text="Sending...";
  try{
   string thumb=null;
   if(loadImage){
    try{
     var links=Thumbs.Links(await Api.Request("https://thumbnails.roblox.com/v1/assets?assetIds=10159600649&size=150x150&format=Png&isCircular=false",null));
     links.TryGetValue("10159600649",out thumb);
    }catch{}
    if(IsDisposed)return;
   }
   using(var body=new StringContent(WatchState.Payload(Brand(new AlertCard{id="10159600649",title="8-Bit Royal Crown (test)",metric="RAP",oldValue=36548,newValue=36593,value=42000}.Embed(null,thumb))),Encoding.UTF8,"application/json"))
   using(var response=await post(url+"?wait=true",body)){
    if(IsDisposed)return;
    LogWatch(response.IsSuccessStatusCode?"Webhook test delivered. Check your Discord channel.":"Test failed (HTTP "+(int)response.StatusCode+"). "+((int)response.StatusCode==429?"Wait before retrying.":"Check the webhook URL."));
   }
  }catch{if(!IsDisposed)LogWatch("Webhook test failed. Check your connection and try again.");}
  finally{if(!IsDisposed){testWebhook.Enabled=true;testWebhook.Text="Test webhook";}}
 }
 void ToggleWatch(){ChangeWatch(true);}
 void ChangeWatch(bool pollNow){
  if(watch!=null){watch=null;tray.Visible=false;watchTimer.Stop();outbox.Clear();watchStatus.Text="Stopped";watchButton.Text="Start monitoring";}
  else{
   long id;
   if(!Regex.IsMatch(watchId.Text,"^[0-9]+$")||!long.TryParse(watchId.Text,out id)||id<=0){watchStatus.Text="Enter a numeric Roblox user ID.";return;}
   if(!WatchState.Valid(hookUrl.Text.Trim())){watchStatus.Text="Enter a Discord webhook URL for a text channel.";return;}
   if(new[]{extra.exitUrl,extra.reportUrl}.Any(u=>u!=""&&!WatchState.Valid(u))){watchStatus.Text="Check the optional URLs in Alert settings.";return;}
   if(!extra.daily&&!extra.celebrate&&extra.levels.Count==0&&!rises.Checked&&!falls.Checked&&!departures.Checked){watchStatus.Text="Choose at least one alert.";return;}
   watch=new WatchState();watchLog.Clear();watchButton.Text="Stop monitoring";watchTimer.Start();if(pollNow)PollWatch();
  }
  watchId.ReadOnly=hookUrl.ReadOnly=watch!=null;
  notifyStars.Enabled=rises.Enabled=falls.Enabled=departures.Enabled=watch==null;
  inputs.resumeWatch=watch!=null;SaveInputs();
 }
 void LogWatch(string message){
  if(watchLog.TextLength>20000)watchLog.Clear();
  watchLog.AppendText(DateTime.Now.ToString("T")+"   "+message+"\r\n");
 }
 async void PollWatch(){
  var state=watch;if(state==null||polling)return;polling=true;
  try{
   watchStatus.Text="Checking public inventory…";
   var api=new Api();await api.LoadId(long.Parse(watchId.Text),Api.Request);if(state!=watch)return;
   Dictionary<string,Item> prices;
   if(File.Exists(cache)&&DateTime.UtcNow-File.GetLastWriteTimeUtc(cache)<TimeSpan.FromSeconds(90))prices=Market.Parse(File.ReadAllText(cache));
   else{
    var raw=await LimitedIndex.Live();if(state!=watch)return;
    prices=Market.Parse(raw);
    try{Directory.CreateDirectory(folder);File.WriteAllText(cache,raw);}catch{}
   }
   RecordPrices(prices,File.Exists(cache)?new DateTimeOffset(File.GetLastWriteTimeUtc(cache)).ToUnixTimeSeconds():Reading.Now);
   bool first=!state.ready;
   var events=state.Scan(api.all,prices,rises.Checked,falls.Checked,departures.Checked);
   if(notifyStars.Checked)state.AddWatched(events,stars,prices,rises.Checked,falls.Checked);
   foreach(var ev in events)Alert12("Monitor "+api.uid+"   "+ev.title+"   "+ev.metric+"   "+Num(ev.oldValue)+" to "+Num(ev.newValue));if(events.Count>0)SaveInputs();
   ExtraAlerts(state,api.all,prices,api.uid,DateTime.Now);
   if(extra.desktop&&events.Count>0)Desktop("TradeLens • "+events.Count+" changes",String.Join(" | ",events.Take(3).Select(a=>a.title+" "+a.metric+" "+Num(a.oldValue)+" → "+Num(a.newValue))));
   foreach(var route in events.GroupBy(c=>c.metric=="Copies"&&extra.exitUrl!=""?extra.exitUrl:hookUrl.Text.Trim()))
   for(int offset=0;offset<route.Count();offset+=4){
    var group=route.Skip(offset).Take(4).ToList();
    var images=new Dictionary<string,string>();
    try{
     var ids=String.Join(",",group.Select(card=>card.id).Where(id=>!id.StartsWith("b:")).Distinct());
     if(ids!="")images=Thumbs.Links(await Api.Request("https://thumbnails.roblox.com/v1/assets?assetIds="+ids+"&size=150x150&format=Png&isCircular=false",null));
    }catch{}
    if(state!=watch)return;
    outbox.Enqueue(new Delivery{url=route.Key,body=WatchState.Payload(group.Select(card=>Brand(card.Embed(api.uid.ToString(),images.ContainsKey(card.id)?images[card.id]:null))).ToArray())});
   }
   LogWatch((first?"Baseline":"Scan")+" • "+api.all.Count+" copies • "+events.Count+" changes");
   while(outbox.Count>0&&state==watch){
    watchStatus.Text="Sending Discord alert…";
    using(var body=new StringContent(outbox.Peek().body,Encoding.UTF8,"application/json"))
    using(var response=await senderClient.PostAsync(outbox.Peek().url+"?wait=true",body)){
     if(state!=watch)return;
     if(!response.IsSuccessStatusCode){watchStatus.Text="Discord returned HTTP "+(int)response.StatusCode+". Check the webhook. Alert queued.";return;}
     outbox.Dequeue();LogWatch("Discord confirmed delivery.");
    }
    if(outbox.Count>0)await Task.Delay(1500);
   }
   if(state==watch)watchStatus.Text="Monitoring ID "+api.uid+" • Last checked "+DateTime.Now.ToString("T");
  }catch{if(state==watch)watchStatus.Text="Check failed. Verify public inventory, ID and connection. Retrying in 3 minutes.";}
  finally{polling=false;}
 }
}
