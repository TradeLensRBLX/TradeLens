using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dict=System.Collections.Generic.Dictionary<string,object>;

static class LimitedIndex {
 public const string CatalogPage="https://www.rolimons.com/catalog";
 public static readonly Dictionary<string,string[]> Known=Load();
 static Dictionary<string,string[]> Load(){
  using(var stream=typeof(LimitedIndex).Assembly.GetManifestResourceStream("LimitedIndex.json"))
  using(var reader=new StreamReader(stream))return Market.Json().Deserialize<Dictionary<string,string[]>>(reader.ReadToEnd());
 }
 public static string Bundle(string id){
  string[] row;return id.StartsWith("b:")?id.Substring(2):Known.TryGetValue(id,out row)?row[2]:"";
 }
 public static string Link(string id){
  string bundle=Bundle(id);return "https://www.rolimons.com/"+(bundle==""?"item/"+id:"bundle/"+bundle);
 }
 public static void FillSearch(Dictionary<string,Item> priced,Dictionary<string,Item> other){
  foreach(var pair in Known){
   if(priced.ContainsKey(pair.Key)||other.ContainsKey(pair.Key))continue;
   var row=pair.Value;
   other[pair.Key]=new Item{id=pair.Key,name=row[0],key=String.Join(" ",row).ToLowerInvariant()+" "+pair.Key,value=-1,rap=-1,t=-1,d=-1};
  }
 }
 public static string Merge(string raw,string html){
  const string marker="var item_details = ";
  int start=html.IndexOf(marker,StringComparison.Ordinal);
  if(start<0)throw new FormatException();
  start+=marker.Length;
  int end=html.IndexOf("};",start,StringComparison.Ordinal);
  if(end<start)throw new FormatException();
  var json=Market.Json();var doc=json.Deserialize<Dict>(raw);var items=(Dict)doc["items"];
  var entries=json.Deserialize<Dict>(html.Substring(start,end-start+1));
  var alias=Known.Where(p=>p.Value[2]!="").ToDictionary(p=>p.Value[2],p=>p.Key);
  var standalone=items.Where(p=>!entries.ContainsKey("1:"+p.Key)&&p.Value is IList&&((IList)p.Value).Count>=4)
    .ToLookup(p=>Convert.ToString(((IList)p.Value)[0]).Trim(),StringComparer.OrdinalIgnoreCase);
  var ids=new Dict();var dates=new Dict();
  foreach(var pair in entries){
   var row=pair.Value as IList;if(row==null||row.Count<26)continue;
   string id=Convert.ToString(row[25]),type=Convert.ToString(row[24]);long n;
   if(!long.TryParse(id,out n)||n<=0||pair.Key!=type+":"+id||(type!="1"&&type!="2"))continue;
   string name=Convert.ToString(row[0]).Trim();
   if(name==""||!Convert.ToString(row[1]).StartsWith(type=="2"?"bundle:":"asset:"))continue;
   string key=id;
   if(type=="2"){
    if(!alias.TryGetValue(id,out key)||key.StartsWith("b:")){
     var candidates=standalone[name].Where(a=>Convert.ToString(((IList)a.Value)[2])==Convert.ToString(row[8])).ToArray();
     key=candidates.Length==1?candidates[0].Key:"b:"+id;
    }
    ids[key]=id;
   }
   // Catalog column 4 is when the item went limited. Column 3 is its creation time.
   long since;if(long.TryParse(Convert.ToString(row[4]),out since)&&since>0)dates[key]=since;
   if(!items.ContainsKey(key))items[key]=new object[]{name,row[15]??"",row[8]??-1,row[16]??-1,row[22]??-1,row[17]??-1,row[18]??-1,row[19]??-1,row[20]??-1,row[21]??-1};
  }
  doc["tradelens_limited_since"]=dates;doc["tradelens_bundles"]=ids;doc["item_count"]=items.Count;
  return json.Serialize(doc);
 }
 public static async Task<string> Live(){
  var page=OptionalPage17();
  string raw=await Api.Catalog(Api.Request).ConfigureAwait(false);
  if(await Task.WhenAny(page,Task.Delay(2500)).ConfigureAwait(false)!=page)return raw;
  try{string html=await page.ConfigureAwait(false);return html==null?raw:Merge(raw,html);}catch{return raw;}
 }
 static async Task<string> OptionalPage17(){
  try{return await Api.Request(CatalogPage,null).ConfigureAwait(false);}catch{return null;}
 }
}
