using System;using System.Linq;using System.Collections.Generic;using IndieFounder;
// Ekonomi ölçümü: 1 ve 6 saatlik oyunda gelir, para ve seviye (IfBot.Play ile aynı oyuncu). Çalıştırma: dotnet run -c Release -- 4 [tur] [tek|buyuyen] [saat]
static class IfBot4{
 static double Orta(List<double> v){v.Sort();return v.Count==0?0:v[v.Count/2];}
 public static void Run(int tur,string kim=null,int yalniz=0){
  foreach(var hire in new[]{false,true})foreach(var saat in new[]{1,6}){if(kim!=null&&kim!=(hire?"buyuyen":"tek")||yalniz>0&&saat!=yalniz)continue;
   var kazanc=new List<double>();var para=new List<double>();var sev=new List<double>();var oran=new SortedDictionary<int,List<double>>();
   for(int i=0;i<tur;i++){var g=IfBot.Play(saat,hire,.1f,false,oran);kazanc.Add(g.S.lifetimeEarned);para.Add(g.S.cash);sev.Add(g.S.level+g.S.xp/(double)D.XpToNext(g.S.level));}
   Console.WriteLine($"EKO {(hire?"buyuyen":"tek")} {saat} sa x{tur}: satis ort={kazanc.Average():0} ortanca={Orta(kazanc):0} para ort={para.Average():0} seviye ort={sev.Average():0.00}");
   if(saat==6)Console.WriteLine("  satis $/dk seviyeye gore: "+string.Join("  ",oran.Select(o=>$"L{o.Key}={o.Value.Average():0}")));}
 }}
