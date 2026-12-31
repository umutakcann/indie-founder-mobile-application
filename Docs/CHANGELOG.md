# Değişiklik Günlüğü

## Yayınlanmadı — Oyun kapalıyken süren işler, hata düzeltmeleri
### Eklendi
- Kargo: fiyatı $1.000 ve üstü mağaza eşyası gerçek zamanla gelir ($250 başına 1 dk, en çok 30 dk). Oyun kapalıyken de ilerler; gelince bildirim çıkar ve eşya envantere düşer. Daha ucuz eşyalar (ilk masa, sandalye, bilgisayar dahil) hemen gelir. Para siparişte ödenir, sipariş kayıtta durur (`SaveData.orders`).
- Saatlik iş (Goals penceresi): 1 saat sürer, oyun kapalıyken de biter, ücretini ($200 × seviye) oyuncu alır. Aynı anda tek iş.
- Günlük görevler Goals penceresinde görünür (kural kodu vardı, ekranı yoktu) ve 5 tanedir: 2 kolay, 2 orta, 1 zor. Beşinin toplam ödülü eski üç göreviyle aynıdır.
- Ayarlar `balance.json` içinde (`_realtime`). Kayıt sürümü v4 kaldı. Oyun satışları kapalıyken sürmez.
- Projeler penceresi (oyun planı, geliştirme, odak seçimi, oyunlarım, istatistikler) Türkçe ve İngilizce. Dil değişince alt menü etiketleri ve açık pencerenin başlığı hemen yenilenir. Çeviri yalnız ekranda yapılır (`Loc.Name`, `Loc.WhyProject`); kurallar ve kayıt değişmedi. Bildirimler henüz İngilizce.
- Öğretici Türkçe ve İngilizce (`TutorialText`). Düğmeleri elle yazılmış adla değil, ekrandaki adla anar; dil değişince açık kart hemen yenilenir, adım yeniden başlamaz. Kurucunun üstündeki iş balonu da iki dilli.
### Düzeltildi
- Öğreticinin oyuna uymayan ipuçları: eski düğme adları (Talent, Shop, IDE), hayranların satışı artırdığı, Research'ün alt menüde olduğu ve yenilik açtığı, ilk oyunda odağı oyuncunun seçtiği yazıyordu.
- Sahne = oyun: kanepe, sehpa, iki raf ve halının evi artık kod sabitinden değil, Play başında sahneden ölçülür (`SceneRules`). Scene'de değişen yer, dönüş veya boyut sonraki açılışta geçerli olur; sahne değişmediyse oyuncunun koyduğu yer kalır (`Placed3D.mark`). Kayıt sürümü v4 kaldı.
- Sahne eşyası çakışınca envantere düşmez; yolundaki mağaza eşyası envantere gider. Sahnede silinen eşya görünmez engel bırakmaz. Oda büyüyünce sahne eşyası kendi hücresinde kalır (önceden kapat-aç sonrası duvarla kayıyor, kapladığı yer eskide kalıyordu).
- Ücretsiz başlangıç masası sahneden düzenlenebilir: menü **Indie Founder 3D → Add Starter Desk Point**. Anlatım: `Docs/SAHNE_DUZENLEME_TR.md`.
- Kasa eksideyken maliyeti 0 olan proje artık başlatılabilir (kira yüzünden kilitlenme).
- Hata ve yayıncı (streamer) mektupları adı geçen oyuna işler (`Mail.projectId`); kimliği olmayan eski mektuplar eskisi gibi son çıkan oyuna işler. Kayıt sürümü v4 kaldı.
- Envantere kaldırılan ücretsiz masa, sandalye ve bilgisayar oyun yeniden açılınca odaya geri dönmez; yalnız sahne ilk kez devralınırken yerleştirilir (`Furn3D.AdoptScene`).
- Cihaz saati geri alınınca oda inşaatı en çok kendi süresi kadar sürer.
- Cihaz saati geri alınınca günlük görev ödülleri ve günlük ödül hakkı yeniden açılmaz; saatlik iş de saat oynatılarak üst üste toplanamaz. Saati yanlışlıkla çok ileride kalmış oyuncunun kilidi bir saat oynayınca açılır.
- 28 yeni test: `S28TutorialTests` (Unity Test Runner'da henüz koşulmadı; .NET taklidiyle geçti).
- 32 yeni test: `S27LocTests` (Unity Test Runner'da henüz koşulmadı; .NET taklidiyle geçti).
- 21 yeni test: `S26SceneTests` (Unity Test Runner'da henüz koşulmadı; .NET taklidiyle geçti).
- 17 yeni test: `S25Tests` (Unity Test Runner'da henüz koşulmadı; .NET taklidiyle geçti).
- 11 yeni test: `S24FixTests` (Unity Test Runner'da henüz koşulmadı; .NET taklidiyle geçti).

## v0.20.0 (Build 31) — 22.12.2026 — Telefon ve tablet
### Eklendi
- `MobileLayout`: telefonda üst bar, dock, pencereler, bildirimler ve Oda Düzenleyici çentiğin / Dynamic Island'ın ve alt çizginin dışında kalır; arka plan tam ekran sürer. Masaüstünde hiçbir şey değişmez.
- Dokunmatikte daha büyük düğmeler (USS sınıfı `os-mobile`): düğmeler 50, küçükler 46, pencere kapatma 56, yuvarlak düğmeler 58 birim.
- Menü **Indie Founder 3D → Build Android (APK)**. iOS çıktısını tamamlayan `IosPostBuild` (bütün hedeflerde aynı en düşük iOS sürümü, şifreleme beyanı).
- 4 yeni test: `S23MobileTests` (toplam 147/147).
### Değişti
- En düşük iOS sürümü **16.0** (iPhone 8 ve sonrası); Unity 6000.7'nin kabul ettiği en düşük değer. Alt kenardan ilk kaydırma oyundan çıkarmaz.
- Dokunmatikte "üzerine gelme" sesi çalmaz (tıklama sesiyle üst üste biniyordu).
- Android paket adı `com.mighthawk.indiefounder3d`, sürüm kodu 31.
## v0.20.0 (Build 30) — 21.12.2026 — Mahalle ve kendi temanız
### Eklendi
- Oyun ekranı arka planı: stüdyo, gündüz bir mahallede köşe başında bir ev. Pencerenin arkasından cadde geçer, arabalar akar; karşıda evler, ağaçlar, sokak lambaları, bahçe çiti, posta kutusu ve çiçekler.
- Mahalle ve sol duvar S05 sahnesinde **gerçek objeler** ("Neighbourhood", "West wall"): her ev, ağaç, lamba, araba tek tek seçilip taşınabilir, kopyalanabilir, silinebilir. Mesh ve materyaller `Generated/Neighbourhood` altında kayıtlı; ağaçlar Anime Trees prefabları (LOD'lu, hafif). Menü: **Indie Founder 3D → Bake Neighbourhood & West Wall** (baştan üretir, sorar).
- `NeighborhoodPiece`: oda büyüyünce her parçanın kenarlarının ne kadar takip edeceği Inspector'dan ayarlanır; `drive` ile araba hızı; `hideInFront` ile kamerayı kapatırsa yalnız gölgesi kalır.
- Eksik sol duvar ve üç poster (`WestWall`); kamera arkasına geçince diğer duvarlar gibi gizlenir.
- **Arayüz teması** (`Resources/FounderOS/UITheme.asset`, menü **Indie Founder 3D → UI Theme**): panel, yazı, vurgu, buton ve durum renkleri, panel saydamlığı, köşe yuvarlaklığı, fontlar ve arayüz boyutu Inspector'dan değişir; oyun açıkken anında uygulanır. Hazır ayarlar (üç nokta menüsü): Espresso, Original, Forest.
- 6 yeni test: `S20NeighborhoodTests`, `S21UIThemeTests` (toplam 142/142).
- **Müzik:** oyunun kendi lo-fi parçası (`Resources/FounderOS/Music/theme.mp3`, 3:06) açılış ekranından itibaren döngüde çalar; diskten akışla (Vorbis) yüklenir, belleği şişirmez. Kodla üretilen eski müzik kaldırıldı.
- Ayarlar: **Ekran** bölümü (PC: Tam ekran / Pencere, kısayol F11).
- **Ön kapı** (sahnede "Front Entrance", menü **Indie Founder 3D → Build Front Entrance**): arka duvardaki kapı artık sokağa açılan gerçek bir giriş. İçeride kasa ve paspas var; dışarıda boyalı kapı kanadı (pirinç kulp, mektup yarığı, kapı numarası), saçak, fener, iki basamak, paspas ve saksılar var. Oda büyüyünce duvarla birlikte kayar. 1 yeni test: `S22EntranceTests` (toplam 143/143).
### Değişti
- Ayarlar menüsü MVP için sadeleşti: tüm başlık ve düğmeler Türkçe/İngilizce; sıra Dil → Ses (Müzik, Efektler) → Grafik → Optimize → Ekran; çalışmayan "Google Play / App Store bağla" düğmeleri ve "müzik yakında" notu kaldırıldı. Müzik %0'da duraklar.
- Butonlar ve menüler: daha büyük dokunma alanı (42 px, küçükler 36 px), kalın etiketler, basınca içeri gömülen alt kenar ve hafif küçülme, belirgin "seçili" görünümü; dock simgeleri üzerine gelince kalkar; Ayarlar bölümleri çizgiyle ayrılır; başlık ekranı pencereleri daha geniş ve okunur.
- Kapı kanadı kapalı (paketteki model aralık duruyordu) ve duvar yüksekliğine indirildi; eskiden duvarın üstünden taşıyordu.
- Açılış ekranında sol üstte pencerede yanıp sönen küçük sarı kareler ("şehir ışıkları") kaldırıldı; dağınık piksel gibi görünüyordu.
- Varsayılan görünüm: mor/lacivert cam paneller yerine sıcak koyu paneller, turkuaz vurgu, hardal butonlar, daha az yuvarlak köşeler, başlıklarda Space Grotesk; uygulama ve oyun kapağı renkleri toprak tonlarına çekildi. `FounderOS.uss` içindeki tüm renkler artık tema değişkeni.
- Unity 6000.7.1f1. Havada duran tavan lambasının çizimi kapatıldı.
- **Kamera sabit**: ofisin kendi açısında kalır, yalnız yakınlaştırma çalışır (`Foundation.fixedCamera`, Inspector'dan kapatılırsa döndürme ve Ayarlar'daki açı kaydırıcısı geri gelir). Öğreticinin "sürükleyip döndür" adımı "yakınlaştır" oldu.
- **Keskin görüntü**: Low profili artık %80 değil tam çözünürlükte, MSAA 2x; High ve Ultra MSAA 4x (FXAA kaldırıldı, bulanıklaştırıyordu). Gölge mesafesi 50 → 25/30 m, böylece gölge kenarları daha keskin.
- **Yeni arabalar**: kutu gövde yerine eğimli kaput, cam kabin, tavan, direkler, tampon, ızgara, ayna, far/stop; lastikler pahlı ve jantlı. Üç tip: hatchback, sedan, küçük van.

## v0.19.0 (Build 29) — 10.12.2026 — Master tasarım: oda, envanter, profesyonel UI
### Eklendi
- Oda Düzenleyici: uzun basarak/“Odayı Düzenle” ile giriş; taşı, döndür (R), depola (Del), stil, sat (iki dokunuş onayı); geri al/yinele (Ctrl+Z/Y); Bitti/İptal atomik.
- Serbest ızgara yerleşimi, katmanlar (zemin/halı/duvar/tavan/yüzey), duvara yapışma, rezerv alan plakaları, yürüme yolu denetimi.
- Mağaza: arama, 4 sıralama, önizleme, envantere al, al ve yerleştir; ayak izi/katman/sahip olunan sayısı.
- Ofis uygulaması: incelenen eşya kartı, istasyon durumu, oda bonusları, gruplanmış envanter, genişleme önizlemesi.
- Çalışanlar istasyonlarına yürür; istasyonsuz çalışan kapıda bekler ve %50 verimle çalışır.
- HUD: kamera sıfırla, yakınlaştır/uzaklaştır, itibar çipi, “Daha fazla” sayfası.
- Başlık ekranı: Ayarlar + Başarımlar, ses düğmesi; EN/TR dil seçimi (`Loc`).
- `.ifb` düğme kiti, 15 yeni ikon (`Editor/IconForge.cs`), para sesi.
- Bozuk kayıt yedeği (`_corrupt`), oda değişince geçersiz yerleşimleri depoya alma.
### Değişti
- Kayıt v4 (uid’li yerleşim + envanter), v2/v3 kayıtları otomatik göç eder.
- Hediye eşyalar satılamaz ve bonus vermez; kopya bonusu azalan, kategori tavanlı.
- Varsayılan dil İngilizce.
### Düzeltildi
- Hediye masadaki monitörün havada durması.
- Ortalanmayan düğme metinleri; çift ayarlar dişlisi; koyu yakınlaştır ikonu.
- Oda Düzenleyici komutları tıklama dağıtımı bitince çalışır.
