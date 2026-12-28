using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTests {
 /// <summary>S27 · The Projects window in Turkish: every option, phase and focus name, the messages that block a project, capitals and durations.
 /// Core keeps its English values; only the shown text changes.</summary>
 public class S27LocTests {
  bool dry;
  [SetUp] public void Up() { dry = Game.DryRun; Game.DryRun = true; }
  [TearDown] public void Down() { Game.DryRun = dry; }
  /// <summary>Names Turkish players use as they are. Anything else that comes back unchanged is a missing translation.</summary>
  static readonly string[] Same = { "RPG", "FPS", "PC", "Mini", "3D Low-poly", "Platformer" };
  static readonly string[] Phases = { "Live", "Ready", "Design", "Coding", "Testing" };
  static T In<T>(bool tr, System.Func<T> f) { bool was = Loc.TR; try { Loc.TR = tr; return f(); } finally { Loc.TR = was; } }
  static IEnumerable<string> OptNames => new[] { D.Genres, D.Topics, D.Platforms, D.Sizes, D.Graphics, D.Audio }.SelectMany(x => x).Select(o => o.name);
  static IEnumerable<string> FlavorTexts => Flavor.PhaseNames.Concat(Flavor.PhaseAsk).Concat(Flavor.Focuses.SelectMany(x => x).SelectMany(f => new[] { f.name, f.line }));
  static void Translated(string en, string tr) {
   Assert.IsFalse(string.IsNullOrWhiteSpace(tr), en);
   if (Same.Contains(en)) Assert.AreEqual(en, tr); else Assert.AreNotEqual(en, tr, "no Turkish text for: " + en);
  }

  // ---- names
  [Test] public void EveryOption_HasTurkish() { Assert.AreEqual(28, OptNames.Count()); foreach (var n in OptNames) Translated(n, In(true, () => Loc.Name(n))); }
  [Test] public void EveryPhaseAndFocus_HasTurkish() { Assert.AreEqual(24, FlavorTexts.Count()); foreach (var n in FlavorTexts) Translated(n, In(true, () => Loc.Name(n))); }
  [Test] public void EveryWorkPhase_HasTurkish() {
   var seen = new HashSet<string> { Calc.Phase(new Project { isPublished = true }) }; for (int i = 0; i <= 100; i++) seen.Add(Calc.Phase(new Project { developmentProgress = i / 100f }));
   Assert.IsTrue(seen.SetEquals(Phases)); foreach (var n in seen) Translated(n, In(true, () => Loc.Name(n)));
  }
  [Test] public void EveryFounderStatus_HasTurkish() { foreach (var n in new[] { "Idle", "Walking", "Working", "Coding" }) { Translated(n, In(true, () => Loc.FounderStatus(n))); Assert.AreEqual(n, In(false, () => Loc.FounderStatus(n))); } }
  [Test] public void NamesInOneGroup_StayDifferent() {
   foreach (var g in new[] { D.Genres, D.Topics, D.Platforms, D.Sizes, D.Graphics, D.Audio }) Assert.AreEqual(g.Length, g.Select(o => In(true, () => Loc.Name(o.name))).Distinct().Count());
   foreach (var g in Flavor.Focuses) Assert.AreEqual(g.Length, g.Select(f => In(true, () => Loc.Name(f.name))).Distinct().Count());
  }
  [Test] public void GenreNames_AreNotThePlatformHeading() { foreach (var o in D.Genres) Assert.AreNotEqual("Platform", In(true, () => Loc.Name(o.name))); }
  [Test] public void English_IsUnchanged() { foreach (var n in OptNames.Concat(FlavorTexts).Concat(Phases)) Assert.AreEqual(n, In(false, () => Loc.Name(n))); }
  [Test] public void UnknownName_FallsBackToEnglish() { Assert.AreEqual("Roguelike", In(true, () => Loc.Name("Roguelike"))); Assert.IsNull(In(true, () => Loc.Name(null))); }
  [TestCase("Puzzle", "Bulmaca")] [TestCase("Sci-fi", "Bilim kurgu")] [TestCase("Medieval", "Orta Çağ")] [TestCase("Console", "Konsol")] [TestCase("Small", "Küçük")] [TestCase("Production", "Üretim")] [TestCase("Bug hunt", "Hata avı")]
  public void KnownNames(string en, string tr) { Assert.AreEqual(tr, In(true, () => Loc.Name(en))); }

  // ---- why a project can't start, publish or update: messages come from the real rules
  static readonly Regex EnglishWord = new Regex(@"\b(Level|Server|Requires|Give|name|needs|project|Publish|Finish|updates?|costs|energy|Max|active|before|development)\b");
  static void BlockedIn(string en, string tr) {
   Assert.IsNotNull(en); Assert.AreNotEqual(en, tr, "no Turkish text for: " + en); Assert.IsFalse(EnglishWord.IsMatch(tr), "half translated: " + tr);
   Assert.AreEqual(string.Join(",", Regex.Matches(en, @"\d+").Cast<Match>().Select(m => m.Value)), string.Join(",", Regex.Matches(tr, @"\d+").Cast<Match>().Select(m => m.Value)), "numbers kept: " + tr);
   Assert.AreEqual(en, In(false, () => Loc.WhyProject(en)));
  }
  static string Tr(string en) => In(true, () => Loc.WhyProject(en));
  static Game Fresh(double cash = 5000, int level = 1) { var s = Game.NewRun(new Look { name = "Tester" }, 1, "Test Co"); s.cash = cash; s.level = level; s.tut3d = 999; return new Game(s); }
  [Test] public void EveryLockedOption_SaysWhyInTurkish() {
   int n = 0;
   foreach (var o in new[] { D.Genres, D.Topics, D.Platforms, D.Sizes, D.Graphics, D.Audio }.SelectMany(x => x)) foreach (var st in new[] { new Stats { level = 0 }, new Stats { level = 99, capacity = 0 } }) { var why = Calc.Locked(o, st); if (why == null) continue; n++; BlockedIn(why, Tr(why)); }
   Assert.AreEqual(30, n, "28 levels + 2 sizes that need a server");
  }
  [Test] public void EveryStartBlock_IsTurkish() {
   var rich = new Stats { level = 99, capacity = 9 }; var all = new List<string> { Calc.CannotStart(new Project { gameName = " " }, rich, 1e6) };
   void Locked(Project p) { p.gameName = "A"; for (int lv = 0; lv < 16; lv++) { var w = Calc.CannotStart(p, new Stats { level = lv }, 1e6); if (w != null) all.Add(w); } var srv = Calc.CannotStart(p, new Stats { level = 99 }, 1e6); if (srv != null) all.Add(srv); }
   for (int i = 0; i < D.Genres.Length; i++) Locked(new Project { genreId = i }); for (int i = 0; i < D.Topics.Length; i++) Locked(new Project { topicId = i });
   for (int i = 0; i < D.Platforms.Length; i++) Locked(new Project { platformId = i }); for (int i = 0; i < D.Sizes.Length; i++) Locked(new Project { sizeId = i });
   for (int i = 0; i < D.Graphics.Length; i++) Locked(new Project { graphicsLevel = i }); for (int i = 0; i < D.Audio.Length; i++) Locked(new Project { audioLevel = i });
   all.Add(Calc.CannotStart(new Project { gameName = "A", platformId = 2, budget = 300 }, rich, 0));
   var g = Fresh(); g.S.projects.Add(new Project { gameName = "A" }); g.S.activeProject = 0; Assert.IsNotNull(g.Active); all.Add(g.CannotStartProject(g.NewDraft()));
   Assert.IsTrue(all.Contains("Requires Server.")); Assert.IsTrue(all.Contains("This project needs $2800.")); foreach (var w in all.Distinct()) BlockedIn(w, Tr(w));
  }
  [Test] public void EveryPublishAndUpdateBlock_IsTurkish() {
   var g = Fresh(0); var all = new List<string> { g.CannotPublish(), g.CannotUpdate(0) };
   g.S.projects.Add(new Project { gameName = "A", isPublished = true, updates = D.MaxUpdates }); all.Add(g.CannotUpdate(0));
   g.S.projects[0].updates = 0; all.Add(g.CannotUpdate(0));
   bool en = D.UseEnergy; try { D.UseEnergy = true; g.S.cash = 1e6; g.S.energy = 0; all.Add(g.CannotUpdate(0)); } finally { D.UseEnergy = en; } // the switch is off in the game; the rule still has the line
   g.S.projects.Add(new Project { gameName = "B", developmentProgress = .45f }); g.S.activeProject = 1; all.Add(g.CannotPublish());
   Assert.AreEqual(6, all.Distinct().Count()); foreach (var w in all) BlockedIn(w, Tr(w));
  }
  [Test] public void ProjectWhy_MatchesExactly_AndLeavesOthersAlone() {
   Assert.IsNull(Tr(null)); Assert.AreEqual("Gereken: Seviye 12.", Tr("Requires Level 12.")); Assert.AreEqual("Gereken: Sunucu.", Tr("Requires Server."));
   foreach (var s in new[] { "", "Level", "Level up", "Requires a desk.", "This project needs love.", "The door must stay clear." }) Assert.AreEqual(s, Tr(s));
  }

  // ---- the room and store messages still go through Loc.Why
  [TestCase("That would block the way to your desk.", "Bir sandalyeye ya da kapıya giden yolu kapatıyor.")] [TestCase("Overlaps Sofa.", "Başka bir eşyayla çakışıyor.")] [TestCase("Outside the room.", "Oda sınırlarının dışında.")]
  [TestCase("That rotation is not supported.", "Bu yön desteklenmiyor.")] [TestCase("An item cannot stand on itself.", "Eşya kendi üstüne konamaz.")] [TestCase("Wall pieces go on the back walls.", "Bu eşya bir duvara asılmalı.")]
  [TestCase("Put it on a desk.", "Boş bir masa yuvası gerekiyor.")] [TestCase("Not enough money.", "Yeterli paran yok.")] [TestCase("Requires Level 3.", "Gereken seviye: 3.")] [TestCase("Requires Server.", "Requires Server.")] [TestCase("Nothing selected.", "Nothing selected.")]
  public void RoomWhy_IsUnchanged(string en, string tr) { Assert.AreEqual(tr, In(true, () => Loc.Why(en))); Assert.AreEqual(en, In(false, () => Loc.Why(en))); }

  // ---- capitals, percent, time
  [Test] public void Upper_FollowsTheLanguage() {
   Assert.AreEqual("ÜRETİM", In(true, () => Loc.Upper("Üretim"))); Assert.AreEqual("CİLA", In(true, () => Loc.Upper("Cila"))); Assert.AreEqual("IŞIK İĞNE ÇÖĞÜŞ", In(true, () => Loc.Upper("ışık iğne çöğüş")));
   Assert.AreEqual("PRODUCTION", In(false, () => Loc.Upper("Production"))); Assert.AreEqual("I", In(false, () => Loc.Upper("i")));
  }
  [Test] public void Percent_AndTime() {
   Assert.AreEqual("45%", In(false, () => Loc.Pct(45))); Assert.AreEqual("%45", In(true, () => Loc.Pct(45))); Assert.AreEqual("-40%", In(false, () => Loc.Pct(-40))); Assert.AreEqual("-%40", In(true, () => Loc.Pct(-40)));
   foreach (float s in new[] { 0f, 9.2f, 59.5f, 60f, 125f, 3600f }) Assert.AreEqual(D.FmtDur(s), In(false, () => Loc.Dur(s)));
   Assert.AreEqual("2 dk 05 sn", In(true, () => Loc.Dur(125))); Assert.AreEqual("45 sn", In(true, () => Loc.Dur(45)));
  }
 }
}
