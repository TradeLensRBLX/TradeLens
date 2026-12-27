using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

class SavedInputs {
 public Hub13 hub=new Hub13();
 public System.Collections.Generic.Dictionary<string,PlannerCopies> plans=new System.Collections.Generic.Dictionary<string,PlannerCopies>();
 public ExtraSettings tools;
 public SavedOffer[] offers;
 public string[] watched;public string goal,marketSearch,marketSelection; public int marketMode,marketMetric; public bool notifyStars;public decimal scenario=10,premiumGoal=5;
 public string pickerQuery,planner,discord,webhook,monitor,personal,query,chosen,inventoryQuery,profileName,inventorySource;
 public long profileId=-1;
 public int spread,gap,returns,period=4,scope;
 public bool rap,up,down,exits;
 public bool[] lines;
 public string[] slots,checks,inventory,inventoryHeld;
 public decimal[] amounts;
}
partial class TradeLens {
 SavedInputs inputs=new SavedInputs();
 bool pendingInputs,saveWarning;
 string lastSaved="";
 string inputFile{get{return Path.Combine(folder,"preferences.json");}}
 void SetupInputs(){
  if(File.Exists(inputFile)){
   try{
    byte[] bytes=File.ReadAllBytes(inputFile);
    var data=Market.Json().Deserialize<SavedInputs>(Encoding.UTF8.GetString(bytes));
    extra=data.tools??new ExtraSettings();journal=(data.offers??new SavedOffer[0]).ToList();inputs=data;pendingInputs=true;
    partner12.Text=extra.partner;strategy12.SelectedIndex=extra.strategy;query12.Text=extra.builderQuery;reportRange.SelectedIndex=extra.reportRange;
    stars=new System.Collections.Generic.HashSet<string>(data.watched??new string[0]);goalId=data.goal;marketQuery.Text=data.marketSearch;marketPick=data.marketSelection;
    marketView.SelectedIndex=data.marketMode;metric.SelectedIndex=data.marketMetric;notifyStars.Checked=data.notifyStars;change.Value=data.scenario;premium.Value=data.premiumGoal;
    filter.Text=data.pickerQuery;user.Text=data.planner;discordAccount.Text=data.discord;hookUrl.Text="";watchId.Text=data.monitor;
    rises.Checked=data.up;falls.Checked=data.down;departures.Checked=data.exits;
    personalName.Text=data.personal;personalIds=data.inventory;personalHeld=data.inventoryHeld??new string[0];personalSource=data.inventorySource??"";
    personalFilter.Text=data.inventoryQuery;search.Text=data.query;
    spread.SelectedIndex=data.spread;gap.SelectedIndex=data.gap;rap.Checked=data.rap;
    themeScope.SelectedIndex=data.scope;
    currentUser=data.profileName??"";currentUid=data.profileId;
    profile.RestoreGraph(data.period,data.lines);
    for(int i=0;i<2;i++){
     halves[i].robux.Value=data.amounts[2*i];halves[i].usd.Value=data.amounts[2*i+1];
    }
   }catch{
    inputs=new SavedInputs();pendingInputs=false;
    try{File.Copy(inputFile,inputFile+"."+DateTime.UtcNow.Ticks+".bak");}catch{}
    LogWatch("Saved inputs could not be opened. Re-enter your webhook before monitoring.");
    MessageBox.Show("TradeLens could not restore all saved inputs for this profile. Please check your settings.","TradeLens");
   }
  }
  var timer=new Timer{Interval=1500};
  timer.Tick+=(s,e)=>{if(!background)SaveInputs();};
  Shown+=(s,e)=>timer.Start();
  FormClosing+=(s,e)=>{timer.Stop();Validate();SaveInputs();if(e.Cancel)timer.Start();};
  Disposed+=(s,e)=>timer.Dispose();
 }
 void RestoreDraft(){
  if(!pendingInputs||sample||db.Count==0)return;
  pendingInputs=false;
  if(inputs.slots!=null&&inputs.slots.Length==8){
   for(int i=0;i<8;i++){
    Item item;db.TryGetValue(inputs.slots[i]??"",out item);
    halves[i/4].items[i%4]=item;
   }
  }
  RestoreChecks((inputs.checks??new string[0]).ToList());
  int index=Array.IndexOf(options,inputs.returns);
  if(index>=0)size.SelectedIndex=index;
  var match=results.Items.Cast<Item>().FirstOrDefault(x=>x.id==inputs.chosen);
  if(match!=null)results.SelectedItem=match;
  DrawTrade();RefreshPersonal();
 }
 void SaveInputs(){
  if(sample||IsDisposed)return;
  try{
   extra.builderQuery=query12.Text;extra.reportRange=reportRange.SelectedIndex;var d=inputs;d.tools=extra;d.offers=journal.ToArray();
   d.watched=stars.ToArray();d.goal=goalId;d.marketSearch=marketQuery.Text;d.marketSelection=marketPick;
   d.marketMode=marketView.SelectedIndex;d.marketMetric=metric.SelectedIndex;d.notifyStars=notifyStars.Checked;d.scenario=change.Value;d.premiumGoal=premium.Value;
   d.pickerQuery=filter.Text;d.planner=user.Text;d.discord=discordAccount.Text;d.webhook=null;d.monitor=watchId.Text;
   d.up=rises.Checked;d.down=falls.Checked;d.exits=departures.Checked;
   d.personal=personalName.Text;d.inventoryQuery=personalFilter.Text;d.query=search.Text;
   d.inventory=personalIds;d.inventoryHeld=personalIds==null?null:personalHeld;d.inventorySource=personalSource;
   d.spread=spread.SelectedIndex;d.gap=gap.SelectedIndex;d.rap=rap.Checked;d.scope=themeScope.SelectedIndex;
   d.profileName=currentUser;d.profileId=currentUid;
   d.lines=profile.Series;d.period=profile.RangeIndex;
   d.amounts=halves.SelectMany(h=>new[]{h.robux.Value,h.usd.Value}).ToArray();
   if(!pendingInputs){
    d.slots=halves.SelectMany(h=>h.items).Select(x=>x==null?null:x.id).ToArray();
    d.checks=PlannerChecks().ToArray();
    d.returns=ReturnCount();d.chosen=chosen==null?null:chosen.id;
   }
   string exitUrl=extra.exitUrl,reportUrl=extra.reportUrl,receipt=extra.receipt17,json;
   try{extra.receipt17=extra.exitUrl=extra.reportUrl="";json=Market.Json().Serialize(d);}finally{extra.receipt17=receipt;extra.exitUrl=exitUrl;extra.reportUrl=reportUrl;}
   if(json==lastSaved)return;
   var bytes=Encoding.UTF8.GetBytes(json);
   Directory.CreateDirectory(folder);
   string tmp=inputFile+"."+Guid.NewGuid().ToString("N")+".tmp";
   try{
    File.WriteAllBytes(tmp,bytes);
    if(File.Exists(inputFile))File.Replace(tmp,inputFile,null);else File.Move(tmp,inputFile);
   }finally{if(File.Exists(tmp))File.Delete(tmp);}
   lastSaved=json;saveWarning=false;
  }catch{
   if(!saveWarning){saveWarning=true;MessageBox.Show("TradeLens could not save your inputs. Changes may be lost when you close TradeLens.","TradeLens");}
  }
 }
}
