using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

class OwnerSearch18 {
 public Dictionary<string,Item> prices;
 public string[] banned;
 public long user,target;
 public int tolerance;
 public string wanted;
 public string[] outgoing;
 public BotRule17 rule;
 public long Cost {get{return outgoing.Sum(id=>prices[id].Price);}}
 public long Minimum {get{return rule==null?Math.Max(Cost,(long)Math.Ceiling(target*(100m-tolerance)/100)):(long)Math.Ceiling(Cost*(100m+rule.gain)/100);}}
 public int MinCount {get{return rule!=null&&!rule.upgrade?outgoing.Length+1:1;}}
 public int MaxCount {get{return rule!=null&&rule.upgrade?outgoing.Length-1:4;}}
 bool Eligible(Item x){
  long n;
  return long.TryParse(x.id,out n)&&n>0&&String.IsNullOrEmpty(x.bundle)&&x.Price>0&&!x.projected&&!x.hyped&&!banned.Contains(x.id)&&!outgoing.Contains(x.id);
 }
 public IEnumerable<Item> Targets(){
  if(outgoing.Any(id=>!prices.ContainsKey(id)||prices[id].Price<=0||prices[id].projected||prices[id].hyped))yield break;
  long floor=Minimum;
  long ceiling=rule==null?(long)(target*(100m+tolerance)/100):long.MaxValue;
  if(ceiling<floor)yield break;
  var pool=prices.Values.Where(x=>Eligible(x)&&x.Price<=ceiling).ToList();
  if(!String.IsNullOrWhiteSpace(wanted)){
   long exact;
   var matches=long.TryParse(wanted,out exact)?pool.Where(x=>x.id==wanted):Item.Find(pool,wanted);
   foreach(var x in matches.Where(x=>MaxCount>1||x.Price>=floor).Take(8))yield return x;
   yield break;
  }
  var groups=Enumerable.Range(MinCount,MaxCount-MinCount+1).Select(n=>pool
   .Where(x=>x.Price*n>=floor&&x.Price*n<=ceiling)
   .OrderBy(x=>x.Price).ThenByDescending(x=>x.Quality).Take(8).ToArray()).ToList();
  var available=new HashSet<string>();
  for(int i=0;i<8;i++)foreach(var g in groups)if(g.Length>i&&available.Add(g[i].id))yield return g[i];
  foreach(var candidate in pool.Where(x=>x.Price*MaxCount>=floor).OrderBy(x=>Math.Abs(x.Price-Minimum/(double)MaxCount)).Take(8))
   if(available.Add(candidate.id))yield return candidate;
 }
 public Match15 Propose(long peer,string name,string anchor,IEnumerable<string> inventory,long now){
  if(user<=0||peer<=0||peer==user||!prices.ContainsKey(anchor)||!Eligible(prices[anchor]))return null;
  if(rule!=null&&(!rule.enabled||rule.user!=user||!rule.Valid()))return null;
  var owned=inventory.Where(id=>prices.ContainsKey(id)&&Eligible(prices[id])).ToList();
  if(!owned.Remove(anchor))return null;
  var first=prices[anchor];long cost=Cost,minimum=Minimum;
  long maximum=rule==null?(long)(target*(100m+tolerance)/100):long.MaxValue;
  if(first.Price>maximum||maximum<minimum)return null;
  Match15 best=null;
  for(int n=MinCount;n<=MaxCount;n++){
   double mid=(minimum-first.Price)/(double)Math.Max(1,n-1);
   if(n>1&&first.Price>=minimum&&best!=null)break;
   var pool=owned.Select(id=>prices[id]).Where(x=>x.Price+first.Price<=maximum)
    .OrderBy(x=>Math.Abs(x.Price-mid)).Take(26).OrderBy(x=>x.Price).ToArray();
   var group=new Item[n];group[0]=first;
   Action<int,int,long> visit=null;
   visit=(depth,index,sum)=>{
    if(depth==n){
     if(sum<minimum||sum>maximum||rule!=null&&!rule.Accept(n,cost,sum))return;
     if(best!=null&&Math.Abs(best.total-(rule==null?target:minimum))<=Math.Abs(sum-(rule==null?target:minimum)))return;
     var proposal=new TradeAd{uid=peer,name=name,stamp=now,take=outgoing,give=group.Select(x=>x.id).ToArray()};
     best=Match15.Find(new[]{proposal},prices,outgoing,user,rule==null?target:cost,tolerance,wanted,banned,now,rule).FirstOrDefault()??best;
     return;
    }
    for(int i=index;i<=pool.Length-(n-depth);i++){
     if(sum+pool[i].Price>maximum)break;
     group[depth]=pool[i];visit(depth+1,i+1,sum+pool[i].Price);
    }
   };
   visit(1,0,first.Price);
  }
  if(best!=null)best.fromOwner18=true;return best;
 }
}
partial class TradeLens {
 int ownerOffset18;
 string stats18="";
 async Task<Match15[]> Discover18(Dictionary<string,Item> prices,int epoch,Func<string,string,Task<string>> request){
  var plans=(active17??new BotRule17[]{null}).Select(r=>new OwnerSearch18{
   prices=prices,user=owner15,target=extra.botTarget,tolerance=extra.botTolerance,banned=extra.banned.ToArray(),
   rule=r,outgoing=r==null?selected15:r.ids,wanted=r==null?extra.botWanted:r.wanted
  }).ToArray();
  var batches=plans.Select(p=>p.Targets().Distinct().ToArray()).ToArray();
  var seeds=Enumerable.Range(0,32).SelectMany(i=>batches.Where(b=>b.Length>i).Select(b=>b[i])).Distinct().ToArray();
  var hits=new List<Match15>();int checkedCount=0,failed=0,sources=0,privateCount=0,stale=0,errors=0;
  var seen=new Dictionary<long,List<string>>();int offset=ownerOffset18++;
  if(seeds.Length==0){stats18=plans.Any(p=>!String.IsNullOrWhiteSpace(p.wanted))?"No eligible target matches Must include. Check the asset ID, price range or rule.":"No eligible target fits this range. Check your outgoing items, exclusions and value.";return hits.ToArray();}
  var chosen=seeds.Skip((offset*4)%seeds.Length).Concat(seeds).Distinct().Take(4).ToArray();
  Func<bool> live=()=>Current15(epoch);
  int calls=0;bool limited=false,timedOut=false;
  var watch=System.Diagnostics.Stopwatch.StartNew();
  Func<string,string,Task<string>> fetch=async(url,body)=>{
   if(limited||timedOut||!live()||++calls>40)throw new OperationCanceledException();
   try{
    int ms=45000-(int)watch.ElapsedMilliseconds;
    if(ms<=0){timedOut=true;throw new TimeoutException();}
    var task=request(url,body);
    if(!task.IsCompleted&&await Task.WhenAny(task,Task.Delay(ms))!=task){timedOut=true;throw new TimeoutException();}
    return await task;
   }catch(Exception ex){if(ex.Message.StartsWith("Rate limited"))limited=true;throw;}
  };
  foreach(var seed in chosen){
   if(limited||timedOut||!live()||calls>=40)break;
   note15.Text="Finding public owners of "+seed.name+" ...";
   Progress19(note15.Text);
   OwnersPage page;
   try{page=await OwnersPage.Load(seed.id,"",false,"",fetch,live);}
   catch{errors++;continue;}
   var owners=page.copies.Keys.Where(k=>k!=owner15&&k>0).ToArray();
   if(owners.Length==0&&!page.sellers&&page.next!=""&&live()&&!limited&&!timedOut){
    try{page=await OwnersPage.Load(seed.id,page.next,false,"",fetch,live);owners=page.copies.Keys.Where(k=>k>0&&k!=owner15).ToArray();}catch{errors++;}
   }
   if(owners.Length==0)continue;
   sources++;
   int readable=0;
   foreach(var uid in owners.Skip((offset*4)%owners.Length).Concat(owners).Distinct().Take(8)){
    if(readable>=4)break;
    if(limited||timedOut||!live()||calls>=40)break;
    string name;if(!page.names.TryGetValue(uid,out name))name="User "+uid;
    List<string> bag;
    if(!seen.TryGetValue(uid,out bag)){
     note15.Text="Checking "+name+" for available items ...";
     if(!hits.Any())Progress19(note15.Text+"   /   "+checkedCount+" read, "+failed+" unavailable");
     try{
      var api=new Api();await api.LoadId(uid,fetch);
      bag=api.ids;checkedCount++;
     }catch(Exception ex){failed++;if(ex.Message.StartsWith("Access denied"))privateCount++;bag=null;}
     seen[uid]=bag;
    }
    if(!live())break;
    if(bag==null)continue;
    if(!bag.Contains(seed.id)){stale++;continue;}
    readable++;
    foreach(var plan in plans){
     var match=plan.Propose(uid,name,seed.id,bag,Reading.Now);
     if(match!=null){
      hits.Add(match);
      if(!auto15.Checked)Hits19(hits.GroupBy(m=>m.ad.uid).Select(g=>g.First()));
     }
    }
   }
  }
  stats18=limited?"Roblox rate limit reached. Wait before retrying.":timedOut?"Search timed out. Try again in a moment.":calls>=40?"Request limit reached. Search again for more owners.":
   sources==0?(errors>0?"Owner lookup failed. Check your connection and try again.":"No public owners or sellers found. Try another item."):
   checkedCount==0?"No readable inventories. "+privateCount+" access denied, "+(failed-privateCount)+" other failures. Try another owner search.":
   checkedCount+" inventories read, "+failed+" unavailable, "+stale+" missing the target or on hold."+(hits.Count==0?" No eligible bundle. Search again or adjust your filters.":"");
  var sorted=active17==null?hits.OrderBy(m=>Math.Abs(m.total-extra.botTarget)):hits.OrderByDescending(m=>m.Gain17);
  return sorted.GroupBy(m=>m.ad.uid).Select(g=>g.First()).Take(50).ToArray();
 }
}
