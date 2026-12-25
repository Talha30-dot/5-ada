using UnityEngine;

/// <summary>Oyuncunun gemisi. Oyuncu yalnız sürer; koruyucu menzile girince gemi kendisi ateş eder ve asla batmaz.</summary>
public class Gemi : MonoBehaviour
{
    [Header("Sürüş")]
    public float azamiHiz = 17f;
    public float ivme = 11f;
    public float donusHizi = 75f;
    [Header("Otomatik ateş")]
    public float menzil = 46f;
    public float atesAraligi = 1.1f;
    public float gulleHizi = 36f;
    [Header("Sahne bağlantıları")]
    public Transform govde;
    public Transform pusula;
    public Transform namlu;
    public TextMesh yelkenYazisi;

    public const float DunyaYaricapi = 145f;
    public float Hiz { get; private set; }

    float sonrakiAtes, sonrakiKopuk, yatis;

    void Update()
    {
        var oyun = OyunYoneticisi.Ornek;
        bool denizde = oyun.Durum == OyunDurumu.Deniz;
        bool kumanda = denizde && oyun.YukselenAda == null;   // ada yükselirken kamera adaya bakar, dümen bekler
        if (denizde) Sur(oyun, kumanda ? Girdi.Gaz : 0, kumanda ? Girdi.Dumen : 0);
        else Hiz = 0;
        if (kumanda) AtesKontrol(oyun);
        Yuz();
        PusulayiCevir(oyun, kumanda);
    }

    void LateUpdate()
    {
        // 3D yazı yelkenin arkasından da göründüğü için hep kameraya bakan yüze geçer.
        bool arkadan = Vector3.Dot(OyunYoneticisi.Ornek.kamera.transform.position - transform.position, transform.forward) < 0;
        Transform y = yelkenYazisi.transform;
        y.localRotation = Quaternion.Euler(0, arkadan ? 0 : 180, 0);
        y.localPosition = new Vector3(0, y.localPosition.y, arkadan ? -0.1f : 1.2f);
    }

    void Sur(OyunYoneticisi oyun, float gaz, float dumen)
    {
        float dt = Time.deltaTime;
        float hedef = gaz > 0 ? azamiHiz : gaz < 0 ? -azamiHiz * 0.4f : 0;
        Hiz = Mathf.MoveTowards(Hiz, hedef, ivme * (gaz == 0 ? 0.6f : 1f) * dt);
        // Dururken de yavaşça dönebilsin; kıyıya sıkışan oyuncu kurtulur.
        float etki = Mathf.Lerp(0.5f, 1f, Mathf.Abs(Hiz) / azamiHiz) * (Hiz < -0.5f ? -1 : 1);
        transform.Rotate(0, dumen * donusHizi * etki * dt, 0);
        yatis = Mathf.Lerp(yatis, -dumen * 9f * Mathf.Abs(Hiz) / azamiHiz, 4 * dt);
        Vector3 p = transform.position + transform.forward * Hiz * dt;
        p.y = 0;

        if (p.magnitude > DunyaYaricapi) p = p.normalized * DunyaYaricapi;
        foreach (var ada in oyun.adalar)
        {
            var k = ada.koruyucu;
            if (k.Yasiyor && k.Uyanik)
            {
                Vector3 kf = p - k.transform.position; kf.y = 0;
                if (kf.magnitude < k.govdeYaricapi) p += kf.normalized * (k.govdeYaricapi - kf.magnitude);
            }
            Vector3 m = ada.transform.position; m.y = 0;
            Vector3 fark = p - m;
            if (fark.magnitude < ada.EngelYaricapi)
            {
                p = m + (fark.sqrMagnitude < 0.01f ? Vector3.forward : fark.normalized) * ada.EngelYaricapi;
                Hiz *= Mathf.Exp(-3f * dt);
                if (k.Yasiyor) oyun.arayuz.Ipucu("Sis yolu kapatıyor: önce koruyucuyu yen.");
            }
        }
        transform.position = p;

        if (Mathf.Abs(Hiz) > 4 && Time.time > sonrakiKopuk)
        {
            sonrakiKopuk = Time.time + 0.12f;
            oyun.Kopuk(p - transform.forward * 3.2f + transform.right * Random.Range(-1f, 1f));
        }
    }

    void AtesKontrol(OyunYoneticisi oyun)
    {
        if (Time.time < sonrakiAtes) return;
        var k = oyun.SavasanKoruyucu();
        if (k == null || !k.Hazir) return;
        Vector3 yatay = k.transform.position - transform.position; yatay.y = 0;
        if (yatay.magnitude > menzil) return;
        sonrakiAtes = Time.time + atesAraligi;
        // Hareketli hedefin önüne, gövdesinin ortasına nişan al.
        Vector3 hedef = k.transform.position + Vector3.up * 7f + k.Surat * (yatay.magnitude / gulleHizi);
        oyun.GulleAt(namlu.position, (hedef - namlu.position).normalized * gulleHizi, false);
        oyun.ses.Cal(Ses.Tur.Top);
    }

    /// <summary>Koruyucunun güllesi gemiyi batırmaz, yalnız sarsar ve yavaşlatır.</summary>
    public void Sarsil()
    {
        Hiz *= 0.4f;
        OyunYoneticisi.Ornek.kamera.Sars(0.8f);
        OyunYoneticisi.Ornek.ses.Cal(Ses.Tur.Isabet);
    }

    public void Isinla(Vector3 konum, Vector3 yon)
    {
        konum.y = 0; yon.y = 0;
        transform.SetPositionAndRotation(konum, Quaternion.LookRotation(yon));
        Hiz = 0; yatis = 0;
    }

    /// <summary>Ziyaretçinin adını yelkene yazar; boşluklardan satıra böler ve yelkene sığdırır.</summary>
    public void YelkeneYaz(string ad)
    {
        // Büyük harf elle: tarayıcıda Türkçe kültür verisi bulunmayabilir.
        string[] satirlar = ad.Trim().Replace('i', 'İ').Replace('ı', 'I').ToUpperInvariant().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
        int uzun = 1;
        foreach (var s in satirlar) uzun = Mathf.Max(uzun, s.Length);
        yelkenYazisi.text = string.Join("\n", satirlar);
        yelkenYazisi.characterSize = Mathf.Min(0.8f / uzun, 0.13f, 0.3f / Mathf.Max(1, satirlar.Length));
    }

    void Yuz()
    {
        Vector3 p = transform.position, f = transform.forward, r = transform.right;
        float on = Deniz.Yukseklik(p.x + f.x * 3, p.z + f.z * 3), arka = Deniz.Yukseklik(p.x - f.x * 3, p.z - f.z * 3);
        float sag = Deniz.Yukseklik(p.x + r.x * 1.5f, p.z + r.z * 1.5f), sol = Deniz.Yukseklik(p.x - r.x * 1.5f, p.z - r.z * 1.5f);
        govde.localPosition = new Vector3(0, (on + arka) * 0.5f, 0);
        float egim = Mathf.Atan2(arka - on, 6) * Mathf.Rad2Deg - Mathf.Max(0, Hiz) * 0.15f;
        govde.localRotation = Quaternion.Euler(egim, 0, Mathf.Atan2(sag - sol, 3) * Mathf.Rad2Deg + yatis);
    }

    void PusulayiCevir(OyunYoneticisi oyun, bool kumanda)
    {
        Ada hedef = kumanda ? oyun.SiradakiAda() : null;
        pusula.gameObject.SetActive(hedef != null);
        if (hedef == null) return;
        Vector3 yon = hedef.transform.position - transform.position; yon.y = 0;
        pusula.position = transform.position + yon.normalized * 6.5f + Vector3.up * 1.4f;
        pusula.rotation = Quaternion.LookRotation(yon);
    }
}
