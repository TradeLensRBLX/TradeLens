using System;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using Dict=System.Collections.Generic.Dictionary<string,object>;

class Link13 {
 public bool inventory;public long id;public string name,display,refresh,picture;
 [System.Web.Script.Serialization.ScriptIgnore] public string access;
 [System.Web.Script.Serialization.ScriptIgnore] public long until;
}
static class Roblox13 {
 public const string Client="8578836617597781331",Redirect="http://localhost:43819/oauth/callback";
 const string Root="https://apis.roblox.com/oauth/v1/";
#if CHECK13
 internal static Action<string> BrowserTest;
 internal static Func<string,string,Dictionary<string,string>,string> ResponseTest;
#endif
 static readonly HttpClient http=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false}){Timeout=TimeSpan.FromSeconds(25)};
 static string Encode(byte[] b){return Convert.ToBase64String(b).TrimEnd('=').Replace('+','-').Replace('/','_');}
 static string RandomText(){var b=new byte[48];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(b);return Encode(b);}
 internal static string Challenge(string s){using(var hash=SHA256.Create())return Encode(hash.ComputeHash(Encoding.ASCII.GetBytes(s)));}
 static string Field(Dict d,string k){return d.ContainsKey(k)?Convert.ToString(d[k]):"";}
 internal static string Callback(string target,string state){
  if(target==null||!target.StartsWith("/oauth/callback?",StringComparison.Ordinal))return null;
  var query=System.Web.HttpUtility.ParseQueryString(target.Substring(target.IndexOf('?')+1));
  if(query["state"]!=state)return null;
  if(query["error"]!=null||String.IsNullOrEmpty(query["code"]))return "";
  return query["code"];
 }
 static async Task<string> Listen(string url,string state,CancellationToken cancel){
  var listener=new TcpListener(IPAddress.Loopback,43819);listener.ExclusiveAddressUse=true;
  try{
   listener.Start();
#if CHECK13
   if(BrowserTest!=null)BrowserTest(url);else
#endif
   Process.Start(new ProcessStartInfo(url){UseShellExecute=true});
   using(cancel.Register(listener.Stop)){
    while(!cancel.IsCancellationRequested){
     using(var socket=await listener.AcceptTcpClientAsync())
     using(var stream=socket.GetStream()){
      var bytes=new byte[16384];int used=0;string raw="";
      var timeout=Task.Delay(3500,cancel);
      while(used<bytes.Length&&!raw.Contains("\r\n\r\n")){
       var read=stream.ReadAsync(bytes,used,bytes.Length-used);
       if(await Task.WhenAny(read,timeout)!=read)break;
       int n=await read;if(n==0)break;used+=n;raw=Encoding.ASCII.GetString(bytes,0,used);
      }
      var lines=raw.Split(new[]{"\r\n"},StringSplitOptions.None);var parts=lines[0].Split(' ');
      string code=parts.Length==3&&parts[0]=="GET"&&lines.Any(x=>x.Equals("Host: localhost:43819",StringComparison.OrdinalIgnoreCase))?Callback(parts[1],state):null;
      string msg=code==null?"Unexpected request.":code==""?"Authorization cancelled.":"Return to TradeLens to finish connecting. You can close this tab.";
      var reply=Encoding.ASCII.GetBytes("HTTP/1.1 "+(code==null?"400 Bad Request":"200 OK")+"\r\nContent-Type: text/plain\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nConnection: close\r\nContent-Length: "+msg.Length+"\r\n\r\n"+msg);
      try{await stream.WriteAsync(reply,0,reply.Length);}catch(IOException){}
      if(code!=null)return code;
     }
    }
   }
   throw new OperationCanceledException();
  }finally{listener.Stop();}
 }
 static async Task<Dict> Request(string url,string bearer=null,Dictionary<string,string> form=null){
  using(var req=new HttpRequestMessage(form==null?HttpMethod.Get:HttpMethod.Post,url)){
   if(form!=null){form["client_id"]=Client;req.Content=new FormUrlEncodedContent(form);}
   if(bearer!=null)req.Headers.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",bearer);
#if CHECK13
   if(ResponseTest!=null)return Market.Json().Deserialize<Dict>(ResponseTest(url,bearer,form));
#endif
   using(var r=await http.SendAsync(req)){
    if(!r.IsSuccessStatusCode)throw new InvalidOperationException("Roblox returned HTTP "+(int)r.StatusCode+". Check permissions and reconnect.");
    if(url==Root+"token/revoke")return null;
    return Market.Json().Deserialize<Dict>(await r.Content.ReadAsStringAsync());
   }
  }
 }
 static void Tokens(Link13 link,Dict d){
  link.access=Field(d,"access_token");if(link.access=="")throw new InvalidDataException();
  if(Field(d,"refresh_token")!="")link.refresh=Field(d,"refresh_token");
  link.until=Reading.Now+Convert.ToInt64(d["expires_in"])-60;
 }
 public static async Task<Link13> SignIn(CancellationToken cancel,bool inventory){
  string verifier=RandomText(),state=RandomText();
  string scope="openid profile"+(inventory?" user.inventory-item:read":"");
  string url=Root+"authorize?response_type=code&client_id="+Client+"&redirect_uri="+Uri.EscapeDataString(Redirect)+"&scope="+Uri.EscapeDataString(scope)+"&state="+state+"&code_challenge_method=S256&code_challenge="+Challenge(verifier);
  string code=await Listen(url,state,cancel);cancel.ThrowIfCancellationRequested();
  if(code=="")throw new OperationCanceledException();
  var link=new Link13{inventory=inventory};
  Tokens(link,await Request(Root+"token",null,new Dictionary<string,string>{{"grant_type","authorization_code"},{"code",code},{"code_verifier",verifier},{"redirect_uri",Redirect}}));
  var profile=await Request(Root+"userinfo",link.access);
  link.id=long.Parse(Field(profile,"sub"));if(link.id<=0)throw new InvalidDataException();
  link.name=Field(profile,"preferred_username");if(link.name=="")link.name=link.id.ToString();
  link.display=Field(profile,"name");link.picture=Field(profile,"picture");
  return link;
 }
 public static async Task Revoke(Link13 l){
  string token=String.IsNullOrEmpty(l.refresh)?l.access:l.refresh;
  if(!String.IsNullOrEmpty(token))await Request(Root+"token/revoke",null,new Dictionary<string,string>{{"token",token}});
 }
 internal static string Page(Dict page,HashSet<string> seen,List<string> ids){
  if(!page.ContainsKey("inventoryItems"))throw new InvalidDataException();
  foreach(Dict row in (System.Collections.IList)page["inventoryItems"]){
   var a=row.ContainsKey("assetDetails")?row["assetDetails"] as Dict:null;if(a==null)continue;
   string key=Field(row,"path");if(key=="")key=Field(a,"instanceId");
   if(key!=""&&!seen.Add(key))continue;
   string id=Field(a,"assetId");if(id!="")ids.Add(id);
  }
  return Field(page,"nextPageToken");
 }
 public static async Task Renew(Link13 l,Action save){
  if(l.until<=Reading.Now||String.IsNullOrEmpty(l.access)){
   if(String.IsNullOrEmpty(l.refresh))throw new InvalidOperationException("Session expired. Connect again.");
   Tokens(l,await Request(Root+"token",null,new Dictionary<string,string>{{"grant_type","refresh_token"},{"refresh_token",l.refresh}}));save();
  }
 }
 public static async Task<List<string>> Inventory(Link13 l,Action save,CancellationToken cancel){
  await Renew(l,save);
  var seen=new HashSet<string>();var pages=new HashSet<string>();var ids=new List<string>();string cursor="";
  do{
   cancel.ThrowIfCancellationRequested();
   if(!pages.Add(cursor)||pages.Count>200)throw new InvalidOperationException("Incomplete inventory. Retry later.");
   var response=await Request("https://apis.roblox.com/cloud/v2/users/"+l.id+"/inventory-items?maxPageSize=100"+(cursor==""?"":"&pageToken="+Uri.EscapeDataString(cursor)),l.access);
   cursor=Page(response,seen,ids);
  }while(cursor!="");
  return ids;
 }
}
