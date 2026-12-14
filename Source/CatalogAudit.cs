using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Text;
using Dict=System.Collections.Generic.Dictionary<string,object>;
class CatalogAudit {
 static string CSV(string s){return "\""+s.Replace("\"","\"\"")+"\"";}
 [STAThread] public static void Main(string[] args){
  if(args.Length!=4){Console.WriteLine("Supply v2 JSON, legacy JSON, catalog HTML, and an output CSV.");Environment.ExitCode=1;return;}
  var raw=File.ReadAllText(args[0]);
  var old=(Dict)Market.Json().Deserialize<Dict>(File.ReadAllText(args[1]))["items"];
  var merged=LimitedIndex.Merge(raw,File.ReadAllText(args[2]));
  if(args[3].EndsWith(".csv"))File.WriteAllText(Path.ChangeExtension(args[3],".json"),merged);
  var unpriced=new Dictionary<string,Item>();
  var db=Market.Parse(merged,unpriced);
  var source=(Dict)Market.Json().Deserialize<Dict>(raw)["items"];
  var all=db.Values.Concat(unpriced.Values).ToArray();
  int failures=0,aliases=0;
  Console.WriteLine("Priced "+db.Count+" Search only "+unpriced.Count+" Combined "+all.Length);
  using(var output=new StreamWriter(args[3],false,new UTF8Encoding(true))){
   output.WriteLine("Limited,Asset ID,Bundle ID,Legacy catalog,V2 catalog,Visibility,Name search,ID search,Bundle ID search,Acronym search,Link");
   foreach(var x in all.OrderBy(a=>old.ContainsKey(a.id)).ThenBy(a=>a.name)){
    bool bundle=x.id.StartsWith("b:");
    bool name=Item.Matcher(x.name)(x);
    bool id=Item.Find(all,bundle?x.bundle:x.id).First().id==x.id;
    bool alias=x.bundle==""||Item.Find(all,x.bundle).First().id==x.id;
    if(x.bundle!="")aliases++;
    string acr=source.ContainsKey(x.id)?Convert.ToString(((System.Collections.IList)source[x.id])[1]):"";
    bool acronym=acr==""||Item.Matcher(acr)(x);
    if(!(name&&id&&alias&&acronym))failures++;
    output.WriteLine(String.Join(",",new[]{x.name,bundle?"":x.id,x.bundle,old.ContainsKey(x.id)?"Yes":"No",source.ContainsKey(x.id)?"Yes":"No",db.ContainsKey(x.id)?"Priced":"Search only",name?"Pass":"FAIL",id?"Pass":"FAIL",x.bundle==""?"":alias?"Pass":"FAIL",acr==""?"":acronym?"Pass":"FAIL",LimitedIndex.Link(x.id)}.Select(CSV)));
   }
  }
  Console.WriteLine("Aliases "+aliases+"  Failed "+failures+"  Absent "+LimitedIndex.Known.Keys.Except(all.Select(x=>x.id)).Count());
  if(source.Keys.Except(all.Select(a=>a.id)).Any())throw new Exception("Lost an API item.");
  if(failures>0||LimitedIndex.Known.Keys.Except(all.Select(x=>x.id)).Any())Environment.ExitCode=2;
 }
}
