// S26: the scene is the boss. Home places of the hand-made room pieces (and of the free starter desk) are measured from the scene when
// Play starts, not read from code. Pure maths: Runtime measures the objects and hands the numbers over, so everything here is tested without Unity.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace IndieFounder {
 /// <summary>One object as it stands in the scene: pivot, visible centre and visible size (world, metres; size 0 = unknown), turn in degrees.</summary>
 public class SceneSpot { public string id = ""; public float pivotX, pivotZ, x, z, yaw, sizeX, sizeZ; }
 /// <summary>The free starter desk marker (OfficeRoot.starterDesk): centre of the desk, turn, size factor.</summary>
 public class StationSpot { public float x, z, yaw, scale = 1; }
 /// <summary>Home of a scene piece: grid cell + what does not fit the grid (pivot − cell centre). <c>mark</c> is the trace kept in the save.</summary>
 public class SceneHome { public int cx, cz, rot; public float dx, dz; public string mark = ""; }

 public static class SceneRules {
  public const float MoveTol = .02f, TurnTol = 1f, SizeTol = .03f; // smaller differences are rounding noise, not an edit
  /// <summary>Turn (degrees) each piece had in the scene when the fallback cells in <see cref="Furn3D.SceneLayout"/> were written.</summary>
  static readonly Dictionary<string, float> BaseYaw = new Dictionary<string, float> { ["sc_couch"] = 270, ["sc_table"] = 0, ["sc_shelf1"] = 90, ["sc_shelf2"] = 0, ["sc_rug"] = 90 };
  static readonly Dictionary<string, (int w, int d)> baseSize = Furn3D.All.Where(f => f.scene != null).ToDictionary(f => f.id, f => (f.w, f.d));
  static readonly Dictionary<string, SceneHome> homes = new Dictionary<string, SceneHome>();
  static readonly Dictionary<string, SceneHome> fallback = Furn3D.SceneLayout.ToDictionary(p => p.id, p => new SceneHome { cx = p.cx, cz = p.cz, rot = p.rot });
  /// <summary>True when the scene was measured; false (tests, no office in the scene) = the cells written in code are used.</summary>
  public static bool Active { get; private set; }
  public static StationSpot Station { get; private set; }
  static Placed3D stationDesk, stationSeat;

  /// <summary>Takes the measured scene. A piece that is not in the list is not in the scene. Null = forget the scene.</summary>
  public static void Set(IEnumerable<SceneSpot> spots, StationSpot station = null) {
   homes.Clear(); Active = spots != null; foreach (var kv in baseSize) { var f = Furn3D.Get(kv.Key); f.w = kv.Value.w; f.d = kv.Value.d; }
   if (spots != null) foreach (var s in spots) if (baseSize.ContainsKey(s.id)) homes[s.id] = Measure(s);
   Station = station; stationDesk = stationSeat = null; if (station == null) return;
   int r = Mod4((int)Math.Round(station.yaw / 90)); var df = Furn3D.Get("desk_wood"); var (cx, cz) = Cell(df, r, station.x, station.z); var (sx, sz) = Furn3D.SeatCell(df, cx, cz, r);
   stationDesk = new Placed3D { id = "desk_wood", cx = cx, cz = cz, rot = r }; stationSeat = new Placed3D { id = "chair_office", cx = sx, cz = sz, rot = (r + 2) % 4 };
  }
  static SceneHome Measure(SceneSpot s) {
   var f = Furn3D.Get(s.id); var c = Furn3D.SceneLayout.First(p => p.id == s.id); int rot = Mod4(c.rot + (int)Math.Round(Turn(s.yaw - BaseYaw[s.id]) / 90)); bool odd = rot % 2 == 1;
   f.w = Cells(f.w, odd ? s.sizeZ : s.sizeX); f.d = Cells(f.d, odd ? s.sizeX : s.sizeZ);
   var (cx, cz) = Cell(f, rot, s.x, s.z); var (mx, mz) = FurnGrid.Center(f, cx, cz, rot);
   return new SceneHome { cx = cx, cz = cz, rot = rot, dx = s.pivotX - mx, dz = s.pivotZ - mz, mark = Mark(s.x, s.z, s.yaw, s.sizeX, s.sizeZ, cx, cz, rot) };
  }
  /// <summary>Footprint side in cells for a measured length. The hand-written size stays unless the object clearly outgrew (or no longer fills) it.</summary>
  public static int Cells(int written, float metres) { if (metres <= 0) return written; float c = metres / FurnGrid.Cell; return Math.Abs(c - written) < .75f ? written : Math.Max(1, (int)Math.Ceiling(c - .25f)); }
  /// <summary>Nearest cell; a piece leaning against (or slightly into) a wall of the 6 × 6 m room keeps its footprint inside.</summary>
  static (int, int) Cell(FurnDef f, int rot, float x, float z) {
   var (cx, cz) = FurnGrid.CellFor(f, rot, x, z); var (w, d) = FurnGrid.Size(f, rot); return (Nudge(cx, w), Nudge(cz, d));
  }
  static int Nudge(int c, int len) => c == -1 ? 0 : c + len == FurnGrid.N + 1 && c > 0 ? c - 1 : c;
  static int Mod4(int r) => ((r % 4) + 4) % 4;
  static float Turn(float a) { a %= 360; return a > 180 ? a - 360 : a < -180 ? a + 360 : a; }

  // ---- the trace in the save
  static string Mark(params float[] v) => string.Join(";", v.Select(x => x.ToString("0.###", CultureInfo.InvariantCulture)));
  static string StationMark => Mark(Station.x, Station.z, Station.yaw, Station.scale, 0, stationDesk.cx, stationDesk.cz, stationDesk.rot);
  /// <summary>Still in the home cell its trace was written for? A nudge too small to count as an edit can still tip the home into the next cell; such a piece goes along.</summary>
  static bool AtOldHome(Placed3D p) { var v = (p.mark ?? "").Split(';'); return v.Length == 8 && int.TryParse(v[5], out int cx) && int.TryParse(v[6], out int cz) && int.TryParse(v[7], out int r) && At(p, cx, cz, r); }
  /// <summary>Same place, turn and size? (x; z; turn; size; size; then the home cell, which is not compared)</summary>
  public static bool SameMark(string a, string b) {
   var p = (a ?? "").Split(';'); var q = (b ?? "").Split(';'); if (p.Length < 5 || q.Length < 5) return a == b;
   for (int i = 0; i < 5; i++) {
    if (!float.TryParse(p[i], NumberStyles.Float, CultureInfo.InvariantCulture, out float x) || !float.TryParse(q[i], NumberStyles.Float, CultureInfo.InvariantCulture, out float y)) return false;
    if (i == 2 ? Math.Abs(Turn(x - y)) > TurnTol : Math.Abs(x - y) > (i < 2 ? MoveTol : SizeTol)) return false;
   }
   return true;
  }

  // ---- homes
  /// <summary>Home of a scene piece, or null when the object is not in the scene.</summary>
  public static SceneHome Home(string id) => (Active ? homes : fallback).TryGetValue(id ?? "", out var h) ? h : null;
  static bool At(Placed3D p, int cx, int cz, int rot) => p.cx == cx && p.cz == cz && p.rot == rot;
  static Placed3D StationPart(Placed3D p) => Station == null || !p.gift ? null : p.id == "desk_wood" ? stationDesk : p.id == "chair_office" ? stationSeat : null;
  static bool AtStation(Placed3D p) { var s = StationPart(p); return s != null && At(p, s.cx, s.cz, s.rot); }
  /// <summary>Stands exactly where the scene has it. Such a piece is never judged by the grid rules and never sent to the inventory.</summary>
  public static bool AtHome(Placed3D p) {
   var f = Furn3D.Get(p.id); if (f == null) return false; if (f.scene == null) return AtStation(p);
   var h = Home(p.id); return h != null && At(p, h.cx, h.cz, h.rot);
  }
  static void GoHome(SaveData s, Placed3D p, int cx, int cz, int rot) { s.stored3d.Remove(p); if (!s.placed3d.Contains(p)) s.placed3d.Add(p); p.cx = cx; p.cz = cz; p.rot = rot; p.parent = ""; }
  public static void GoHome(SaveData s, Placed3D p) { var h = Home(p.id); if (h != null) GoHome(s, p, h.cx, h.cz, h.rot); }

  /// <summary>Brings the save in line with the scene: new or edited scene pieces go to their scene place; pieces the player moved stay when the scene is unchanged.</summary>
  public static void Sync(SaveData s) {
   foreach (var c in Furn3D.SceneLayout) {
    var h = Home(c.id); if (h == null) { s.placed3d.RemoveAll(o => o.id == c.id); s.stored3d.RemoveAll(o => o.id == c.id); continue; } // deleted in the scene: no invisible footprint is left behind
    var p = Furn3D.Owned(s).FirstOrDefault(o => o.id == c.id); bool wins = p == null; if (wins) p = c.Copy();
    else if (Active) wins = !string.IsNullOrEmpty(p.mark) ? !SameMark(p.mark, h.mark) || s.placed3d.Contains(p) && AtOldHome(p) : Edited(c, h) || s.placed3d.Contains(p) && At(p, c.cx, c.cz, c.rot); // no trace yet (older save): compare with the cells written in code
    if (wins) GoHome(s, p); if (Active) p.mark = h.mark;
   }
  }
  static bool Edited(Placed3D c, SceneHome h) {
   var v = h.mark.Split(';').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray(); var (w, d) = baseSize[c.id]; if (c.rot % 2 == 1) (w, d) = (d, w);
   float x0 = FurnGrid.Origin + (c.cx + w * .5f) * FurnGrid.Cell, z0 = FurnGrid.Origin + (c.cz + d * .5f) * FurnGrid.Cell;
   return Math.Abs(v[0] - x0) > .35f || Math.Abs(v[1] - z0) > .35f || Math.Abs(Turn(v[2] - BaseYaw[c.id])) > 20;
  }
  /// <summary>The free starter desk follows its marker by the same rule. A default marker changes nothing in an older save.</summary>
  public static void SyncStation(SaveData s, bool first) {
   if (Station == null) return; var desks = Furn3D.Owned(s).Where(p => p.gift && p.id == "desk_wood").ToList(); var desk = desks.FirstOrDefault(p => !string.IsNullOrEmpty(p.mark)) ?? desks.FirstOrDefault(); if (desk == null) return;
   bool placed = s.placed3d.Contains(desk), isDefault = Math.Abs(Station.x + 2.5f) < MoveTol && Math.Abs(Station.z + 2.25f) < MoveTol && Math.Abs(Turn(Station.yaw - 270)) < TurnTol;
   bool wins = first || (!string.IsNullOrEmpty(desk.mark) ? !SameMark(desk.mark, StationMark) || placed && AtOldHome(desk) : !isDefault); desk.mark = StationMark; if (!wins) return;
   var seat = Stations.Find(s.placed3d).FirstOrDefault(x => x.desk == desk && x.seat != null && x.seat.gift)?.seat ?? s.stored3d.FirstOrDefault(p => p.gift && p.id == "chair_office") ?? s.placed3d.FirstOrDefault(p => p.gift && p.id == "chair_office");
   var pc = placed ? null : s.stored3d.FirstOrDefault(p => p.gift && p.id == "pc_starter");
   GoHome(s, desk, stationDesk.cx, stationDesk.cz, stationDesk.rot); if (seat != null) GoHome(s, seat, stationSeat.cx, stationSeat.cz, stationSeat.rot);
   if (pc != null) { s.stored3d.Remove(pc); pc.parent = desk.uid; pc.slot = 0; s.placed3d.Add(pc); }
  }

  // ---- poses
  /// <summary>Where the pivot of a scene piece goes for a saved cell, and how far it turns from its scene pose. Off-grid differences are kept.</summary>
  public static (float x, float z, float turn) PivotPose(string id, Placed3D p) {
   var h = Home(id); var (x, z) = FurnGrid.Center(Furn3D.Get(id), p.cx, p.cz, p.rot); if (h == null) return (x, z, p.rot * 90); int q = Mod4(p.rot - h.rot);
   var (ox, oz) = q == 0 ? (h.dx, h.dz) : q == 1 ? (h.dz, -h.dx) : q == 2 ? (-h.dx, -h.dz) : (-h.dz, h.dx); return (x + ox, z + oz, q * 90);
  }
  /// <summary>Centre, turn and size of a piece made by code. The free starter desk and chair take the marker's exact pose; elsewhere they sit on the grid and keep its size.</summary>
  public static (float x, float z, float yaw, float scale) Pose(FurnDef f, Placed3D p) {
   var (x, z) = FurnGrid.Center(f, p.cx, p.cz, p.rot); float yaw = p.rot * 90; if (StationPart(p) == null) return (x, z, yaw, 1); if (!AtStation(p)) return (x, z, yaw, Station.scale);
   if (p.id == "desk_wood") return (Station.x, Station.z, Station.yaw, Station.scale);
   double a = Station.yaw * Math.PI / 180, r = .75 * Station.scale; return ((float)(Station.x - Math.Sin(a) * r), (float)(Station.z - Math.Cos(a) * r), Station.yaw + 180, Station.scale);
  }
 }
}
