using System;using System.Linq;using System.Collections.Generic;using IndieFounder;using UnityEngine;
static class IfBot2{
 static void T(string n,bool ok,string d="")=>Console.WriteLine((ok?"GECTI ":"KALDI ")+n+"  "+d);
 static void Adopt(SaveData s){ // Foundation.Attach + AdoptScene ile ayni cagri sirasi (Foundation.cs:38-55)
  bool first=!s.placed3d.Any(p=>p.id.StartsWith("sc_"))&&!s.stored3d.Any(p=>p.id.StartsWith("sc_"));
  if(first)foreach(var p in s.placed3d.Where(p=>p.gift).ToList()){s.placed3d.Remove(p);p.parent="";s.stored3d.Add(p);}
  Furn3D.AddScenePieces(s);Furn3D.PlaceStoredStations(s);Furn3D.SyncDecor(s);}
 public static void Run(){
  { var g=IfBot.New();g.S.placed3d.RemoveAll(p=>p.id.StartsWith("st_"));Adopt(g.S);var e=new RoomEditSession(g);foreach(var p in e.Placed.Where(p=>p.gift&&p.parent=="").ToList())e.Store(p.uid);var why=e.Commit();int before=g.S.placed3d.Count(p=>p.gift);
    var d=Game.FromJson(JsonUtility.ToJson(g.S));Furn3D.AdoptScene(d);T("depoya kaldirilan bedava masa yeniden acilista depoda kalir",d.placed3d.Count(p=>p.gift)==before,$"once odada={before} acilinca odada={d.placed3d.Count(p=>p.gift)} commit={why}");}
  // hata mektubu: dogal oyunda yanlis oyun
  int bugs=0,wrong=0,exp=0;for(int r=0;r<10;r++){var g=IfBot.New();g.S.level=1;float acc=0;var of=new Dictionary<Mail,Project>();var rv=new Dictionary<Mail,float>();
   for(int i=0;i<36000;i++){g.Tick(.1f);foreach(var m in g.S.mail.Where(m=>m.offer=="bug"))if(!of.ContainsKey(m)){of[m]=g.S.projects.Last(p=>p.isPublished);rv[m]=of[m].review;bugs++;}
    foreach(var kv in of.Where(k=>k.Key.state==2&&k.Value!=null).ToList()){exp++;if(Math.Abs(rv[kv.Key]-3-kv.Value.review)>.01)wrong++;of[kv.Key]=null;}
    acc+=.1f;if(acc<1)continue;acc=0;if(g.Active==null){var p=g.NewDraft();p.topicId=g.S.publishedGames%2;p.genreId=g.S.publishedGames/2%2;g.StartProject(p);}else if(Flavor.PendingPhase(g.Active)>=0)g.ChooseFocus(1);else if(g.CannotPublish()==null)g.Publish();}}
  T("sure asimi cezasi mektuptaki oyuna gider",wrong==0,$"10 oyuncu x 1 saat: hata mektubu={bugs} suresi dolan={exp} yanlis oyuna ceza={wrong}");
 }}
