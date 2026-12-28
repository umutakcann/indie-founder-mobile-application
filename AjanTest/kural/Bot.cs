using System;using System.Linq;using System.Collections.Generic;using IndieFounder;using UnityEngine;
static class IfBot{
 static void T(string n,bool ok,string d="")=>Console.WriteLine((ok?"GECTI ":"KALDI ")+n+"  "+d);
 static void Log(Game g,string m)=>Console.WriteLine($"  [{g.S.playSeconds/60:0.0}dk L{g.S.level} ${g.S.cash:0} hayran {g.S.fans:0}] {m}");
 public static Game New(int bg=0){var s=Game.NewRun(new Look(),bg,"Test");s.tut3d=999;var g=new Game(s);g.EnsureGoals();return g;}
 static Project Draft(Game g){var st=g.Stats();Project best=null;float bv=-1;for(int z=0;z<D.Sizes.Length;z++)for(int ge=0;ge<D.Genres.Length;ge++)for(int t=0;t<D.Topics.Length;t++)for(int gr=0;gr<D.Graphics.Length;gr++)for(int pl=0;pl<D.Platforms.Length;pl++)for(int au=0;au<D.Audio.Length;au++){
   var p=new Project{gameName="Oyun",genreId=ge,topicId=t,sizeId=z,graphicsLevel=gr,platformId=pl,audioLevel=au};if(Calc.CannotStart(p,st,g.S.cash)!=null)continue;p.quality=Calc.Quality(p,st);p.repeats=Balance.Repeats(g.S,ge,t);
   float v=(Calc.ForecastCopies(p,g.S.reputation,1)*Calc.Net(p)-Calc.Cost(p))/(Calc.Size(p).work+20);if(v>bv){bv=v;best=p;}}return best;}
 public static int diff=0;
 static void Round(Game g){var j=JsonUtility.ToJson(g.S);var d=Game.FromJson(j);var k=JsonUtility.ToJson(d);if(j!=k){diff++;if(diff<4){int i=0;while(i<j.Length&&i<k.Length&&j[i]==k[i])i++;int f=Math.Max(0,i-60);Console.WriteLine("  KAYIT FARKI "+j.Substring(f,Math.Min(140,j.Length-f))+" <<>> "+k.Substring(f,Math.Min(140,k.Length-f)));}}}
 public static Game Play(double hours,bool hire,float dt=.05f,bool verbose=true,SortedDictionary<int,List<double>> oran=null){var g=New();double dkBas=0;int dkSev=1;double first=-1,min=1e9;float acc=0;int lv=1;int stuck=0;double neg=-1;int n=(int)(hours*3600/dt);
  for(int i=0;i<n;i++){g.Tick(dt);acc+=dt;min=Math.Min(min,g.S.cash);if(first<0&&g.S.gameRevenue>0){first=g.S.playSeconds;if(verbose)Log(g,"ILK GELIR");}
   if(g.S.level>lv){lv=g.S.level;if(verbose)Log(g,"seviye "+lv+" oyun="+g.S.publishedGames);}
   if(acc<1)continue;acc=0;var S=g.S;
   if(neg<0&&S.cash<0){neg=S.playSeconds;Log(g,"PARA EKSIDE kadro="+S.staff.Count+" sahne="+S.stage);}
   if(g.Active==null){var p=Draft(g);if(p==null)stuck++;else g.StartProject(p);}
   else if(Flavor.PendingPhase(g.Active)>=0)g.ChooseFocus(1);
   else if(g.CannotPublish()==null)g.Publish();
   for(int t=0;t<S.daily.tasks.Count;t++)g.ClaimGoal(t);
   if(!S.gig.on)g.StartGig();else if((S.gig.until-=1000)<=Game.NowMs)g.ClaimGig(); // saatlik iş oyun saatiyle ilerler (gerçek saat testte akmaz)
   foreach(var m in S.mail.Where(m=>!string.IsNullOrEmpty(m.offer)&&m.state==0).ToList())if(m.offer!="publisher")g.ResolveOffer(m,true);
   if(hire){foreach(var id in new[]{"keyboard0","monitor0","poster0","lamp0","tablet0","mic0"})if(S.cash>D.Item(id).price+100&&g.CannotBuy(D.Item(id))==null)g.Buy(id);
    g.EnsureCandidates();var e=S.cand.FirstOrDefault(c=>g.CannotHire(c)==null&&S.cash>Game.HireCostOf(c)+400);if(e!=null&&g.Hire(e.id))Log(g,"ise alim "+e.role+" maas "+Game.SalaryOf(e));
    if(g.CannotMove()==null&&S.cash>D.Stages[S.stage+1].moveCost+500){g.MoveOffice();Log(g,"tasindi "+D.Stages[S.stage].name);} if(g.CannotExpand()==null&&S.cash>8000){g.StartExpand();}}
   if((int)S.playSeconds%60==0){Round(g);if(oran!=null){if(dkSev==S.level){if(!oran.ContainsKey(dkSev))oran[dkSev]=new List<double>();oran[dkSev].Add(S.lifetimeEarned-dkBas);}dkBas=S.lifetimeEarned;dkSev=S.level;}}
   if((int)S.playSeconds%3600==0&&verbose)Log(g,$"DURUM oyun={S.publishedGames} gelir={S.gameRevenue:0} kadro={S.staff.Count} takiliSn={stuck}");}
  Console.WriteLine($"  SON ilkGelir={first:0}sn enAz={min:0} takiliSn={stuck} kayitFark={diff}");return g;}
 public static void Run(){
  Console.WriteLine("== tek basina 3 saat");Play(3,false);Console.WriteLine("== ise alan/buyuyen 6 saat");Play(6,true);
  { var g=New();g.S.level=5;g.S.xp=0;g.S.stage=1;g.S.cash=-5;g.S.publishedGames=1;var p=g.NewDraft();T("eksi parada bedava oyun baslatilir",g.StartProject(p),"cevap: "+g.CannotStartProject(p)+" maliyet="+Calc.Cost(p));
    for(int i=0;i<36000;i++)g.Tick(.1f);T("eksi paradan 1 saatte cikis",g.S.cash>=0,"para="+g.S.cash.ToString("0")+" (kira, iflas/kurtarma yok)");}
  { var g=New();g.S.level=3;g.S.stage=1;g.S.cash=100;g.S.publishedGames=1;for(int i=0;i<1300;i++)g.Tick(.1f);Log(g,"ortak ofis, 100$, oyun baslatmadan 2 dk"); T("dogal yoldan kilit: bedava proje acilir",g.CannotStartProject(g.NewDraft())==null,g.CannotStartProject(g.NewDraft()));}
  { var g=New();int c=0;g.S.level=2;while(g.GrantReward("build"))c++;T("insaat yokken odul harcanmaz",c==0,"harcanan="+c);}
  { var g=New();foreach(var t in g.S.daily.tasks)t.prog=t.target;for(int i=0;i<g.S.daily.tasks.Count;i++)g.ClaimGoal(i);var c=g.S.cash;for(int i=0;i<g.S.daily.tasks.Count;i++)g.ClaimGoal(i);T("gorev odulu bir kez",c==g.S.cash);
    var d=g.S.daily.date;g.S.daily.date="2030-01-01";g.EnsureGoals();T("saat geri alininca gorevler sifirlanir(suistimal)",g.S.daily.tasks.All(t=>t.claimed),"yeniden alinabilir");}
  { var g=New();g.StartProject(g.NewDraft());g.Active.focus.AddRange(new[]{1,1,1});for(int i=0;i<900;i++)g.Tick(.1f);g.Publish();for(int i=0;i<100;i++)g.Tick(.1f);var j=JsonUtility.ToJson(g.S);var h=new Game(Game.FromJson(j));T("kapaliyken satis surmez",h.S.cash==g.S.cash&&JsonUtility.ToJson(h.S)==j);
    var a=new Game(Game.FromJson(j));var b=new Game(Game.FromJson(j));for(int i=0;i<36000;i++)a.Tick(1/60f);for(int i=0;i<2000;i++)b.Tick(.3f);Console.WriteLine($"  60fps {a.S.cash:0.0} / 0.3sn adim {b.S.cash:0.0}");
    var z=new Game(Game.FromJson(j));z.Tick(3600);Console.WriteLine($"  tek 3600sn adim para={z.S.cash:0} pop={z.S.projects[0].popularity}");
    h.Tick(float.NaN);Console.WriteLine("  NaN adim para="+h.S.cash);}
  { var g=New();g.S.room.building=true;g.S.room.bdir="x";g.S.room.btotal=20;g.S.room.buntil=Game.NowMs+20000+365.0*864e5;for(int i=0;i<100;i++)g.Tick(.1f);T("saat 1 yil geri alininca insaat takilmaz",g.BuildLeft<=20,"kalan sn="+g.BuildLeft);}
  { // hata mektubu yanlis oyuna islenir mi
    var g=New();g.S.projects.Add(new Project{gameName="A",isPublished=true,review=70,popularity=1});var m=new Mail{offer="bug",amount=60,until=3,kind="offer",subject="Game-breaking bug in A"};g.S.mail.Insert(0,m);g.S.projects.Add(new Project{gameName="B",isPublished=true,review=80,popularity=1});g.ResolveOffer(m,false);T("A'daki hatayi yok saymak A'yi etkiler",g.S.projects[0].review==67&&g.S.projects[1].review==80,$"A={g.S.projects[0].review} B={g.S.projects[1].review}");}
  { foreach(var bad in new[]{"","{","{}","null","{\"created\":true,\"version\":9}","{\"created\":true,\"version\":2,\"cash\":50}","{\"created\":true,\"version\":4,\"level\":4,\"cash\":\"NaN\"}"}){PlayerPrefs.D.Clear();PlayerPrefs.SetString(Game.SaveKey,bad);Game.DryRun=false;try{var d=Game.Load();Console.WriteLine("  bozuk '"+bad+"' -> "+(d==null?"null":"v"+d.version+" para="+d.cash)+" kopya="+PlayerPrefs.HasKey(Game.SaveKey+"_corrupt"));}catch(Exception e){Console.WriteLine("  COKTU "+bad+" "+e.GetType().Name);}Game.DryRun=true;}
    PlayerPrefs.D.Clear();}
 }}
