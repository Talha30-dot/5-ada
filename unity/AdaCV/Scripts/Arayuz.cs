using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Bütün ekranlar: başlangıç, deniz göstergeleri, ada, CV ayrıntısı, liste ve bitiş.</summary>
public class Arayuz : MonoBehaviour
{
    [Header("Ekranlar")]
    public GameObject baslangicEkrani;
    public GameObject denizEkrani;
    public GameObject adaEkrani;
    public GameObject listeEkrani;
    public GameObject bitisEkrani;
    public GameObject ayrintiEkrani;
    [Header("Başlangıç")]
    public InputField adGirisi;
    public Button denizeAcilDugmesi;
    public Button atlaDugmesi;
    [Header("Deniz")]
    public Text[] adaSatirlari;
    public Image[] adaNoktalari;
    public Button denizListeDugmesi;
    public CanvasGroup duyuru;
    public Text duyuruBaslik;
    public Text duyuruAlt;
    public CanvasGroup ipucuKutusu;
    public Text ipucuYazi;
    [Header("Ada")]
    public Text adaBaslik;
    public Text adaUnvan;
    public Image adaSerit;
    public Button ayrilDugmesi;
    public Text ayrilYazi;
    public GameObject ozetKutusu;
    public Text ozetBaslik;
    public Text ozetYazi;
    [Header("Ayrıntı")]
    public Text ayrintiBaslik;
    public Text ayrintiMetin;
    public ScrollRect ayrintiKaydirma;
    public GameObject fotografAlani;
    public Image fotograf;
    public Text fotografSayac;
    public Button oncekiFoto;
    public Button sonrakiFoto;
    public Button ayrintiKapat;
    [Header("Liste")]
    public Button[] listeDugmeleri;
    public Button listeKapat;
    public Text listeSayac;
    [Header("Kaptanlık Belgesi")]
    public RectTransform belge;
    public Text belgeAd;
    public Text belgeTarih;
    public Button gezmeyeDevam;
    public Button bastanOyna;

    static OyunYoneticisi Oyun => OyunYoneticisi.Ornek;
    public bool AyrintiAcik => ayrintiEkrani.activeSelf;
    public bool FareArayuzde => EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

    List<Sprite> fotolar;
    int foto;
    float duyuruBitis, ipucuBitis, belgeAcilis;

    void Awake()
    {
        Bagla(denizeAcilDugmesi, () => Oyun.DenizeAcil());
        Bagla(atlaDugmesi, CvListesiAc);
        Bagla(denizListeDugmesi, CvListesiAc);
        Bagla(ayrilDugmesi, () => Oyun.AdadanAyril());
        Bagla(oncekiFoto, () => FotoGoster(foto - 1));
        Bagla(sonrakiFoto, () => FotoGoster(foto + 1));
        Bagla(ayrintiKapat, () => ayrintiEkrani.SetActive(false));
        Bagla(listeKapat, () => { listeEkrani.SetActive(false); DurumDegisti(); });
        Bagla(gezmeyeDevam, () => Oyun.DenizeAcil());
        Bagla(bastanOyna, () => Oyun.BastanBasla());
        for (int i = 0; i < listeDugmeleri.Length; i++)
        {
            int n = i;
            Bagla(listeDugmeleri[i], () => Oyun.AdayaCik(Oyun.adalar[n], true));
        }
        adGirisi.onValueChanged.AddListener(ad => Oyun.gemi.YelkeneYaz(ad));   // yazarken yelkende görünür
        adGirisi.onSubmit.AddListener(_ => Oyun.DenizeAcil());
        duyuru.alpha = 0;
        ipucuKutusu.alpha = 0;
    }

    void Start() { adGirisi.ActivateInputField(); }

    void Bagla(Button d, System.Action is_)
    {
        d.onClick.AddListener(() =>
        {
            EventSystem.current.SetSelectedGameObject(null);   // yoksa boşluk tuşu aynı düğmeye yeniden basar
            Oyun.ses.Cal(Ses.Tur.Tik);
            is_();
        });
    }

    void Update()
    {
        duyuru.alpha = Mathf.MoveTowards(duyuru.alpha, Time.time < duyuruBitis ? 1 : 0, 3 * Time.deltaTime);
        ipucuKutusu.alpha = Mathf.MoveTowards(ipucuKutusu.alpha, Time.time < ipucuBitis ? 1 : 0, 4 * Time.deltaTime);
        belgeAcilis = Mathf.MoveTowards(belgeAcilis, bitisEkrani.activeSelf ? 1 : 0, 1.8f * Time.deltaTime);
        belge.localScale = Vector3.one * Ada.Yayli(belgeAcilis);
        if (Girdi.Kapat && AyrintiAcik) ayrintiEkrani.SetActive(false);
    }

    public void DurumDegisti()
    {
        var d = Oyun.Durum;
        Time.timeScale = 1;
        baslangicEkrani.SetActive(d == OyunDurumu.Baslangic);
        denizEkrani.SetActive(d == OyunDurumu.Deniz);
        adaEkrani.SetActive(d == OyunDurumu.Ada);
        bitisEkrani.SetActive(d == OyunDurumu.Bitis);
        ayrintiEkrani.SetActive(false);
        listeEkrani.SetActive(false);
        ozetKutusu.SetActive(false);
        if (d == OyunDurumu.Deniz)
        {
            AdalariGoster();
            if (!System.Array.Exists(Oyun.adalar, a => a.Kesfedildi)) Ipucu("Sarı oku izle, sisin içindeki adaya yaklaş.", 6);
        }
        if (d == OyunDurumu.Ada)
        {
            var v = Oyun.AktifAda.veri;
            adaBaslik.text = v.ad + " Adası";
            adaUnvan.text = v.unvan;
            adaSerit.color = v.renk;
            ayrilYazi.text = Oyun.Atlayarak ? "Listeye dön" : "Denize dön";
        }
        if (d == OyunDurumu.Bitis)
        {
            string ad = adGirisi.text.Trim();
            belgeAd.text = ad == "" ? "Misafir Kaptan" : ad;
            belgeTarih.text = System.DateTime.Now.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
        }
    }

    // ---- Deniz ----
    public void AdalariGoster()
    {
        for (int i = 0; i < adaSatirlari.Length; i++)
        {
            var a = Oyun.adalar[i];
            string durum = a.Kesfedildi ? "keşfedildi" : a.koruyucu.Yasiyor ? "sisin içinde" : a.Kilitli ? "yükseliyor" : "yol açık";
            adaSatirlari[i].text = a.veri.ad + "  ·  " + durum;
            adaNoktalari[i].color = a.veri.renk;
        }
    }

    public void Duyur(string baslik, string alt, float sure = 3f)
    {
        duyuruBaslik.text = baslik;
        duyuruAlt.text = alt;
        duyuruBitis = Time.time + sure;
    }

    public void Ipucu(string yazi, float sure = 1.5f)
    {
        if (Time.time < ipucuBitis && sure < 2) return;
        ipucuYazi.text = yazi;
        ipucuBitis = Time.time + sure;
    }

    // ---- Ada ----
    public void OzetGoster(CvBolumu b)
    {
        if (b == null) ozetKutusu.SetActive(false);
        else OzetGoster(b.baslik, b.ozet);
    }

    public void OzetGoster(string baslik, string yazi)
    {
        ozetKutusu.SetActive(true);
        ozetBaslik.text = baslik;
        ozetYazi.text = yazi;
    }

    public void AyrintiAc(CvBolumu b)
    {
        ozetKutusu.SetActive(false);
        ayrintiEkrani.SetActive(true);
        ayrintiBaslik.text = b.baslik;
        ayrintiMetin.text = b.metin;
        fotolar = b.fotograflar.FindAll(s => s != null);
        bool fotoVar = fotolar.Count > 0;
        fotografAlani.SetActive(fotoVar);
        var r = (RectTransform)ayrintiKaydirma.transform;
        r.offsetMin = new Vector2(fotoVar ? 620 : 60, r.offsetMin.y);
        if (fotoVar) FotoGoster(0);
        Canvas.ForceUpdateCanvases();
        ayrintiKaydirma.verticalNormalizedPosition = 1;
    }

    void FotoGoster(int i)
    {
        foto = (i + fotolar.Count) % fotolar.Count;
        fotograf.sprite = fotolar[foto];
        fotografSayac.text = (foto + 1) + " / " + fotolar.Count;
        oncekiFoto.gameObject.SetActive(fotolar.Count > 1);
        sonrakiFoto.gameObject.SetActive(fotolar.Count > 1);
    }

    public void CvListesiAc()
    {
        baslangicEkrani.SetActive(false);
        listeEkrani.SetActive(true);
        int n = 0;
        foreach (var a in Oyun.adalar) if (a.Gezildi) n++;
        listeSayac.text = n < Oyun.adalar.Length ? "Hepsini gezene bir sürprizimiz var: " + n + " / " + Oyun.adalar.Length : "";
        if (Oyun.Durum == OyunDurumu.Deniz) Time.timeScale = 0;   // liste açıkken koruyucular ateş etmesin
    }
}
