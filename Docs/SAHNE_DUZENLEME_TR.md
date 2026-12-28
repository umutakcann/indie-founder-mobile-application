# Sahneyi düzenleme: Scene'de ne görüyorsan oyunda o var

Sahne: `Assets/IndieFounder/Scenes/S05.unity`. Play kapalıyken düzenle, **Ctrl+S** ile kaydet, sonra Play'e bas.

> **Dikkat:** Play açıkken yaptığın değişiklik, Play'den çıkınca silinir. Bu Unity'nin olağan davranışıdır. Önce Play'i durdur.

## Neyi nereden değiştirirsin?

| Eşya | Nerede | Yer | Dönüş | Boyut |
|---|---|---|---|---|
| Kanepe, metal raf, duvar rafı | `Couch_08`, `(Prb)Shelves1`, `(Prb)Shelves2` | Scene | Scene | Scene |
| Beyaz sehpa | `Office > Founder Seat > (Prb)CoffeTable` | Scene | Scene | Scene |
| Halı | `Office > Rug` | Scene | Scene | Scene |
| Ana karakter | `Sitting Idle founder` | Scene | Scene | Scene |
| Kurucunun masası, sandalyesi, bilgisayarı | `Office` altındaki parçalar (`Desk`, `Chair seat`, `Monitor`...) | Scene | Scene | Scene |
| Duvarlar, kapı, saat, posterler, sokak | kendi nesneleri | Scene | Scene | Scene |
| Ücretsiz başlangıç masası, sandalyesi, PC'si | `Starter Desk Point` (aşağıda) | Scene | Scene | Scene (üçü birlikte) |
| Mağaza eşyaları | `Resources/IF3D/Furniture/<ad>.prefab` | Oyuncu koyar | Oyuncu çevirir | Prefab |

**Başlangıç masası:** Kodla üretildiği için sahnede yoktur. Menüden **Indie Founder 3D > Add Starter Desk Point** seç. Kahverengi bir masa taslağı çıkar; onu taşı, döndür, büyüt, kaydet. Nokta yoksa masa eski yerinde durur.

**Mağaza eşyaları:** Yerleri kayıttan, boyutları prefab'dan gelir. Prefab'ı açıp kök nesnenin **Scale** değerini değiştir. Kökün yer ve dönüşü oyunda sıfırlanır; bunları alt nesnede yap. Prefab'ı olmayan eşya kodla çizilir. **Bake Scene Objects & Prefabs** menüsü eksik prefab'ları üretir. "Overwrite" olanı seçme, elle yaptığın değişiklikleri siler. Prefab boyutu eşyanın ızgarada kapladığı yeri değiştirmez.

## Oyuncu eşyayı taşıdıysa hangisi geçerli?
- Sahneye dokunmadıysan oyuncunun koyduğu yer kalır.
- Sahnede eşyayı taşıdıysan, döndürdüysen veya büyüttüysen sonraki açılışta **sahnedeki yeni hali** geçerli olur.
- Sahnedeki eşya çakışsa bile kaybolmaz. Yerinde duran mağaza eşyası envantere gider, silinmez.
- Sahnede sildiğin veya kapattığın eşya oyunda da olmaz.
- Eşya büyüyünce ızgarada kapladığı yer de büyür. Başlangıç masasında yalnız görüntü büyür.

## Hâlâ koddan gelenler
- Kameranın yeri ve yakınlığı (yalnız açısı değişir: `Office` > `Camera Yaw`); güneşin gün içindeki dönüşü.
- Kurucu masası çevresinde ve kapı önünde boş tutulan alan. Masayı uzağa taşırsan bu alan eski yerinde kalır.
- Çalışanların oturma yüksekliği ve kapı yanındaki bekleme yeri. `Staff Seat` alanı kullanılmıyor; çalışan, masanın sandalyesine oturur.

## Sorun olursa
1. Sahneyi Play kapalıyken değiştirip kaydettin mi?
2. Nesnenin veya üstündekilerin adını değiştirdin mi? Oyun ilk beş satırdaki eşyaları (kanepe, raflar, sehpa, halı) adından bulur; eski adını geri ver.
3. Console penceresinde kırmızı hata varsa onu gönder.
4. **Trial Run (fresh company, save untouched)** menüsüyle yeni bir şirkette dene; kaydın bozulmaz.
