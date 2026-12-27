# Beş Ada: gemiyle gezilen ortak CV

Ziyaretçi adını yazar, adı geminin yelkeninde görünür. Sisli bölgeye yaklaşınca denizden adanın dev koruyucusu çıkar; gemi kendisi ateş eder, dev üç isabette batar ve ada denizden yükselir. Ziyaretçi iskeleye yanaşıp o kişinin CV'sini tabelalardan okur.

Beş CV'ye de bakana, adına düzenlenmiş **Kaptanlık Belgesi** çıkar. Oyunu geçip CV'leri listeden açan da belgeyi alır. Gemi batmaz.

## Kurulum

1. Unity 6'da **Universal 3D (URP)** projesi aç. Sürüm: 6000.6.5f1.
2. `cikti/AdaCV.unitypackage` dosyasını projeye sürükle, **Import** de.
3. Üst menü: **Ada CV > Hizli Kur**. Sahne kurulur.
4. **Play**'e bas.

## CV'yi doldurma

Üst menü: **Ada CV > Kurucu Penceresi**. Kişini seç, köşeli parantezli yazıları kendi bilginle değiştir.

| Alan | Ne yapar |
|---|---|
| Tema | Adanın süsleri: Teknoloji, Sehir, Spor, Doga, Muzik. `Halis`, `Berkant` ve `Tugce` yalnız o kişilerin adası içindir |
| Koruyucu | Adanın devi: Ahtapot, KopekBaligi, Yengec, Robot, Denizanasi |
| Unvan | Ada başlığında ve belgede imzanın altında görünür |
| Renk | Bayrak, tabela altlıkları ve listedeki renk |
| Ozel Zemin, Zemin Rengi | İsteğe bağlı: adanın zemini temanın rengi yerine bu renk olur |
| Devin Sozu | İsteğe bağlı: dev uyanınca söylediği tek cümle |
| Esyalar | İsteğe bağlı: kumsala en çok 4 kişisel eşya. Üzerine gelince adı ve cümlesi çıkar. Model boşsa sandık konur |
| Karakter Modeli | İsteğe bağlı: adanın ortasına konacak 3D model |
| Bolumler | En çok 5 tabela. Ozet üzerine gelince, Metin tıklayınca çıkar |

- Fotoğraf: resmi `Assets` içine at, Texture Type'ı **Sprite (2D and UI)** yap, bölümün **Fotograflar** listesine sürükle.
- Ad, unvan, tema, koruyucu, renk, zemin, eşya sayısı, eşya modeli ya da başlık değişince **Sahneyi Kur / Güncelle**'ye bas. Özet, metin, fotoğraf, devin sözü ve eşya cümlesi için gerekmez.
- Yeniden kurmak CV yazılarını silmez, ama AdaCV sahnesinde elle yapılan değişiklikleri siler.
- Yeni paketi eski projenin üstüne alırken, CV'ni doldurduysan Import penceresinde `Veriler` içindeki kendi dosyanın işaretini kaldır; yoksa yazdıkların silinir.
- Herkesin verisi ayrı dosyadadır (`Assets/AdaCV/Veriler`), aynı anda çalışırken çakışmaz.

## Web'e çıkarma

1. **Ada CV > WebGL ayarlarini uygula**
2. **File > Build Profiles > Web > Switch Platform > Build And Run**

`index.html` çift tıklanarak açılmaz. Build And Run kullan ya da çıktıyı bir siteye yükle.

## Kontroller

WASD ya da oklar: sür. Ateş otomatiktir. Adada fareyle tabelaya tıkla. Esc: açık yazıyı kapat.
Telefonda dokunmatik kontrol yok.

## Sunumdan önce

- Köşeli parantezli yazı kalmasın: beş kişinin unvanı ve beş bölümü dolu olsun.
- Başlangıçta adını hocaya yazdırın; belge o adla çıkar. Ad yazılmazsa "Misafir Kaptan" yazar.
- Süre darsa "CV'leri gör" düğmesi her adayı doğrudan açar.
- Yeni ziyaretçi için bitişte "Baştan oyna" de.
