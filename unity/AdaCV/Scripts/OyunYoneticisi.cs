using UnityEngine;
using UnityEngine.SceneManagement;

public enum OyunDurumu { Baslangic, Deniz, Ada, Bitis }

/// <summary>Oyunun durumunu tek yerden yönetir.</summary>
[DefaultExecutionOrder(-100)]
public class OyunYoneticisi : MonoBehaviour
{
    public static OyunYoneticisi Ornek { get; private set; }

    public Gemi gemi;
    public Ada[] adalar;
    public KameraTakip kamera;
    public Arayuz arayuz;
    public Ses ses;
    [Header("Kalıplar (sahnede kapalı durur)")]
    public Gulle gulleKalibi;
    public Gulle dusmanGulleKalibi;
    public Parca parcaKalibi;
    public Parca kopukKalibi;

    public OyunDurumu Durum { get; private set; } = OyunDurumu.Baslangic;
    public Ada AktifAda { get; private set; }
    public Istasyon UzerindekiIstasyon { get; private set; }
    public Esya UzerindekiEsya { get; private set; }
    public bool Atlayarak { get; private set; }
    public bool OyunBasladi { get; private set; }
    /// <summary>Şu an denizden yükselen ada; varsa kamera ona bakar, dümen bekler.</summary>
    public Ada YukselenAda { get; set; }
    bool bitisGosterildi;

    void Awake() { Ornek = this; }
    void Start() { arayuz.DurumDegisti(); }

    void Update()
    {
        if (Durum == OyunDurumu.Deniz) IskeleKontrol();
        if (Durum == OyunDurumu.Ada) TabelaKontrol();
        else { UzerindekiIstasyon = null; UzerindekiEsya = null; }
    }

    void Gec(OyunDurumu yeni) { Durum = yeni; arayuz.DurumDegisti(); }

    // ---- Oyun akışı ----
    public void DenizeAcil()
    {
        OyunBasladi = true;
        AktifAda = null;
        Gec(OyunDurumu.Deniz);
    }

    void IskeleKontrol()
    {
        foreach (var ada in adalar)
        {
            if (ada.Kilitli) continue;
            Vector3 f = gemi.transform.position - ada.iskeleNoktasi.position; f.y = 0;
            if (f.magnitude < 6f) { AdayaCik(ada, false); return; }
        }
    }

    /// <summary>atlayarak: oyunu oynamadan, listeden açıldı.</summary>
    public void AdayaCik(Ada ada, bool atlayarak)
    {
        AktifAda = ada;
        ada.Gezildi = true;
        Atlayarak = atlayarak;
        if (!atlayarak)
        {
            ada.Kesfedildi = true;
            gemi.Isinla(ada.transform.TransformPoint(new Vector3(11, 0, 17)), ada.transform.TransformDirection(new Vector3(-0.8f, 0, 1)));
            ses.Cal(Ses.Tur.YolAcildi);
        }
        Gec(OyunDurumu.Ada);
    }

    public void AdadanAyril()
    {
        Ada ada = AktifAda;
        bool listeden = Atlayarak;
        AktifAda = null;
        Atlayarak = false;
        if (!listeden) gemi.Isinla(ada.transform.TransformPoint(new Vector3(0, 0, 32)), ada.transform.forward);
        // Belge, dört CV'ye de bakan herkese çıkar; oyunu oynamadan listeden gezene de.
        if (!bitisGosterildi && System.Array.TrueForAll(adalar, a => a.Gezildi))
        {
            bitisGosterildi = true;
            ses.Cal(Ses.Tur.YolAcildi);
            Gec(OyunDurumu.Bitis);
            return;
        }
        Gec(!listeden || OyunBasladi ? OyunDurumu.Deniz : OyunDurumu.Baslangic);
        if (listeden) arayuz.CvListesiAc();
    }

    public void BastanBasla() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }

    public Ada SiradakiAda()
    {
        Ada en = null; float m = float.MaxValue;
        foreach (var a in adalar)
        {
            if (a.Kesfedildi) continue;
            float d = (a.transform.position - gemi.transform.position).sqrMagnitude;
            if (d < m) { m = d; en = a; }
        }
        return en;
    }

    /// <summary>Uyanmış ve gemiye en yakın koruyucu; yoksa null.</summary>
    public Koruyucu SavasanKoruyucu()
    {
        Koruyucu en = null; float m = 60f;
        foreach (var a in adalar)
        {
            if (!a.koruyucu.Yasiyor || !a.koruyucu.Uyanik) continue;
            Vector3 f = a.koruyucu.transform.position - gemi.transform.position; f.y = 0;
            if (f.magnitude < m) { m = f.magnitude; en = a.koruyucu; }
        }
        return en;
    }

    // ---- Ada üzerindeki tabelalar ve kişisel eşyalar ----
    void TabelaKontrol()
    {
        UzerindekiIstasyon = null;
        var oncekiEsya = UzerindekiEsya;
        UzerindekiEsya = null;
        if (!arayuz.AyrintiAcik && !arayuz.FareArayuzde
            && Physics.Raycast(kamera.Kamera.ScreenPointToRay(Girdi.FareKonumu), out RaycastHit h, 200f))
        {
            var i = h.collider.GetComponentInParent<Istasyon>();
            if (i != null && i.ada == AktifAda) UzerindekiIstasyon = i;
            var e = h.collider.GetComponentInParent<Esya>();
            if (e != null && e.ada == AktifAda) UzerindekiEsya = e;
        }
        if (UzerindekiEsya != null)
        {
            if (UzerindekiEsya != oncekiEsya) ses.Cal(Ses.Tur.Tik);
            arayuz.OzetGoster(UzerindekiEsya.Veri.ad, UzerindekiEsya.Veri.cumle);
            return;
        }
        arayuz.OzetGoster(UzerindekiIstasyon != null ? UzerindekiIstasyon.Bolum : null);
        if (UzerindekiIstasyon != null && Girdi.FareTiklandi)
        {
            ses.Cal(Ses.Tur.Tik);
            arayuz.AyrintiAc(UzerindekiIstasyon.Bolum);
        }
    }

    // ---- Gülle ve efektler ----
    public void GulleAt(Vector3 konum, Vector3 surat, bool dusman)
    {
        var g = Instantiate(dusman ? dusmanGulleKalibi : gulleKalibi, konum, Quaternion.identity);
        g.surat = surat;
        g.dusman = dusman;
        g.gameObject.SetActive(true);
    }

    public void Patlat(Vector3 konum, int adet, float boy = 1)
    {
        for (int i = 0; i < adet; i++)
        {
            var p = Instantiate(parcaKalibi, konum, Random.rotation);
            p.surat = (Random.insideUnitSphere * 7f + Vector3.up * 5f) * Mathf.Sqrt(boy);
            p.transform.localScale *= Random.Range(0.6f, 1.4f) * boy;
            p.gameObject.SetActive(true);
        }
    }

    /// <summary>Suyu fışkırtır.</summary>
    public void Sicrat(Vector3 konum, float yaricap, int adet)
    {
        for (int i = 0; i < adet; i++)
        {
            Vector2 y = Random.insideUnitCircle;
            Vector3 k = konum + new Vector3(y.x, 0, y.y) * yaricap;
            k.y = Deniz.Yukseklik(k.x, k.z);
            var p = Instantiate(kopukKalibi, k, Random.rotation);
            p.surat = new Vector3(y.x * 7f, Random.Range(9f, 19f), y.y * 7f);
            p.omur = Random.Range(1.1f, 1.8f);
            p.transform.localScale = Vector3.one * Random.Range(0.4f, 1.1f);
            p.gameObject.SetActive(true);
        }
    }

    public void Kopuk(Vector3 konum)
    {
        konum.y = Deniz.Yukseklik(konum.x, konum.z) + 0.05f;
        var p = Instantiate(kopukKalibi, konum, Quaternion.Euler(0, Random.value * 360, 0));
        p.yercekimi = 0;
        p.omur = 1.5f;
        p.transform.localScale *= Random.Range(0.7f, 1.3f);
        p.gameObject.SetActive(true);
    }
}
