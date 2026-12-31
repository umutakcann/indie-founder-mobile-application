using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;
namespace IndieFounder.ThreeD.EditorTests {
 /// <summary>S28 · The tutorial in Turkish and English: every text has both, buttons are quoted by the name on the screen, places are where the text says.
 /// Screen facts are read from the UI source files, because the UI itself does not run outside Unity.</summary>
 public class S28TutorialTests {
  bool dry;
  [SetUp] public void Up() { dry = Game.DryRun; Game.DryRun = true; }
  [TearDown] public void Down() { Game.DryRun = dry; }
  static T In<T>(bool tr, System.Func<T> f) { bool was = Loc.TR; try { Loc.TR = tr; return f(); } finally { Loc.TR = was; } }
  static readonly Regex Slot = new Regex(@"\{(\w*)\}");
  static readonly string[] Known = { "company", "founder", "projects", "team", "store", "research", "more", "start", "publish", "call" };
  static List<(string id, System.Func<string> get)> Texts() {
   var l = new List<(string, System.Func<string>)>(); foreach (var e in TutorialText.All) { var x = e; l.Add((x.key + ".say", () => x.Say)); l.Add((x.key + ".hint", () => x.Hint)); }
   l.Add(("next", () => TutorialText.Next)); l.Add(("letsgo", () => TutorialText.LetsGo)); l.Add(("skip", () => TutorialText.Skip)); l.Add(("complete", () => TutorialText.Complete));
   l.Add(("no company", () => TutorialText.NoCompany)); l.Add(("no founder", () => TutorialText.NoFounder)); l.Add(("pill", () => TutorialText.Pill(null)));
   l.Add(("start", () => Loc.StartDev)); l.Add(("publish", () => Loc.PublishGame)); l.Add(("more", () => Loc.More)); l.Add(("call", () => Loc.YourCall)); return l;
  }
  static string Src(string file, [CallerFilePath] string me = "") => File.ReadAllText(Path.Combine(Path.GetDirectoryName(me), "..", file.Replace('/', Path.DirectorySeparatorChar)));
  /// <summary>Title of an app as Apps.cs writes it: a plain string, or Loc.T(en, tr).</summary>
  static string Title(string id) {
   var m = Regex.Match(Src("Runtime/OS/Apps.cs"), "string Id => \"" + id + "\"; public override string Title => (?:\"([^\"]+)\"|Loc\\.T\\(\"([^\"]+)\", \"([^\"]+)\"\\));");
   Assert.IsTrue(m.Success, "no title found for app " + id); return m.Groups[1].Success ? m.Groups[1].Value : Loc.T(m.Groups[2].Value, m.Groups[3].Value);
  }
  static string Fill(string s, string company = "Mavi", string founder = "Ada") => TutorialText.Fill(s, company, founder, Title);
  static string Slots(string s) => string.Join(",", Slot.Matches(s).Cast<Match>().Select(m => m.Groups[1].Value).OrderBy(x => x, System.StringComparer.Ordinal));
  static int Words(string s) => s.Split(' ').Count(w => w.Any(char.IsLetterOrDigit));

  // ---- both languages
  [Test] public void EveryText_HasTurkish() {
   var bad = Texts().Where(t => { var en = In(false, t.get); var tr = In(true, t.get); return string.IsNullOrWhiteSpace(en) || string.IsNullOrWhiteSpace(tr) || en == tr; }).Select(t => t.id).ToList();
   Assert.IsTrue(bad.Count == 0, "no Turkish: " + string.Join(", ", bad));
  }
  [Test] public void Turkish_HasNoEnglishLeftovers() {
   var word = new Regex(@"\b(the|you|your|and|game|games|press|tap|open|studio|founder|tutorial|next|skip|cash|fans|publish|goals)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
   foreach (var t in Texts()) { var tr = Slot.Replace(In(true, t.get), ""); Assert.IsFalse(word.IsMatch(tr), t.id + ": " + tr); Assert.IsFalse(Regex.IsMatch(tr, "[\u00C3\u00C4\u00C5\uFFFD]"), "broken letters: " + tr); }
  }
  [Test] public void Lines_AreAtMost12Words() {
   foreach (bool tr in new[] { false, true }) foreach (var e in TutorialText.All) { var s = In(tr, () => Fill(e.Say)); Assert.LessOrEqual(Words(s), 12, s); var h = In(tr, () => Fill(e.Hint)); Assert.LessOrEqual(h.Length, 95, "long hint: " + h); }
  }

  // ---- placeholders
  [Test] public void Placeholders_AreKnown_AndTheSameInBothLanguages() {
   foreach (var t in Texts()) { var en = In(false, t.get); var tr = In(true, t.get); Assert.AreEqual(Slots(en), Slots(tr), t.id); foreach (Match m in Slot.Matches(en + tr)) Assert.IsTrue(Known.Contains(m.Groups[1].Value), t.id + ": " + m.Value); }
  }
  [Test] public void Filled_LeavesNoBraces() { foreach (bool tr in new[] { false, true }) foreach (var t in Texts()) { var s = In(tr, () => Fill(t.get())); Assert.IsFalse(s.Contains("{") || s.Contains("}"), t.id + ": " + s); } }
  [Test] public void Turkish_PutsNoSuffixOnAPlaceholder() { foreach (var t in Texts()) { var tr = In(true, t.get); Assert.IsFalse(Regex.IsMatch(tr, @"\}['’\w]"), t.id + ": " + tr); } }
  [Test] public void UnknownPlaceholder_StaysVisible() { Assert.AreEqual("{nope} Mavi", Fill("{nope} {company}")); }
  [Test] public void NamesWithBraces_AreNotFilledAgain() {
   foreach (bool tr in new[] { false, true }) { Assert.AreEqual("{projects}|{company}", In(tr, () => Fill("{company}|{founder}", "{projects}", "{company}"))); Assert.AreEqual("$1 {0}|{", In(tr, () => Fill("{company}|{founder}", "$1 {0}", "{"))); }
  }
  [Test] public void EmptyNames_GetAFallback() {
   foreach (var no in new[] { null, "", "  " }) {
    Assert.AreEqual("your studio|your founder", In(false, () => Fill("{company}|{founder}", no, no))); Assert.AreEqual("senin stüdyon|kurucun", In(true, () => Fill("{company}|{founder}", no, no)));
    Assert.AreEqual("Founder", In(false, () => TutorialText.Pill(no))); Assert.AreEqual("Kurucu", In(true, () => TutorialText.Pill(no)));
   }
   Assert.AreEqual("Ada", In(true, () => TutorialText.Pill("Ada")));
  }

  // ---- buttons are quoted by the name on the screen
  [TestCase("code.say", "projects")] [TestCase("combo.hint", "start")] [TestCase("work.hint", "call")] [TestCase("work.hint", "projects")] [TestCase("ship.hint", "publish")] [TestCase("ship.hint", "projects")]
  [TestCase("dock.hint", "team")] [TestCase("dock.hint", "store")] [TestCase("dock.hint", "research")] [TestCase("dock.hint", "more")]
  public void Text_QuotesTheButton(string id, string slot) { var t = Texts().First(x => x.id == id); foreach (bool tr in new[] { false, true }) Assert.IsTrue(In(tr, t.get).Contains("{" + slot + "}"), id + " does not use {" + slot + "}: " + In(tr, t.get)); }
  [Test] public void ButtonNames_AreNeverTypedByHand() {
   var names = new HashSet<string> { "IDE", "Talent", "Shop", "Publish Game", "Start Development" };
   foreach (bool tr in new[] { false, true }) { foreach (var id in TutorialText.AppOf.Values) names.Add(In(tr, () => Title(id))); foreach (var n in new[] { "start", "publish", "call", "more" }) names.Add(In(tr, () => Fill("{" + n + "}"))); }
   foreach (bool tr in new[] { false, true }) foreach (var e in TutorialText.All) foreach (var s in new[] { In(tr, () => e.Say), In(tr, () => e.Hint) }) foreach (var n in names) Assert.IsFalse(Regex.IsMatch(s, @"\b" + Regex.Escape(n) + @"(?!\w)"), "typed '" + n + "' in: " + s);
  }
  [Test] public void FilledNames_AreTheOnesOnTheScreen() {
   foreach (bool tr in new[] { false, true }) foreach (var kv in TutorialText.AppOf) Assert.AreEqual(In(tr, () => Title(kv.Value)), In(tr, () => Fill("{" + kv.Key + "}")));
   string apps = Src("Runtime/OS/Apps.cs"), os = Src("Runtime/OS/FounderOS.cs"), over = Src("Runtime/OS/Overlays.cs");
   StringAssert.Contains("StartBtn = Cta(right, \"ic_play\", Loc.StartDev,", apps); StringAssert.Contains("PublishBtn = Cta(main, \"ic_play\", Loc.PublishGame,", apps);
   StringAssert.Contains("UI.L(mb, Loc.More,", os); StringAssert.Contains("pending >= 0 ? Loc.YourCall :", over); StringAssert.Contains("os.App(id).Title", over);
  }

  [Test] public void AppPlaceholders_PointToTheRightApp() { Assert.AreEqual("projects=ide,research=research,store=shop,team=talent", string.Join(",", TutorialText.AppOf.OrderBy(x => x.Key, System.StringComparer.Ordinal).Select(x => x.Key + "=" + x.Value))); }
  [Test] public void Bubble_IsAllInOneLanguage() { StringAssert.Contains("workText.text = ready ? Loc.T(\"Ready!\", \"Hazır!\") : pending >= 0 ? Loc.YourCall : Loc.Name(Calc.Phase(a)) + \"...\";", Src("Runtime/OS/Overlays.cs")); }
  [Test] public void LanguageChange_RewritesTheCard_WithoutRestartingTheStep() {
   var over = Src("Runtime/OS/Overlays.cs"); StringAssert.Contains("if (isNew || lang != Loc.TR) Write(g, i);", over); StringAssert.Contains("lang = Loc.TR; var t = TutorialText.Of(Steps[i].key);", over);
   StringAssert.Contains("skipBtn.text = TutorialText.Skip; nextBtn.text = i == Steps.Length - 1 ? TutorialText.LetsGo : TutorialText.Next;", over); StringAssert.Contains("os.Toast(TutorialText.Complete)", over);
   int write = over.IndexOf("void Write(Game g, int i)"), end = over.IndexOf("string Fill(string s, Game g)", write); Assert.IsTrue(write > 0 && end > write); var body = over.Substring(write, end - write);
   Assert.IsFalse(body.Contains("enter") || body.Contains("Voice") || body.Contains("EventLog"), "the step would start again"); StringAssert.Contains("text.text = Fill(t.Say, g); hint.text = Fill(t.Hint, g);", body);
  }

  // ---- what the text promises is what the rules do
  [Test] public void Fans_UnlockGear_AndDoNotChangeSales() {
   var d = D.Decor.First(x => Balance.FansFor(x.lvl) > 0 && D.DecorPackStage[x.pack] == 0); var g = new Game(Game.NewRun(new Look { name = "T" }, 1, "T Co")); g.S.level = 99;
   g.S.fans = 0; Assert.IsFalse(ShopCat.Unlocked(g, d)); g.S.fans = 1e6; Assert.IsTrue(ShopCat.Unlocked(g, d));
   StringAssert.Contains("unlock", In(false, () => TutorialText.Of("stats").Hint)); StringAssert.Contains("kilidini", In(true, () => TutorialText.Of("stats").Hint));
  }
  [Test] public void FirstGame_FounderPicksTheFocus_AsTheTextSays() {
   var g = new Game(Game.NewRun(new Look { name = "T" }, 1, "T Co")); g.S.tut3d = 4; Assert.IsTrue(g.StartProject(g.NewDraft()));
   for (int i = 0; i < 4000 && g.CannotPublish() != null; i++) g.Tick(.1f); Assert.IsNull(g.CannotPublish()); Assert.AreEqual(3, g.Active.focus.Count);
   StringAssert.Contains("I pick", In(false, () => TutorialText.Of("work").Hint)); StringAssert.Contains("ben seçiyorum", In(true, () => TutorialText.Of("work").Hint));
  }

  // ---- places and steps
  [Test] public void Projects_IsTheSecondDockButton_AndResearchIsUnderMore() {
   string apps = Src("Runtime/OS/Apps.cs"), os = Src("Runtime/OS/FounderOS.cs"); var dock = new List<string>();
   foreach (Match m in Regex.Matches(os, @"apps\.Add\(new (\w+)\(\)\)")) {
    int at = apps.IndexOf("class " + m.Groups[1].Value + " : OSApp"); Assert.IsTrue(at >= 0, m.Groups[1].Value); int end = apps.IndexOf("\n public class ", at); var body = end < 0 ? apps.Substring(at) : apps.Substring(at, end - at);
    if (!body.Contains("bool InDock => false")) dock.Add(Regex.Match(body, "string Id => \"(\\w+)\"").Groups[1].Value);
   }
   Assert.AreEqual("ide", dock[1]); Assert.IsTrue(dock.Contains("talent") && dock.Contains("shop")); Assert.IsFalse(dock.Contains("research"));
   StringAssert.Contains("\"research\"", Regex.Match(os, @"MoreIds = \{[^}]*\}").Value);
  }
  [Test] public void EveryStep_HasItsText_InOrder() {
   var steps = Regex.Matches(Src("Runtime/OS/Overlays.cs"), "new Step \\{ key = \"(\\w+)\"").Cast<Match>().Select(m => m.Groups[1].Value).ToList();
   Assert.AreEqual("garage,stats,code,combo,work,drag,speed,ship,dock,goals", string.Join(",", steps)); Assert.AreEqual(string.Join(",", steps), string.Join(",", TutorialText.All.Select(e => e.key)));
   foreach (var k in steps) Assert.AreEqual(k, TutorialText.Of(k).key);
  }
 }
}
