using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace IndieFounder.ThreeD {
 /// <summary>S28 · What the founder says in the tutorial, TR / EN (no Unity UI here, so the texts are tested outside Unity too).
 /// Lines are ≤ 12 words. Buttons are never typed by name: {projects}, {start}... take the name the player sees on the screen right now.
 /// Names change, so Turkish puts no suffix on a placeholder ("{projects} penceresini aç").</summary>
 public static class TutorialText {
  public sealed class Entry {
   public readonly string key; readonly string sayEn, sayTr, hintEn, hintTr;
   public Entry(string key, string sayEn, string sayTr, string hintEn, string hintTr) { this.key = key; this.sayEn = sayEn; this.sayTr = sayTr; this.hintEn = hintEn; this.hintTr = hintTr; }
   public string Say => Loc.T(sayEn, sayTr); public string Hint => Loc.T(hintEn, hintTr);
  }
  public static readonly Entry[] All = {
   new Entry("garage",
    "Okay! This is {company}. Let me show you how this works.", "Tamam! Burası {company}. Gel, işlerin nasıl yürüdüğünü göstereyim.",
    "We make games, people buy them, the studio grows. That's it.", "Oyun yaparız, insanlar satın alır, stüdyo büyür. Hepsi bu."),
   new Entry("stats",
    "Top right: cash, fans and team. Cash runs out. Fans don't.", "Sağ üstte para, hayranlar ve ekip var. Para biter, hayran kalır.",
    "Cash pays for games and gear. Fans unlock better gear.", "Para oyuna ve eşyaya gider. Hayranlar yeni eşyaların kilidini açar."),
   new Entry("code",
    "Every game starts in {projects}. Tap the code icon.", "Her oyun burada başlar: {projects}. Kod simgesine dokun.",
    "It's the second button on the bottom bar.", "Alt çubuktaki ikinci düğme."),
   new Entry("combo",
    "Pick a topic and a genre. Some combos just click.", "Bir konu ve tür seç. Bazıları birbirine çok yakışır.",
    "First game? Keep the defaults and press {start}.", "İlk oyun için hazır seçimler yeter. {start} düğmesine bas."),
   new Entry("work",
    "Now I code. The bubble over my head shows my progress.", "Kod yazmaya başladım. Ne kadar ilerlediğimi başımın üstündeki balondan izle.",
    "I pick my focus for now. Later, \"{call}\" means you choose it in {projects}.", "Şimdilik odağı ben seçiyorum. Sonra balonda \"{call}\" yazınca sen seç: {projects}."),
   new Entry("drag",
    "While I work, take a closer look. Pinch or scroll to zoom.", "Ben çalışırken yakından bak. İki parmağınla ya da fare tekerleğiyle yakınlaş.",
    "Zoom in, then tap me to say hi.", "Yakınlaş, sonra bana dokunup selam ver."),
   new Entry("speed",
    "Too slow? Speed up time bottom right. Pause for a break.", "Yavaş mı geldi? Sağ altta zamanı hızlandır. Mola için duraklat.",
    "1x, 2x, 3x. I code faster. I don't sleep more.", "1x, 2x, 3x. Kodum hızlanır, uykum artmaz."),
   new Entry("ship",
    "It's done! Publish before I add 'one more feature'.", "Bitti! Ben 'bir özellik daha' demeden yayınla.",
    "Press {publish} in {projects}. The score card explains the review.", "{projects} penceresinde {publish} düğmesine bas. Puan kartı notun nedenini anlatır."),
   new Entry("dock",
    "Sales roll in for a while. Then we make a bigger one.", "Satışlar bir süre devam eder. Sonra daha büyük bir oyun yaparız.",
    "{team} hires help. {store} buys gear. {more} → {research} shows what players liked.", "Çalışan almak için {team}, eşya için {store}. Neyin tuttuğunu gör: {more} → {research}."),
   new Entry("goals",
    "Goals are top left. Clear them and this garage becomes a studio.", "Hedefler sol üstte. Hepsini bitir, bu garaj gerçek bir stüdyo olsun.",
    "That's everything. Let's make hits!", "Bu kadar. Hadi hit oyunlar yapalım!"),
  };
  public static Entry Of(string key) => Array.Find(All, e => e.key == key);
  public static string Next => Loc.T("Next", "İleri");
  public static string LetsGo => Loc.T("Let's go", "Hadi başlayalım");
  public static string Skip => Loc.T("Skip tutorial", "Öğreticiyi geç");
  public static string Complete => Loc.T("Tutorial complete — the studio is yours.", "Öğretici bitti. Stüdyo artık senin.");
  public static string NoCompany => Loc.T("your studio", "senin stüdyon");
  public static string NoFounder => Loc.T("your founder", "kurucun");
  public static string NoPill => Loc.T("Founder", "Kurucu");
  /// <summary>The founder's name on the card.</summary>
  public static string Pill(string founder) => string.IsNullOrWhiteSpace(founder) ? NoPill : founder;

  /// <summary>Placeholders that are the title of a Founder OS app (placeholder → app id).</summary>
  public static readonly Dictionary<string, string> AppOf = new Dictionary<string, string> { { "projects", "ide" }, { "team", "talent" }, { "store", "shop" }, { "research", "research" } };
  /// <summary>Fills every placeholder in one pass, so a company called "{projects}" stays as the player typed it.</summary>
  public static string Fill(string s, string company, string founder, Func<string, string> appTitle) => Regex.Replace(s, @"\{(\w+)\}", m => {
   switch (m.Groups[1].Value) {
    case "company": return string.IsNullOrWhiteSpace(company) ? NoCompany : company;
    case "founder": return string.IsNullOrWhiteSpace(founder) ? NoFounder : founder;
    case "start": return Loc.StartDev; case "publish": return Loc.PublishGame; case "call": return Loc.YourCall; case "more": return Loc.More;
    default: return AppOf.TryGetValue(m.Groups[1].Value, out var id) ? appTitle(id) : m.Value;
   }
  });
 }
}
