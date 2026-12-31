# Ajan panosu: Indie Founder

Gece ekibi işi buradan alır. Umut sırayı değiştirebilir, madde ekleyebilir ya da silebilir.
Her gece en çok bir madde yapılır. Kurallar: AGENTS.md, ana dala dokunma, test geçmeden gönderme, Unity'de denenmeyeni "denendi" diye yazma.

## Sırada
- [ ] Eski metinleri Loc.T ile iki dilli yap (DEVAM.md, madde 2). Gecede bir ekran. Projeler penceresi (29.12.2026) ve öğretici (01.01.2027) bitti. Sıradaki: sol proje kartı ("Active Project", "Publish Game") ve sol üst hedef paneli ("Main Goals"), çünkü öğretici sürerken ve hemen sonra Türkçe kartın yanında İngilizce duruyorlar. Sonra: giriş konuşması, `Game.Say` bildirimleri, kurulum ekranı, Ekip, Finans, Araştırma, Pazarlama, Genişleme, Gelen kutusu, Şirket.
- [ ] Öğretici "Bitti!" kartını oyun bitmeden gösterebiliyor (eski hata): geliştirme sürerken "speed" adımında İleri'ye basılırsa kapalı Yayınla düğmesine yönlendiriyor. Kart, oyun bitene kadar beklesin.
- [ ] "Öğreticiyi tekrar oynat" geliştirme sırasında açılırsa odak seçimlerini oyuncuya sormadan ve en iyisini seçerek yapıyor (eski hata, `InTutorial` / `TutorialFocus`). Yalnız ilk oyunda yapsın.
- [ ] Öğretici, devam oyunları, reklam kampanyaları ve Small Office için bot testi yaz, bulunan hataları düzelt.

## Umut'un kararını bekleyen

## Umut'un Unity'de deneyeceği
- [ ] Proje hatasız derleniyor mu, EditMode testleri geçiyor mu
- [ ] Bedava masayı envantere kaldır, kapat-aç: masa envanterde kalıyor mu
- [ ] Eski bir kayıt açılınca oda ve eşyalar yerinde mi
- [ ] Mağazadan $1.000 üstü bir eşya sipariş et, oyunu kapat, süre dolunca aç: "Kargon geldi" çıkıyor mu, eşya envanterde mi
- [ ] Scene'de kanepeyi taşı, döndür, büyüt, kaydet, Play: aynen görünüyor mu; Add Starter Desk Point ile başlangıç masasını taşı (Docs/SAHNE_DUZENLEME_TR.md)
- [ ] Ayarlar > Türkçe: Projeler penceresinin üç sekmesi (oyun planı, geliştirme, oyunlarım) Türkçe mi, uzun yazılar sığıyor mu ("Geliştirmeye Başla", "YILIN OYUNU", "İstatistikler"); dil değişince alt menüdeki "Projeler" yazısı hemen değişiyor mu
- [ ] Ayarlar > Türkçe, sonra yeni şirket aç (oyun yayınlamış kayıtta tekrar oynatma bazı kartları atlar): öğreticinin 10 kartı Türkçe mi, yazılar karta sığıyor mu (telefonda da), "→" işareti görünüyor mu; kart açıkken dili değiştirince yazı hemen değişiyor mu
- [ ] Goals penceresi: saatlik işi başlat, kapat-aç, ücreti al; 5 günlük görev telefonda da düzgün görünüyor mu (TR ve EN)

## Bitenler
- [x] 01.01.2027: öğretici Türkçe ve İngilizce, düğme adları ekrandakiyle aynı, oyuna uymayan ipuçları düzeldi (Unity'de denenmedi)
- [x] 29.12.2026: Projeler penceresi Türkçe ve İngilizce; dil değişince alt menü ve açık pencere başlığı yenilenir (Unity'de denenmedi)
- [x] 28.12.2026: sahne = oyun; Scene'deki yer, dönüş ve boyut Play'de korunur (Unity'de denenmedi)
- [x] 28.12.2026: kapalıyken kargo ve saatlik iş, 5 günlük görev ve ekranı, saat geri alma koruması (Unity'de denenmedi)
- [x] 25.12.2026: eksi parada bedava oyun, hata mektubunun doğru oyuna işlemesi, envanterdeki masa, oda inşaatı süresi
