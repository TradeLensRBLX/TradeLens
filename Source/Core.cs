using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using Dict=System.Collections.Generic.Dictionary<string,object>;
[assembly:System.Reflection.AssemblyTitle("TradeLens")]
[assembly:System.Reflection.AssemblyVersion("11.0.0.0")]

class Item {
 public string id,name,key;
 public long value,rap;
 public int d,t;
 public bool projected,hyped;
 public long Price {get{return value>0?value:rap;}}
 public int Quality {get{return (d>=0&&d<=4?new[]{0,10,22,33,42}[d]:14)+(t>=0&&t<=4?new[]{-15,-10,10,14,-5}[t]:0)+(value>0?7:0)-(hyped?8:0);}}
 public string Demand {get{return d>=0&&d<=4?new[]{"Terrible","Low","Normal","High","Amazing"}[d]:"Unrated";}}
 public string Trend {get{return t>=0&&t<=4?new[]{"Falling","Unstable","Stable","Rising","Variable"}[t]:"Unknown";}}
 public override string ToString(){return name+"    "+Market.Number(value)+" V   /   "+Market.Number(rap)+" RAP";}
}
class Offer {
 public Item[] items; public long total; public double score;
}
class Market {
 public static string Number(long n){return n>0?n.ToString("N0"):"—";}
 public static string Totals(IEnumerable<Item> group){
  var rows=group.ToArray();
  if(rows.Length==0)return "Value  —     RAP  —";
  bool missing=rows.Any(x=>x.value<=0);
  return "Value  "+Number(rows.Sum(x=>Math.Max(x.value,0)))+(missing?"*":"")+"     RAP  "+(Number(rows.Sum(x=>Math.Max(x.rap,0)))+(rows.Any(x=>x.rap<=0)?"*":""))+(missing?"     Est.  "+Number(rows.Sum(x=>x.Price)):"");
 }
 public static JavaScriptSerializer Json(){return new JavaScriptSerializer{MaxJsonLength=16000000,RecursionLimit=40};}
 public static Dictionary<string,Item> Parse(string raw){
  var obj=Json().Deserialize<Dict>(raw);
  var db=new Dictionary<string,Item>();
  if(obj==null||!obj.ContainsKey("items")||!(obj["items"] is Dict))throw new Exception("Expected Rolimon’s itemdetails JSON.");
  foreach(var row in (Dict)obj["items"]){
   var a=row.Value as System.Collections.IList;
   if(a==null||a.Count<8||!Regex.IsMatch(row.Key,@"^[0-9]+$"))continue;
   try{
    var x=new Item{id=row.Key,name=Convert.ToString(a[0]),key=(a[0]+" "+a[1]+" "+row.Key).ToLowerInvariant(),rap=Convert.ToInt64(a[2]),value=Convert.ToInt64(a[3]),d=Convert.ToInt32(a[5]),t=Convert.ToInt32(a[6]),projected=Convert.ToInt32(a[7])==1,hyped=a.Count>8&&Convert.ToInt32(a[8])==1};
    if(x.Price>0&&x.Price<1000000000000L&&x.rap<1000000000000L)db[x.id]=x;
   }catch(FormatException){}catch(OverflowException){}
  }
  if(db.Count==0)throw new Exception("No usable catalog items found.");
  return db;
 }
 public Item[] give; public bool upgrade;
 public List<Offer> picks=new List<Offer>();
 long total;int gap,spread;
 List<Offer> results=new List<Offer>();
 void Add(Item[] group){
  long v=group.Sum(x=>x.Price),delta=v-total;
  if(upgrade?(delta>0||-delta*100>total*gap):(delta<0||delta*100>total*gap))return;
  results.Add(new Offer{items=group.ToArray(),total=v,score=group.Average(x=>x.Quality)+320.0*delta/total});
 }
 void Search(Item[] arr,Item[] group,int start,int k){
  if(k==group.Length){Add(group);return;}
  for(int i=start;i<=arr.Length-group.Length+k;i++){
   if(k>0&&arr[i].Price*100>group[0].Price*(100+spread))break;
   group[k]=arr[i];Search(arr,group,i+1,k+1);
  }
 }
 public Market(IEnumerable<Item> owned,IEnumerable<Item> db,int range,int limit,bool allowRap,int size,bool manual=false){
  gap=limit;spread=range;
  var list=owned.OrderByDescending(x=>x.Price).ToArray();
  give=list.Take(1).ToArray();if(list.Length==0)return;
  if(manual)give=list;else for(int i=0;i+3<list.Length;i++)if(list[i].Price*100<=list[i+3].Price*(100+spread)){give=list.Skip(i).Take(4).ToArray();break;}
  total=give.Sum(x=>x.Price);
  upgrade=give.Length>1&&(!manual||size==0||size==1);
  if(!upgrade&&size!=0&&(size<=give.Length||size>4))return;
  var pool=db.Where(x=>!x.projected&&(allowRap||x.value>0)&&!give.Any(y=>y.id==x.id)).ToList();
  if(upgrade){
   foreach(var x in pool)if(x.Price>give[0].Price)Add(new[]{x});
  }else foreach(int n in size==0?new[]{2,3,4}:new[]{size}){
   double mid=total*(1+gap/200.0)/n;
   var choices=pool.Where(x=>x.Price<total&&x.Price>=total/(double)n/(1+spread/100.0)&&x.Price<=total*(1+gap/100.0)/n*(1+spread/100.0)).ToList();
   var best=choices.OrderByDescending(x=>x.Quality-100*Math.Abs(x.Price/mid-1)).Take(24).ToList();
   foreach(int sign in new[]{1,-1})best.AddRange(choices.Where(x=>(x.Price-mid)*sign>=0).OrderBy(x=>Math.Abs(x.Price-mid)).Take(6));
   Search(best.Distinct().OrderBy(x=>x.Price).ToArray(),new Item[n],0,0);
  }
  var seen=new HashSet<string>();
  foreach(var offer in results.OrderByDescending(x=>x.score)){
   if(offer.items.All(x=>seen.Contains(x.id)))continue;
   picks.Add(offer);foreach(var x in offer.items)seen.Add(x.id);
   if(picks.Count==8)break;
  }
  results.Clear();
 }
}
class Api {
 internal static HttpClient client=new HttpClient(new HttpClientHandler{UseCookies=false,AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate}){Timeout=TimeSpan.FromSeconds(20),MaxResponseContentBufferSize=16000000};
 public static async Task<string> Request(string url,string body){
  using(var req=new HttpRequestMessage(body==null?HttpMethod.Get:HttpMethod.Post,url)){
   req.Headers.UserAgent.ParseAdd("TradeLens/11.0");
   if(body!=null)req.Content=new StringContent(body,Encoding.UTF8,"application/json");
   using(var r=await client.SendAsync(req)){
    if(!r.IsSuccessStatusCode&&(int)r.StatusCode!=429&&url=="https://www.rolimons.com/itemapi/itemdetails")return await Request("https://api.rolimons.com/items/v2/itemdetails",null);
    if((int)r.StatusCode==429)throw new Exception("Rate limited. Please wait a minute.");
    if((int)r.StatusCode==403)throw new Exception("Access denied. Check inventory privacy or try later.");
    r.EnsureSuccessStatusCode();return await r.Content.ReadAsStringAsync();
   }
  }
 }
 public List<string> ids=new List<string>();public int held;public long uid;public List<string> all=new List<string>();
 static string Get(Dict d,string key){return d.ContainsKey(key)?Convert.ToString(d[key]):"";}
 public async Task Resolve(string name,Func<string,string,Task<string>> call){
  if(!Regex.IsMatch(name,@"^[a-zA-Z0-9_]{1,20}$"))throw new Exception("Enter a valid account username.");
  var json=Market.Json();
  var lookup=json.Deserialize<Dict>(await call("https://users.roblox.com/v1/usernames/users",json.Serialize(new{usernames=new[]{name},excludeBannedUsers=true})));
  var user=((System.Collections.IList)lookup["data"]).Cast<object>().FirstOrDefault() as Dict;
  if(user==null)throw new Exception("Username not found. Try your account name.");
  uid=Convert.ToInt64(user["id"]);
 }
 public async Task Load(string name,Func<string,string,Task<string>> call){
  await Resolve(name,call);await LoadId(uid,call);
 }
 public async Task LoadId(long id,Func<string,string,Task<string>> call){
  if(id<=0)throw new ArgumentException();uid=id;var json=Market.Json();
  var seen=new HashSet<string>();var copies=new HashSet<string>();string cursor="";
  do{
   if(!seen.Add(cursor)||seen.Count>100)throw new Exception("Inventory incomplete. Selection unchanged.");
   var page=json.Deserialize<Dict>(await call("https://inventory.roblox.com/v1/users/"+uid+"/assets/collectibles?limit=100&sortOrder=Asc"+(cursor==""?"":"&cursor="+Uri.EscapeDataString(cursor)),null));
   foreach(Dict row in (System.Collections.IList)page["data"]){
    string key=Get(row,"collectibleItemInstanceId");if(key=="")key=Get(row,"userAssetId");
    if(key!=""&&key!="0"&&!copies.Add(key))continue;
    long validId;if(!long.TryParse(Get(row,"assetId"),out validId)||validId<=0)throw new Exception("Incomplete inventory data.");
    all.Add(Get(row,"assetId"));if(Get(row,"isOnHold")=="True"){held++;continue;}
    ids.Add(Get(row,"assetId"));
   }
   cursor=Get(page,"nextPageCursor");
  }while(cursor!="");
 }
}

