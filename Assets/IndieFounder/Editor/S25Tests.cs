using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTests {
 /// <summary>S25 · Real-time work that goes on while the game is closed (deliveries, the hourly job), five daily tasks, and the device clock moved back or forward.</summary>
 public class S25Tests {
  bool dry;
  [SetUp] public void Up() { dry = Game.DryRun; Game.DryRun = true; }
  [TearDown] public void Down() { Game.DryRun = dry; FurnGrid.SetRoom(D.RoomMin, D.RoomMin); }
  static Game Fresh(double cash = 5000, int level = 5) { var s = Game.NewRun(new Look { name = "Tester" }, 1, "Test Co"); s.cash = cash; s.level = level; s.tut3d = 999; return new Game(s); }
  static Game Reload(Game g) => new Game(Game.FromJson(JsonUtility.ToJson(g.S)));
  static string Day(int fromToday) => System.DateTime.Now.AddDays(fromToday).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
  /// <summary>Finishes and claims every daily task; returns the cash it paid.</summary>
  static double ClaimAll(Game g) { double c = g.S.cash; for (int i = 0; i < g.S.daily.tasks.Count; i++) { g.S.daily.tasks[i].prog = g.S.daily.tasks[i].target; g.ClaimGoal(i); } return g.S.cash - c; }

  // ---- daily tasks and the clock
  [Test] public void ClockSetBack_DailyTasksPayOnce() {
   var g = Fresh(); g.EnsureGoals(); Assert.Greater(ClaimAll(g), 0); g.S.daily.date = Day(1); // claimed "tomorrow", then the clock went back a day
   g.EnsureGoals(); Assert.AreEqual(0, ClaimAll(g), .001); Assert.IsTrue(g.S.daily.allClaimed);
  }
  [Test] public void NextDay_NewTasksAndStreak() {
   var g = Fresh(); g.EnsureGoals(); ClaimAll(g); g.S.daily.date = Day(-1); g.EnsureGoals();
   Assert.AreEqual(Game.TodayStr(), g.S.daily.date); Assert.IsFalse(g.S.daily.tasks.Any(t => t.claimed)); Assert.AreEqual(1, g.S.daily.streak);
  }
  [Test] public void ClockSetBack_RewardLimitStaysUsed() { var g = Fresh(); g.S.rewards = new Rewards { date = Day(1), used = D.RewardLimit }; Assert.AreEqual(0, g.RewardsLeft); }
  [Test] public void ClockFarAheadThenFixed_DailyTasksComeBack() {
   var g = Fresh(); g.EnsureGoals(); ClaimAll(g); g.S.daily.date = "2090-01-01"; g.S.rewards = new Rewards { date = "2090-01-01", used = D.RewardLimit };
   for (int i = 0; i < 60; i++) g.Tick(1); Assert.AreEqual("2090-01-01", g.S.daily.date);
   for (int i = 0; i < Game.ClockWait; i++) g.Tick(1);
   Assert.AreEqual(Game.TodayStr(), g.S.daily.date); Assert.AreEqual(0, ClaimAll(g), .001, "claimed stays claimed"); Assert.AreEqual(0, g.RewardsLeft);
  }
  [Test] public void Daily_TwoEasyTwoMediumOneHard() {
   foreach (int games in new[] { 0, 1 }) foreach (int level in new[] { 1, 5 }) {
    var g = Fresh(0, level); g.S.publishedGames = games; g.EnsureGoals(); var t = g.S.daily.tasks;
    Assert.AreEqual(5, t.Count); Assert.AreEqual(2, t.Count(x => x.tier == 1)); Assert.AreEqual(2, t.Count(x => x.tier == 2)); Assert.AreEqual(1, t.Count(x => x.tier == 3));
    Assert.AreEqual(5, t.Select(x => x.k + x.target).Distinct().Count(), "no task twice"); Assert.IsTrue(games > 0 || !t.Any(x => x.k == "update"));
    Assert.AreEqual(3 * g.GoalCash, t.Sum(x => g.GoalPay(x)), "same total as the three old tasks");
   }
  }
  [Test] public void OldSaveTasks_KeepFullPay() { var g = Fresh(); g.S.daily = new Daily { date = Game.TodayStr(), tasks = new List<Task> { new Task { k = "play", target = 1, prog = 1 }, new Task { k = "buy", target = 1 } } }; g = Reload(g); double c = g.S.cash; Assert.IsTrue(g.ClaimGoal(0)); Assert.AreEqual(c + g.GoalCash, g.S.cash, .001); }

  // ---- deliveries
  static Game Rich() { var g = Fresh(100000, 20); g.S.fans = 1e7; g.S.stage = D.Stages.Length - 1; return g; }
  static FurnDef Dear => Furn3D.Shop.OrderByDescending(f => D.DecorItem(f.decor).price).First();
  [Test] public void Delivery_FirstDeskAndLevelOneShopAreInstant_AndTheWaitIsCapped() {
   foreach (var f in Furn3D.Shop) { float s = FurnOps.DeliverySeconds(f); Assert.LessOrEqual(s, 1800, f.id); if (D.DecorItem(f.decor).lvl == 1) Assert.AreEqual(0, s, f.id); }
   var g = Fresh(); var uid = g.Order(Furn3D.Get("desk_wood"), "d"); Assert.IsNotNull(g.StoredByUid(uid)); Assert.AreEqual(0, g.S.orders.Count);
   Assert.Greater(FurnOps.DeliverySeconds(Dear), 60);
  }
  [Test] public void Order_PaysOnce_AndSurvivesReload() {
   var g = Rich(); double c = g.S.cash; var uid = g.Order(Dear, "o1"); Assert.AreEqual(uid, g.Order(Dear, "o1")); Assert.AreEqual(c - D.DecorItem(Dear.decor).price, g.S.cash, .001);
   g = Reload(g); Assert.AreEqual(1, g.S.orders.Count); Assert.IsNull(g.StoredByUid(uid)); g.Tick(.1f); Assert.AreEqual(1, g.S.orders.Count, "still on its way");
  }
  [Test] public void Order_ArrivesWhileClosed_Once() {
   var g = Rich(); var uid = g.Order(Dear, "o2"); g.S.orders[0].until = Game.NowMs - 1; g = Reload(g); string told = null; var before = Game.OnDelivered; Game.OnDelivered = n => told = n;
   try { g.Tick(.1f); g.Tick(.1f); } finally { Game.OnDelivered = before; }
   Assert.AreEqual(Dear.Name, told); Assert.AreEqual(0, g.S.orders.Count); Assert.AreEqual(1, Furn3D.Owned(g.S).Count(p => p.uid == uid)); g = Reload(g); Assert.IsNotNull(g.StoredByUid(uid));
  }
  [Test] public void Order_ArrivingDuringRoomEdit_IsNotLost() {
   var g = Rich(); var uid = g.Order(Dear, "o3"); var e = new RoomEditSession(g); g.S.orders[0].until = Game.NowMs - 1; g.Tick(.1f); Assert.IsNull(e.Commit()); Assert.IsNotNull(g.StoredByUid(uid));
  }
  [Test] public void Order_ClockSetBack_NeverWaitsLongerThanItsTime() {
   var g = Rich(); g.Order(Dear, "o4"); var o = g.S.orders[0]; o.until += 365.0 * 864e5; Assert.LessOrEqual(o.Left(), o.total); g.Tick(.1f); Assert.LessOrEqual(o.until, Game.NowMs + o.total * 1000.0);
  }
  [Test] public void Order_NotEnoughCash_ChangesNothing() { var g = Rich(); g.S.cash = 0; Assert.IsNull(g.Order(Dear, "o5")); Assert.AreEqual(0, g.S.orders.Count); Assert.AreEqual(0, g.S.cash, .001); }

  // ---- hourly job
  [Test] public void Gig_FinishesWhileClosed_PaysOnce_AtTheLevelItStarted() {
   var g = Fresh(); int pay = g.GigPay; Assert.IsTrue(g.StartGig()); Assert.IsFalse(g.StartGig()); Assert.IsFalse(g.ClaimGig()); g.S.level = 9;
   g.S.gig.until = Game.NowMs - 1; g = Reload(g); double c = g.S.cash; g.Tick(.1f); Assert.AreEqual(c, g.S.cash, .001, "the player collects it");
   Assert.IsTrue(g.ClaimGig()); Assert.IsFalse(g.ClaimGig()); Assert.AreEqual(c + pay, g.S.cash, .001);
  }
  [Test] public void Gig_ClockForwardCollectBack_NoSecondJob() {
   var g = Fresh(); g.StartGig(); g.S.gig.until = Game.NowMs - 1; Assert.IsTrue(g.ClaimGig()); g.S.gig.last = Game.NowMs + 3600e3; // collected with the clock an hour ahead, then set back
   g = Reload(g); Assert.IsFalse(g.StartGig()); for (int i = 0; i < 60; i++) g.Tick(1); Assert.IsFalse(g.StartGig());
   for (int i = 0; i < Game.ClockWait; i++) g.Tick(1); Assert.IsTrue(g.StartGig(), "an hour of play opens it again");
  }
  [Test] public void Gig_ClockSetBack_NeverTakesLongerThanItsTime() { var g = Fresh(); g.StartGig(); g.S.gig.until += 365.0 * 864e5; Assert.LessOrEqual(g.GigLeft, g.S.gig.total); g.Tick(1); Assert.LessOrEqual(g.S.gig.until, Game.NowMs + g.S.gig.total * 1000.0); }
  [Test] public void Closed_SalesStop() {
   var g = Fresh(); g.S.projects.Add(new Project { gameName = "A", isPublished = true, review = 70, popularity = 1 }); g.StartGig(); g.S.gig.until = Game.NowMs - 1; double c = g.S.cash;
   g = Reload(g); g.Tick(0); Assert.AreEqual(c, g.S.cash, .001); Assert.AreEqual(0, g.S.projects[0].totalSales);
  }
  [Test] public void OldV4Save_WithoutTheNewFields_Opens() {
   var j = JsonUtility.ToJson(Fresh().S); foreach (var f in new[] { "orders", "gig", "clockBack" }) { Assert.IsTrue(j.Contains("\"" + f + "\":")); j = j.Replace("\"" + f + "\":", "\"x_" + f + "\":"); }
   var g = new Game(Game.FromJson(j)); Assert.AreEqual(4, g.S.version); Assert.IsNotNull(g.S.orders); Assert.IsNotNull(g.S.gig); g.Tick(1); Assert.IsTrue(g.StartGig());
  }
  [Test] public void FinishedTask_IsPaidAtMidnight_Once() {
   var g = Fresh(); g.EnsureGoals(); var t = g.S.daily.tasks[0]; t.prog = t.target; int pay = g.GoalPay(t); g.S.daily.date = Day(-1); double c = g.S.cash;
   g.EnsureGoals(); Assert.AreEqual(pay, g.S.cash - c, .001); Assert.AreEqual(Game.TodayStr(), g.S.daily.date); c = g.S.cash; g.EnsureGoals(); Assert.AreEqual(0, g.S.cash - c, .001);
  }
 }
}
