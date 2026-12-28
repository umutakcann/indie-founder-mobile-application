using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTests {
 /// <summary>S24 · Fixes after v0.20.0: free project in debt, letters that name a game, stored starter desk, device clock set back during construction.</summary>
 public class S24FixTests {
  bool dry;
  [SetUp] public void Up() { dry = Game.DryRun; Game.DryRun = true; }
  [TearDown] public void Down() { Game.DryRun = dry; FurnGrid.SetRoom(D.RoomMin, D.RoomMin); }
  static Game Fresh(double cash = 5000) { var s = Game.NewRun(new Look { name = "Tester" }, 1, "Test Co"); s.cash = cash; s.level = 5; s.tut3d = 999; return new Game(s); }
  static Project Released(Game g, string id) { var p = new Project { gameName = "Game " + id, projectId = id, isPublished = true, review = 70, popularity = 1, publishedDay = g.S.day }; g.S.projects.Add(p); g.S.publishedGames++; return p; }
  static Game Reload(Game g) => new Game(Game.FromJson(JsonUtility.ToJson(g.S)));
  /// <summary>Plays whole studio days until the market sends the wanted offer about the only released game.</summary>
  static Mail WaitFor(Game g, Project p, string offer) {
   for (int i = 0; i < 3000; i++) {
    var m = g.OpenOffer; if (m != null && m.offer == offer) return m;
    if (m != null) g.ResolveOffer(m, false);
    p.popularity = 1; g.S.cash = 5000; g.Tick(D.DaySeconds);
   }
   Assert.Fail("no " + offer + " offer arrived"); return null;
  }

  // ---- I1
  [Test] public void FreeProject_StartsInDebt() {
   var g = Fresh(-5); var p = g.NewDraft(); Assert.AreEqual(0, Calc.Cost(p)); Assert.IsNull(g.CannotStartProject(p)); Assert.IsTrue(g.StartProject(p)); Assert.AreEqual(-5, g.S.cash, .001);
  }
  [Test] public void PaidProject_StillNeedsCash() { var g = Fresh(-5); var p = g.NewDraft(); p.budget = D.BudgetStep; Assert.IsNotNull(g.CannotStartProject(p)); g.S.cash = p.budget; Assert.IsNull(g.CannotStartProject(p)); }

  // ---- I2
  [Test] public void IgnoredBug_HitsTheGameInTheLetter() {
   var g = Fresh(); var a = Released(g, "A"); var m = WaitFor(g, a, "bug"); var b = Released(g, "B");
   Assert.IsTrue(g.ResolveOffer(m, false)); Assert.AreEqual(67, a.review, .01); Assert.AreEqual(70, b.review, .01);
  }
  [Test] public void ExpiredBug_AfterReload_HitsTheGameInTheLetter() {
   var g = Fresh(); var a = Released(g, "A"); WaitFor(g, a, "bug"); Released(g, "B"); g = Reload(g);
   for (int i = 0; i < 4; i++) g.Tick(D.DaySeconds);
   Assert.AreEqual(67, g.S.projects[0].review, .01); Assert.AreEqual(70, g.S.projects[1].review, .01);
  }
  [Test] public void Streamer_PlaysTheGameInTheLetter() {
   var g = Fresh(); var a = Released(g, "A"); var m = WaitFor(g, a, "streamer"); var b = Released(g, "B"); a.popularity = b.popularity = .5f;
   Assert.IsTrue(g.ResolveOffer(m, true)); Assert.AreEqual(.7, a.popularity, .01); Assert.AreEqual(.5, b.popularity, .01);
  }
  [Test] public void OldLetterWithoutGame_KeepsOldBehaviour() {
   var g = Fresh(); var a = Released(g, "A"); var b = Released(g, "B"); g.S.mail.Insert(0, new Mail { offer = "bug", kind = "offer", from = "Angry players", amount = 60, until = 99 });
   Assert.AreEqual(4, g.S.version); Assert.IsTrue(g.ResolveOffer(g.OpenOffer, false)); Assert.AreEqual(70, a.review, .01); Assert.AreEqual(67, b.review, .01);
  }

  // ---- I3
  static int GiftsPlaced(Game g) => g.S.placed3d.Count(p => p.gift);
  static Game InScene() { var g = Fresh(); g.S.placed3d.RemoveAll(p => p.id.StartsWith("st_")); Furn3D.AdoptScene(g.S); return g; }
  [Test] public void FirstVisit_PlacesTheFreeStation() { var g = InScene(); Assert.AreEqual(3, GiftsPlaced(g)); Assert.IsNull(RoomRules.CheckRoom(g.S.placed3d)); }
  [Test] public void StoredStarterDesk_StaysStoredAfterReload() {
   var g = InScene(); var e = new RoomEditSession(g); foreach (var p in e.Placed.Where(p => p.gift && p.parent == "").ToList()) Assert.IsTrue(e.Store(p.uid));
   Assert.IsNull(e.Commit()); Assert.AreEqual(0, GiftsPlaced(g));
   g = Reload(g); Furn3D.AdoptScene(g.S); Assert.AreEqual(0, GiftsPlaced(g)); Assert.AreEqual(3, g.S.stored3d.Count(p => p.gift), "still owned");
  }
  [Test] public void MigratedV3Save_GetsAStationInTheScene() {
   var g = Fresh(); g.S.placed3d.Clear(); g.S.stored3d.Clear(); g.S.version = 3; g = Reload(g); Furn3D.AdoptScene(g.S);
   Assert.AreEqual(3, GiftsPlaced(g)); Assert.AreEqual(1, Stations.Find(g.S.placed3d).Count(x => x.Ok));
  }

  // ---- I4
  [Test] public void ClockSetBack_BuildNeverTakesLongerThanItsTime() {
   var g = Fresh(); Assert.IsTrue(g.StartExpand(), g.S.lastMessage); float total = g.S.room.btotal; g.S.room.buntil += 365.0 * 864e5;
   Assert.LessOrEqual(g.BuildLeft, total); g.Tick(.1f); Assert.LessOrEqual(g.S.room.buntil, Game.NowMs + total * 1000.0); Assert.IsTrue(g.S.room.building);
  }
  [Test] public void NormalBuild_KeepsItsCountdown() {
   var g = Fresh(); g.StartExpand(); g.S.room.buntil = Game.NowMs + 5000; double until = g.S.room.buntil; g.Tick(.1f); Assert.AreEqual(until, g.S.room.buntil, .001);
   g.S.room.buntil = Game.NowMs - 1; g.Tick(.1f); Assert.IsFalse(g.S.room.building);
  }
 }
}
