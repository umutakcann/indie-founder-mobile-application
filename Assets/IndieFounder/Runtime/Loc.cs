using System.Collections.Generic;
using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>S19 localization (Master design §13): TR / EN. New UI text goes through T(en, tr) so both languages stay in the
 /// code side by side (no missing keys). The choice is kept in PlayerPrefs; English until the player picks Türkçe in Settings.</summary>
 public static class Loc {
  const string KLang = "IF3D.lang";
  public static bool TR {
   get => PlayerPrefs.GetInt(KLang, 0) == 1; // English until the player picks Türkçe (the older screens are English-only)
   set { PlayerPrefs.SetInt(KLang, value ? 1 : 0); PlayerPrefs.Save(); Changed?.Invoke(); }
  }
  public static event System.Action Changed;
  public static string T(string en, string tr) => TR ? tr : en;
  // ---- S28 button names that are quoted on a second screen (the tutorial): one source, so the quote always matches the button.
  public static string StartDev => T("Start Development", "Geliştirmeye Başla");
  public static string PublishGame => T("Publish Game", "Oyunu Yayınla");
  public static string More => T("More", "Daha Fazla");
  /// <summary>The bubble over the founder's head when a phase waits for the player's choice.</summary>
  public static string YourCall => T("Your call!", "Sıra sende!");
  static readonly string[] CatTR = { "Bilgisayarlar", "Masalar", "Sandalyeler", "Mobilya", "Dekor", "Aydınlatma", "Teknoloji", "Duvar Eşyaları", "Premium" };
  static readonly string[] TierTR = { "Sıradan", "Nadir", "Epik", "Efsanevi" };
  public static string Cat(int i) => TR ? CatTR[i] : ShopCat.Names[i];
  public static string Tier(int i) => TR ? TierTR[i] : ShopCat.Tiers[i];
  public static string Layer(FLayer l) => l switch {
   FLayer.Rug => T("Rug", "Halı"), FLayer.Wall => T("Wall", "Duvar"), FLayer.Ceiling => T("Ceiling", "Tavan"), FLayer.Surface => T("Desk top", "Masa üstü"), _ => T("Floor", "Zemin") };
  /// <summary>Rule messages from RoomRules are English; this gives the Turkish line for the common ones.</summary>
  public static string Why(string en) {
   if (en == null || !TR) return en;
   if (en.Contains("reach") || en.Contains("block") || en.Contains("path")) return "Bir sandalyeye ya da kapıya giden yolu kapatıyor.";
   if (en.StartsWith("Overlaps")) return "Başka bir eşyayla çakışıyor.";
   if (en.Contains("Outside")) return "Oda sınırlarının dışında.";
   if (en.Contains("rotation")) return "Bu yön desteklenmiyor.";
   if (en.Contains("on itself")) return "Eşya kendi üstüne konamaz.";
   if (en.Contains("door")) return "Kapının önü boş kalmalı.";
   if (en.Contains("founder")) return "Kurucu masasının alanı boş kalmalı.";
   if (en.Contains("wall") || en.Contains("Wall")) return "Bu eşya bir duvara asılmalı.";
   if (en.Contains("desk") || en.Contains("Desk") || en.Contains("slot")) return "Boş bir masa yuvası gerekiyor.";
   if (en.Contains("cash") || en.Contains("money") || en.Contains("afford")) return "Yeterli paran yok.";
   if (en.Contains("Level")) return en.Replace("Requires Level", "Gereken seviye:");
   return en;
  }

  // ---- S27 Projects window. Core keeps its English names (rules, saves and mail use them); these give the Turkish text for the screen.
  static readonly Dictionary<string, string> NameTR = new Dictionary<string, string> {
   // genres, topics
   { "Platformer", "Platformer" }, { "Puzzle", "Bulmaca" }, { "Action", "Aksiyon" }, { "RPG", "RPG" }, { "Strategy", "Strateji" }, { "Horror", "Korku" }, { "FPS", "FPS" },
   { "Fantasy", "Fantastik" }, { "Slice of life", "Günlük yaşam" }, { "Sci-fi", "Bilim kurgu" }, { "Space", "Uzay" }, { "Medieval", "Orta Çağ" }, { "Zombies", "Zombi" }, { "Sports", "Spor" },
   // platforms, sizes, graphics, audio
   { "PC", "PC" }, { "Mobile", "Mobil" }, { "Console", "Konsol" }, { "Mini", "Mini" }, { "Small", "Küçük" }, { "Medium", "Orta" }, { "Large", "Büyük" },
   { "2D Simple", "2D Sade" }, { "2D Pixel Art", "2D Piksel Art" }, { "3D Low-poly", "3D Low-poly" }, { "3D Realistic", "3D Gerçekçi" }, { "Basic", "Basit" }, { "Studio", "Stüdyo" }, { "Orchestral", "Orkestra" },
   // focus phases and their questions
   { "Concept", "Konsept" }, { "Production", "Üretim" }, { "Polish", "Cila" },
   { "Where does the heart of this game live?", "Bu oyunun kalbi nerede atıyor?" }, { "Time to build it. What gets the most love?", "Şimdi geliştirme zamanı. En çok neye emek verelim?" }, { "Last stretch. How do we finish it?", "Son düzlük. Nasıl bitirelim?" },
   // focuses
   { "Gameplay", "Oynanış" }, { "Nail the core loop first.", "Önce temel döngü otursun." }, { "Story", "Hikâye" }, { "Characters people remember.", "Akılda kalan karakterler." }, { "Tech", "Teknoloji" }, { "A solid engine under everything.", "Her şeyin altında sağlam bir motor." },
   { "Levels", "Bölümler" }, { "Worlds worth exploring.", "Keşfetmeye değer dünyalar." }, { "Art", "Görseller" }, { "Make every frame pretty.", "Her kare göz alıcı olsun." }, { "Sound", "Ses" }, { "Music and juicy effects.", "Müzik ve dolgun efektler." },
   { "Bug hunt", "Hata avı" }, { "Fewer crashes, calmer critics.", "Daha az çökme, daha sakin eleştirmenler." }, { "Game feel", "Oyun hissi" }, { "Shake, squash, sparkle.", "Sarsıntı, esneme, ışıltı." }, { "Hype", "Tanıtım" }, { "Trailers, posts, a little noise.", "Fragman, paylaşım, biraz gürültü." },
   // Calc.Phase
   { "Live", "Yayında" }, { "Ready", "Hazır" }, { "Design", "Tasarım" }, { "Coding", "Kodlama" }, { "Testing", "Test" } };
  /// <summary>Shown name of a game option, phase, focus or focus line. A name without a Turkish entry stays English.</summary>
  public static string Name(string en) => TR && en != null && NameTR.TryGetValue(en, out var tr) ? tr : en;
  public static string FounderStatus(string en) => !TR ? en : en switch { "Idle" => "Boşta", "Walking" => "Yürüyor", "Working" => "Çalışıyor", "Coding" => "Kod yazıyor", _ => en };
  /// <summary>Why a project can't start, publish or update, or what unlocks an option. Matches the whole message (Why is loose and serves the room and store).</summary>
  public static string WhyProject(string en) {
   if (en == null || !TR) return en;
   switch (en) {
    case "Server": return "Sunucu";
    case "Requires Server.": return "Gereken: Sunucu.";
    case "Give your game a name.": return "Oyununa bir ad ver.";
    case "Finish and publish your current project first.": return "Önce mevcut projeni bitirip yayınla.";
    case "Publish the game first.": return "Önce oyunu yayınla.";
    case "No active project.": return "Üzerinde çalıştığın bir proje yok.";
    case "Not enough energy.": return "Yeterli enerjin yok."; // only if D.UseEnergy is ever switched on
   }
   if (Number(en, "Level ", "", out var n)) return "Seviye " + n;
   if (Number(en, "Requires Level ", ".", out n)) return "Gereken: Seviye " + n + ".";
   if (Number(en, "This project needs $", ".", out n)) return "Bu proje için $" + n + " gerekiyor.";
   if (Number(en, "An update costs $", ".", out n)) return "Güncelleme ücreti: $" + n + ".";
   if (Number(en, "Max ", " updates.", out n)) return "En fazla " + n + " güncelleme.";
   if (Number(en, "Can't publish before development is done (", "%).", out n)) return "Geliştirme bitmeden yayınlanamaz (%" + n + ").";
   return en;
  }
  /// <summary>True when s is exactly pre + digits + post.</summary>
  static bool Number(string s, string pre, string post, out string n) {
   n = null; if (s.Length <= pre.Length + post.Length || !s.StartsWith(pre, System.StringComparison.Ordinal) || !s.EndsWith(post, System.StringComparison.Ordinal)) return false;
   var mid = s.Substring(pre.Length, s.Length - pre.Length - post.Length); foreach (var c in mid) if (c < '0' || c > '9') return false; n = mid; return true;
  }
  /// <summary>Capitals: Turkish i → İ and ı → I by hand, because the build may run without culture data.</summary>
  public static string Upper(string s) => (TR ? s.Replace('i', 'İ').Replace('ı', 'I') : s).ToUpperInvariant();
  /// <summary>45% in English, %45 in Turkish.</summary>
  public static string Pct(int v) => !TR ? v + "%" : v < 0 ? "-%" + -v : "%" + v;
  /// <summary>D.FmtDur in the chosen language: "2m 05s" / "2 dk 05 sn".</summary>
  public static string Dur(float s) => TR ? D.FmtDur(s).Replace("m", " dk").Replace("s", " sn") : D.FmtDur(s);
 }
}
