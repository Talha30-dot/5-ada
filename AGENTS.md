# AGENTS.md: yapay zeka için proje raporu

Bu dosya, bu depoda çalışacak yapay zeka yardımcıları (Claude Code, Codex, Cursor vb.) için yazıldı. Kullanıcıyla Türkçe konuş.

## Proje

"Beş Ada": Halis, Talha, Berkant, Mert ve Tuğçe'nin ortak interaktif CV oyunu. Unity 6 (6000.6.5f1), Universal 3D (URP), hedef WebGL. Grup ödevidir. Depo adı `5-ada` (eski adı `dort-ada`). Yayınlanan web sürümü `docs` klasöründedir; kod değişince kendiliğinden yenilenmez.

Akış: ziyaretçi adını yazar (yelkende görünür) → gemiyi sürer → sise yaklaşınca dev koruyucu çıkar → gemi kendisi ateş eder → üç isabette dev batar, ada yükselir → iskeleye yanaşıp tabelalardan CV okunur → bütün adalara bakınca Kaptanlık Belgesi çıkar. CV'ler oyun oynamadan listeden de açılabilir. Gemi batmaz.

Kurulum, CV doldurma ve kontroller: [`unity/OKU.md`](unity/OKU.md).

## Depo ile Unity projesi ayrıdır

Depoda Unity projesi **yoktur**; yalnız oyunun klasörü ve hazır paketi vardır.

| Depoda | Unity projesinde |
|---|---|
| `unity/AdaCV/` | `Assets/AdaCV/` |
| `cikti/AdaCV.unitypackage` | Projeye sürükleyip Import edilir |

- Paket, `unity/AdaCV` içeriğinin ayrı bir kopyasıdır. `.cs` ya da `.asset` değiştirmek paketi **güncellemez**.
- Paketi yenilemek için: dosyalar Unity projesindeki `Assets/AdaCV` içinde güncelken `Scripts`, `Editor`, `Veriler` klasörlerini seç, **Assets > Export Package** ile `cikti/AdaCV.unitypackage` üzerine yaz. `Uretilen` ve `Sahne` klasörleri pakete girmez.
- Unity'de yapılan değişiklikleri depoya alırken `Assets/AdaCV` içindeki `Scripts`, `Editor`, `Veriler` klasörlerini `.meta` dosyalarıyla birlikte `unity/AdaCV` içine kopyala. `.meta` dosyalarını silme ve yeniden üretme: veri dosyaları kodlara bu kimliklerle bağlı.

## Sahne kodla kurulur

Sahne elle düzenlenmez. **Ada CV > Hizli Kur** (ya da Kurucu Penceresi'ndeki **Sahneyi Kur / Güncelle**) bütün sahneyi, mesh'leri, malzemeleri ve arayüzü koddan üretir (`Assets/AdaCV/Sahne`, `Assets/AdaCV/Uretilen`).

- Sahnede elle yapılan her değişiklik bir sonraki kurulumda silinir. Görsel ya da yerleşim değişikliğini `Editor/` içindeki kodda yap.
- Modeller, sesler ve dokular için dış dosya yoktur: şekiller `Editor/Atolye.cs` ile, sesler `Scripts/Ses.cs` içinde üretilir.

## Kod haritası

`unity/AdaCV/Editor` (yalnız Unity editöründe, sahneyi kurar):

| Dosya | İşi |
|---|---|
| `SahneKur.cs` | Ana kurucu: ışık, kamera, deniz, gemi, adalar, kalıplar. Örnek veriler de burada |
| `AdaKur.cs` | Ada zemini, tema süsleri, tabelalar, iskele, sis, kişisel eşyalar |
| `HalisAdasi.cs` | Yalnız Halis'in adası (tema: `Halis`): F1 pisti, oyun köşesi, Beşiktaş köşesi |
| `TugceAdasi.cs` | Yalnız Tuğçe'nin adası (tema: `Tugce`): ressam paleti üstünde resim, fotoğraf ve F1 köşesi |
| `BerkantAdasi.cs` | Yalnız Berkant'ın adası (tema: `Berkant`): matcha ve kitap, Galatasaray, tamir masası, basketbol |
| `KisiselAdalar.cs` | Talha'nın (`2_Talha`, tema `Sehir`) ve Mert'in (`4_Mert`, tema `Doga`) adaları |
| `KoruyucuKur.cs` | Beş dev modelinin kurulumu |
| `ArayuzKur.cs` | Bütün ekranlar ve Kaptanlık Belgesi |
| `Atolye.cs` | Renk paleti, malzeme, low-poly mesh ve parça ekleme araçları |
| `KurucuPenceresi.cs` | CV doldurma penceresi ve WebGL ayarları |

`unity/AdaCV/Scripts` (oyun sırasında çalışır):

| Dosya | İşi |
|---|---|
| `OyunYoneticisi.cs` | Oyun durumu (`Baslangic`, `Deniz`, `Ada`, `Bitis`), gülle ve efektler |
| `Gemi.cs` | Sürüş, otomatik ateş, yelken yazısı, pusula |
| `Koruyucu.cs` | Devin uyanması, saldırması, batması |
| `Ada.cs` | Adanın sis altında beklemesi ve yükselmesi |
| `Arayuz.cs` | Ekranların davranışı |
| `KisiVerisi.cs` | Bir kişinin CV ve ada verisi (ScriptableObject) |
| `Deniz.cs` | Dalgalı deniz; yüzen her şey aynı dalga fonksiyonunu kullanır |
| `Istasyon.cs`, `Esya.cs` | Tıklanan tabela ve üzerine gelinen eşya |
| `YarisArabasi.cs` | Halis'in pistinde tur atan araba; üzerine gelinince durur |
| `TuvalBoyama.cs`, `FotografMakinesi.cs`, `DalgalananBayrak.cs` | Tuğçe'nin adası: resmini boyayan tuval, flaş patlatan makine, damalı bayrak |
| `Girdi.cs` | Klavye ve fare (yeni ve eski Input sistemi) |
| `KameraTakip.cs`, `Ses.cs`, `Gulle.cs`, `Parca.cs`, `Donen.cs` | Kamera, ses, mermi, parçacık, dönen süs |

## Kişi verileri

Her kişinin tek dosyası var: `unity/AdaCV/Veriler/` içinde `1_Halis`, `2_Talha`, `3_Berkant`, `4_Mert`, `5_Tugce` (`.asset`). Adaların sırası dosya adından gelir.

- **Yalnız kullanıcının kendi dosyasını doldur.** Başkasının CV dosyasına dokunma.
- CV bilgisi uydurma. Kullanıcı vermediyse `[köşeli parantezli]` yer tutucu kalsın.
- CV'yi tercihen Unity'de **Ada CV > Kurucu Penceresi**'nden doldurt. `.asset` elle düzenlenirse Unity'nin YAML biçimini ve `m_Script` satırını bozma.
- Sınırlar: en çok 5 bölüm (tabela), en çok 4 kişisel eşya.
- `Halis` temasında ilk üç eşya kumsala konmaz; cümleleri sırayla oyun, Formula 1 ve Beşiktaş köşesinde çıkar. `Tugce` temasında sıra resim, fotoğraf, Formula 1'dir. Talha, Berkant ve Mert'te de eşya sırası ada kodundaki köşe sırasıdır. `AdaTemasi` listesine yeni temayı yalnız sona ekle; veri dosyaları temayı sıra numarasıyla saklar. Sırayı değiştirme.
- Oyun internete konacağı için telefon ve ev adresi yazdırma.
- Ad, unvan, tema, koruyucu, renk, zemin, eşya sayısı, eşya modeli ya da bölüm başlığı değişince sahne yeniden kurulmalıdır. Özet, metin, fotoğraf, devin sözü ve eşya cümlesi için gerekmez.

## Birlikte çalışma

- Yeni paketi içe aktarırken Import penceresinde `Veriler` altındaki kendi dosyanın işaretini kaldır; yoksa doldurduğun CV silinir.
- `cikti/AdaCV.unitypackage` ikili dosyadır, git birleştiremez. Paketi aynı anda iki kişi yenilemesin.
- İşe başlamadan `git pull`. Kullanıcı istemeden commit ve push yapma.
- İsimler ve yorumlar Türkçe (kod adlarında Türkçe karakter yok); aynı düzeni sürdür.

## Doğrulama

Otomatik test yok. Değişiklikten sonra Unity Console'da derleme hatası olmadığını kontrol et, kurulum kodu değiştiyse **Hizli Kur** çalıştır, **Play** ile dene. Unity'de çalıştıramadıysan bunu kullanıcıya açıkça söyle.

`index.html` çift tıklanarak açılmaz; web denemesi için **Build And Run** kullan.
