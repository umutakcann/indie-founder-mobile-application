using System;using System.Linq;using IndieFounder;using UnityEngine;
static class IfBot3{public static void Run(){
 // 25 dk dogal oyunla tasinma aninin parasi: 420-510$ (Bot2 ciktisi). Oyuncu parasini harcayip yeni oyun baslatmadan bakiyor.
 for(int t=0;t<3;t++){var g=IfBot.Play(.75,true,.05f,false);if(g.S.stage==0){if(g.S.cash<4500){Console.WriteLine($"  tur{t}: tasinamadi para={g.S.cash:0}");continue;}g.MoveOffice();}
  if(g.Active!=null){int gu=0;while(g.CannotPublish()!=null&&gu++<20000){g.Tick(.1f);if(Flavor.PendingPhase(g.Active)>=0)g.ChooseFocus(1);}g.Publish();}
  double c0=g.S.cash;double neg=-1;int k=0;for(;k<72000&&g.S.cash>=0;k++)g.Tick(.1f);neg=k/600.0;for(int i=0;i<3000;i++)g.Tick(.1f);
  Console.WriteLine($"  tur{t}: tasindi, para {c0:0} kadro={g.S.staff.Count}; oyun baslatmadan {neg:0.0} dk sonra eksi; 5 dk sonra para={g.S.cash:0}; bedava proje: {g.CannotStartProject(g.NewDraft())}");
  foreach(var e in g.S.staff.ToList())g.Fire(e.id);var j=JsonUtility.ToJson(g.S);
  foreach(var take in new[]{false,true}){int n=0;double sum=0,mx=0;for(int r=0;r<20;r++){var h=new Game(Game.FromJson(j));int q=0;for(;q<36000&&h.S.cash<0;q++){h.Tick(.1f);if(take)foreach(var m in h.S.mail.Where(m=>m.offer=="publisher"&&m.state==0).ToList())h.ResolveOffer(m,true);else foreach(var m in h.S.mail.Where(m=>!string.IsNullOrEmpty(m.offer)&&m.state==0).ToList())h.ResolveOffer(m,false);for(int d=0;d<h.S.daily.tasks.Count;d++)h.ClaimGoal(d);}if(h.S.cash>=0){n++;sum+=q/600.0;mx=Math.Max(mx,q/600.0);}}
   Console.WriteLine($"   kadro cikarildi, yayinci {(take?"kabul":"ret")}: 20 denemede 1 saatte kurtulan={n} ort={(n>0?sum/n:0):0.0} dk en uzun={mx:0.0}");}}
}}
