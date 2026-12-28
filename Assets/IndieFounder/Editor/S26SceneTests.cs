using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTests {
 /// <summary>S26 · The scene is the boss: places, turns and sizes edited in S05 survive Play. Numbers are the real ones of S05.unity.</summary>
 public class S26SceneTests {
  bool dry;
  [SetUp] public void Up() { dry = Game.DryRun; Game.DryRun = true; SceneRules.Set(null); }
  [TearDown] public void Down() { Game.DryRun = dry; SceneRules.Set(null); FurnGrid.SetRoom(D.RoomMin, D.RoomMin); }
  static SceneSpot Spot(string id, float px, float pz, float x, float z, float yaw, float sx, float sz) => new SceneSpot { id = id, pivotX = px, pivotZ = pz, x = x, z = z, yaw = yaw, sizeX = sx, sizeZ = sz };
  static List<SceneSpot> Room() => new List<SceneSpot> {
   Spot("sc_couch", 2.307f, -1.269f, 2.4f, -1.269f, 270.316f, 1f, 2.4f), Spot("sc_table", 1.291f, -1.279f, 1.291f, -1.279f, 0, 1f, 1.4f),
   Spot("sc_shelf1", 2.081f, 2.68f, 2.2f, 2.75f, 90, 1.5f, .4f), Spot("sc_shelf2", 2.57f, .754f, 2.75f, .5f, 0, .4f, 1f), Spot("sc_rug", .95f, -1.301f, .95f, -1.301f, 90, 2f, 2.35f) };
  static void Shift(SceneSpot s, float dx, float dz) { s.pivotX += dx; s.x += dx; s.pivotZ += dz; s.z += dz; }
  static Game Fresh() { var s = Game.NewRun(new Look { name = "Tester" }, 1, "Test Co"); s.cash = 50000; s.level = 9; s.tut3d = 999; s.placed3d.RemoveAll(p => p.id.StartsWith("st_")); return new Game(s); }
  static Game Reload(Game g) => new Game(Game.FromJson(JsonUtility.ToJson(g.S)));
  static Game Play(List<SceneSpot> scene, Game g = null, StationSpot station = null) { SceneRules.Set(scene, station); g = g == null ? Fresh() : Reload(g); Furn3D.AdoptScene(g.S); Furn3D.Revalidate(g.S); return g; }
  static Placed3D P(Game g, string id) => g.S.placed3d.FirstOrDefault(p => p.id == id);
  static SceneSpot S(List<SceneSpot> l, string id) => l.First(s => s.id == id);
  /// <summary>The piece is in the room, drawn exactly where the scene has it, and its footprint is under it.</summary>
  static void InPlace(Game g, List<SceneSpot> l, string id) {
   var p = P(g, id); Assert.IsNotNull(p, id + " vanished from the room"); var s = S(l, id); var (x, z, turn) = SceneRules.PivotPose(id, p);
   Assert.AreEqual(s.pivotX, x, .002, id + " x"); Assert.AreEqual(s.pivotZ, z, .002, id + " z"); Assert.AreEqual(0, turn, .01, id + " turn");
   var (cx, cz) = FurnGrid.Center(Furn3D.Get(id), p.cx, p.cz, p.rot); Assert.LessOrEqual(Math.Abs(cx - s.x), .5, id + " footprint x"); Assert.LessOrEqual(Math.Abs(cz - s.z), .5, id + " footprint z");
  }
  static void PlayerMoves(Game g, string id, int cx, int cz) { var e = new RoomEditSession(g); var p = P(g, id); Assert.IsTrue(e.Move(p.uid, cx, cz, p.rot), e.LastError); Assert.IsNull(e.Commit()); }

  [Test] public void UntouchedScene_KeepsTheOldCells() {
   var l = Room(); var g = Play(l); foreach (var c in Furn3D.SceneLayout) { var p = P(g, c.id); Assert.IsNotNull(p, c.id); Assert.AreEqual(c.cx, p.cx, c.id); Assert.AreEqual(c.cz, p.cz, c.id); Assert.AreEqual(c.rot, p.rot, c.id); InPlace(g, l, c.id); }
   Assert.AreEqual(3, g.S.placed3d.Count(p => p.gift)); Assert.IsNull(RoomRules.CheckRoom(g.S.placed3d));
  }
  // (a)
  [Test] public void MovedInTheScene_Wins() { var g = Play(Room()); var l = Room(); Shift(S(l, "sc_couch"), -.63f, 1.1f); g = Play(l, g); InPlace(g, l, "sc_couch"); }
  [Test] public void MovedInTheScene_WinsOverThePlayersPlace() { var g = Play(Room()); PlayerMoves(g, "sc_table", 6, 1); var l = Room(); Shift(S(l, "sc_table"), -.5f, -1f); g = Play(l, g); InPlace(g, l, "sc_table"); }
  [Test] public void StoredPiece_ComesBackOnlyWhenTheSceneChanged() {
   var g = Play(Room()); Assert.IsTrue(g.Store3D(P(g, "sc_couch").uid)); g = Play(Room(), g); Assert.IsNull(P(g, "sc_couch"), "the player's choice stays");
   var l = Room(); Shift(S(l, "sc_couch"), 0, .8f); g = Play(l, g); InPlace(g, l, "sc_couch"); Assert.AreEqual(1, Furn3D.CountOwned(g.S, "sc_couch"));
  }
  // (b)
  [Test] public void TurnedInTheScene_TurnsTheFootprint() {
   var g = Play(Room()); var l = Room(); var s = S(l, "sc_couch"); s.yaw = 0; s.pivotX = s.x = 1f; s.pivotZ = s.z = -2.4f; s.sizeX = 2.4f; s.sizeZ = 1f; g = Play(l, g); InPlace(g, l, "sc_couch");
   Assert.AreEqual((5, 2), FurnGrid.Size(Furn3D.Get("sc_couch"), P(g, "sc_couch").rot));
  }
  [Test] public void SmallTurn_IsNotLost() { var g = Play(Room()); PlayerMoves(g, "sc_table", 6, 1); var l = Room(); S(l, "sc_table").yaw = 25; g = Play(l, g); InPlace(g, l, "sc_table"); }
  // (c)
  [Test] public void GrownInTheScene_GrowsTheFootprint() {
   var g = Play(Room()); PlayerMoves(g, "sc_table", 6, 1); var l = Room(); var s = S(l, "sc_table"); s.sizeX *= 2; s.sizeZ *= 2; g = Play(l, g); InPlace(g, l, "sc_table");
   Assert.AreEqual((4, 6), FurnGrid.Size(Furn3D.Get("sc_table"), P(g, "sc_table").rot)); Play(Room()); Assert.AreEqual(3, Furn3D.Get("sc_table").w, "back to the written size");
  }
  // (d)
  [Test] public void PlayersPlace_StaysWhenTheSceneIsUntouched() {
   var g = Play(Room()); PlayerMoves(g, "sc_table", 6, 1);
   for (int i = 0; i < 3; i++) { g = Play(Room(), g); var p = P(g, "sc_table"); Assert.AreEqual((6, 1), (p.cx, p.cz)); }
   var (x, _, _) = SceneRules.PivotPose("sc_table", P(g, "sc_table")); Assert.AreEqual(1.291 - 1, x, .002, "two cells to the west, off-grid rest kept");
  }
  [Test] public void PlayersTurn_CarriesTheOffGridRest() { SceneRules.Set(Room()); var h = SceneRules.Home("sc_shelf2"); var (x, z, turn) = SceneRules.PivotPose("sc_shelf2", new Placed3D { id = "sc_shelf2", cx = 4, cz = 1, rot = 2 }); var (cx, cz) = FurnGrid.Center(Furn3D.Get("sc_shelf2"), 4, 1, 2); Assert.AreEqual(90, turn, .01); Assert.AreEqual(cx + h.dz, x, .001); Assert.AreEqual(cz - h.dx, z, .001); }
  // (e)
  [Test] public void PiecesOnTopOfEachOther_StayInTheRoom() {
   var g = Play(Room()); var l = Room(); Shift(S(l, "sc_couch"), -1f, 0); g = Play(l, g); foreach (var c in Furn3D.SceneLayout) InPlace(g, l, c.id);
   g = Play(l, g); foreach (var c in Furn3D.SceneLayout) InPlace(g, l, c.id); Assert.AreEqual(3, g.S.placed3d.Count(p => p.gift));
   var e = new RoomEditSession(g); Assert.IsNull(e.Commit(), "the editor can still be closed");
  }
  [Test] public void BoughtPieceInTheWay_GoesToTheInventory() {
   var g = Play(Room()); var f = Furn3D.Get("fridge"); var why = g.CannotBuy3D(f); Assert.IsNull(why, why); var uid = g.Buy(f, null); Assert.IsTrue(g.PlaceStored(uid, 7, 6, 0), g.S.lastMessage); int owned = Furn3D.Owned(g.S).Count();
   var l = Room(); Shift(S(l, "sc_table"), -.5f, 1.75f); g = Play(l, g); InPlace(g, l, "sc_table"); Assert.IsNotNull(g.StoredByUid(uid)); Assert.AreEqual(owned, Furn3D.Owned(g.S).Count());
  }
  [Test] public void DeskInTheWay_FindsANewSpot() { var g = Play(Room()); var l = Room(); Shift(S(l, "sc_couch"), -4.6f, -.4f); g = Play(l, g); InPlace(g, l, "sc_couch"); Assert.AreEqual(1, Stations.Find(g.S.placed3d).Count(x => x.Ok)); Assert.AreEqual(0, g.S.stored3d.Count(p => p.gift)); }
  [Test] public void SceneBlocksTheWay_ShopPiecesStillFit() { var g = Play(Room()); var l = Room(); var s = S(l, "sc_couch"); s.pivotX = s.x = 0; s.pivotZ = s.z = -1.3f; s.sizeX = 6; s.sizeZ = .5f; s.yaw = 0; g = Play(l, g); InPlace(g, l, "sc_couch"); Assert.IsTrue(FurnGrid.FirstFree(Furn3D.Get("fridge"), g.S.placed3d, null, out _, out _, out _)); }
  [Test] public void DeletedInTheScene_LeavesNoInvisibleFootprint() { var g = Play(Room()); var l = Room(); l.RemoveAll(s => s.id == "sc_couch"); g = Play(l, g); Assert.AreEqual(0, Furn3D.CountOwned(g.S, "sc_couch")); g = Play(Room(), g); InPlace(g, Room(), "sc_couch"); }
  // (f)
  [Test] public void AfterTheRoomGrew_TheSceneStillWins() {
   var g = Play(Room()); g.S.room.nx += 2; g.S.room.ny += 1; g = Play(Room(), g); foreach (var c in Furn3D.SceneLayout) InPlace(g, Room(), c.id);
   PlayerMoves(g, "sc_couch", 13, 3); g = Play(Room(), g); Assert.AreEqual(13, P(g, "sc_couch").cx, "the player's place in the new part");
   var l = Room(); Shift(S(l, "sc_couch"), -.4f, 0); g = Play(l, g); InPlace(g, l, "sc_couch");
  }
  // (g)
  /// <summary>A v4 save written before S26: no marks, cells from code.</summary>
  static Game OldSave() { SceneRules.Set(null); var g = Fresh(); Furn3D.AdoptScene(g.S); g.S.sceneAdopted = false; foreach (var p in Furn3D.Owned(g.S)) p.mark = null; Assert.AreEqual(4, g.S.version); return g; }
  [Test] public void OldSave_Untouched_StaysAsItWas() { var g = Play(Room(), OldSave()); UntouchedCells(g); Assert.AreEqual(4, g.S.version); Assert.IsFalse(string.IsNullOrEmpty(P(g, "sc_couch").mark)); }
  static void UntouchedCells(Game g) { foreach (var c in Furn3D.SceneLayout) Assert.AreEqual((c.cx, c.cz, c.rot), (P(g, c.id).cx, P(g, c.id).cz, P(g, c.id).rot), c.id); }
  [Test] public void OldSave_PlayersPlaceStays() { var g = OldSave(); PlayerMoves(g, "sc_table", 6, 1); g = Play(Room(), g); Assert.AreEqual((6, 1), (P(g, "sc_table").cx, P(g, "sc_table").cz)); }
  [Test] public void OldSave_EditedScene_Wins() { var g = OldSave(); PlayerMoves(g, "sc_table", 6, 1); var l = Room(); Shift(S(l, "sc_table"), 0, -1f); Shift(S(l, "sc_couch"), -.3f, 0); g = Play(l, g); InPlace(g, l, "sc_table"); InPlace(g, l, "sc_couch"); }
  // starter desk marker
  static Placed3D Gift(Game g, string id) => g.S.placed3d.FirstOrDefault(p => p.gift && p.id == id);
  [Test] public void StarterDesk_FollowsItsMarker() {
   var at = new StationSpot { x = -1.9f, z = -2.3f, yaw = 200, scale = 1.2f }; var g = Play(Room(), null, at); var d = Gift(g, "desk_wood"); var c = Gift(g, "chair_office");
   Assert.IsNotNull(d); Assert.IsNotNull(c); var (x, z, yaw, k) = SceneRules.Pose(Furn3D.Get("desk_wood"), d); Assert.AreEqual(-1.9, x, .001); Assert.AreEqual(-2.3, z, .001); Assert.AreEqual(200, yaw, .01); Assert.AreEqual(1.2, k, .001);
   var (sx, sz, _, _) = SceneRules.Pose(Furn3D.Get("chair_office"), c); Assert.AreEqual(.9, Math.Sqrt((sx - x) * (sx - x) + (sz - z) * (sz - z)), .002); Assert.AreEqual(1, Stations.Find(g.S.placed3d).Count(s => s.Ok));
   at = new StationSpot { x = -.4f, z = -2.4f, yaw = 180, scale = 1 }; g = Play(Room(), g, at); (x, z, _, _) = SceneRules.Pose(Furn3D.Get("desk_wood"), Gift(g, "desk_wood")); Assert.AreEqual(-.4, x, .001); Assert.AreEqual(1, Stations.Find(g.S.placed3d).Count(s => s.Ok));
  }
  [Test] public void DefaultMarker_ChangesNothing() {
   var at = new StationSpot { x = -2.5f, z = -2.25f, yaw = 270 }; var g = Play(Room()); var a = Gift(g, "desk_wood"); g = Play(Room(), g, at); var b = Gift(g, "desk_wood"); Assert.AreEqual((a.cx, a.cz, a.rot), (b.cx, b.cz, b.rot));
   var (x, z, yaw, k) = SceneRules.Pose(Furn3D.Get("desk_wood"), b); Assert.AreEqual(-2.5, x, .001); Assert.AreEqual(-2.25, z, .001); Assert.AreEqual(270, yaw, .01); Assert.AreEqual(1, k, .001);
   var (sx, sz, syaw, _) = SceneRules.Pose(Furn3D.Get("chair_office"), Gift(g, "chair_office")); Assert.AreEqual(-1.75, sx, .001); Assert.AreEqual(-2.25, sz, .001); Assert.AreEqual(90, syaw % 360, .01);
  }
  [Test] public void PlayersDeskPlace_StaysWhenTheMarkerIsUntouched() {
   var at = new StationSpot { x = -2.5f, z = -2.25f, yaw = 270 }; var g = Play(Room(), null, at); Assert.IsTrue(g.Store3D(Gift(g, "desk_wood").uid)); g = Play(Room(), g, at); Assert.IsNull(Gift(g, "desk_wood")); Assert.AreEqual(1, g.S.stored3d.Count(p => p.gift && p.id == "desk_wood"));
  }
  // a nudge below the tolerance that crosses a cell border (found by the tester)
  [Test] public void TinyNudge_NeverJumpsACell() {
   var l = Room(); S(l, "sc_table").pivotX = S(l, "sc_table").x = 1.26f; var g = Play(l); l = Room(); S(l, "sc_table").pivotX = S(l, "sc_table").x = 1.245f; g = Play(l, g); InPlace(g, l, "sc_table"); g = Play(l, g); InPlace(g, l, "sc_table");
   l = Room(); S(l, "sc_table").yaw = 44.6f; g = Play(l); l = Room(); S(l, "sc_table").yaw = 45.4f; g = Play(l, g); InPlace(g, l, "sc_table");
  }
  [Test] public void TinyNudge_LeavesThePlayersPlaceAndInventory() {
   var l = Room(); S(l, "sc_table").pivotX = S(l, "sc_table").x = 1.26f; var g = Play(l); PlayerMoves(g, "sc_table", 6, 1); Assert.IsTrue(g.Store3D(P(g, "sc_couch").uid));
   l = Room(); S(l, "sc_table").pivotX = S(l, "sc_table").x = 1.245f; g = Play(l, g); Assert.AreEqual((6, 1), (P(g, "sc_table").cx, P(g, "sc_table").cz)); Assert.IsNull(P(g, "sc_couch"));
  }
 }
}
