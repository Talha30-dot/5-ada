using System.Collections;
using UnityEngine;

/// <summary>Bir kişinin adası. Koruyucu yenilene kadar denizin altındadır ve yerini sis gösterir; sonra yükselir.</summary>
public class Ada : MonoBehaviour
{
    public KisiVerisi veri;
    public Koruyucu koruyucu;
    [Tooltip("Yükselen her şey: zemin, iskele, süsler, tabelalar")]
    public Transform kara;
    public Transform sis;
    public Istasyon[] tabelalar;
    public Transform iskeleNoktasi;
    public GameObject iskeleIsareti;
    public Transform isim;

    const float Derinlik = 13f;
    float yukselme;   // 0 denizin altında, 1 yerinde
    Vector3[] bulutBoyu;

    public bool Kilitli { get; private set; } = true;
    public bool Kesfedildi { get; set; }   // gemiyle yanaşıldı
    public bool Gezildi { get; set; }      // gemiyle ya da listeden CV'sine bakıldı
    public float EngelYaricapi => Kilitli ? 23.5f : 16.5f;
    /// <summary>Şu an bu adanın CV'sine bakılıyor. Listeden açılan ada, denizde henüz yükselmemiş olsa da görünür.</summary>
    public bool Aktif => OyunYoneticisi.Ornek.Durum == OyunDurumu.Ada && OyunYoneticisi.Ornek.AktifAda == this;

    /// <summary>0-1 arasını hedefi biraz aşıp geri oturan harekete çevirir.</summary>
    public static float Yayli(float t) { t = Mathf.Clamp01(t) - 1; return 1 + 2.7f * t * t * t + 1.7f * t * t; }

    void Awake()
    {
        kara.gameObject.SetActive(false);
        sis.gameObject.SetActive(true);
        bulutBoyu = new Vector3[sis.childCount];
        for (int i = 0; i < bulutBoyu.Length; i++) bulutBoyu[i] = sis.GetChild(i).localScale;
    }

    void Update()
    {
        var oyun = OyunYoneticisi.Ornek;
        bool aktif = Aktif, adada = oyun.Durum == OyunDurumu.Ada;
        Goster(kara.gameObject, aktif || yukselme > 0);
        kara.localPosition = Vector3.down * (aktif ? 0 : Derinlik * (1 - yukselme));
        Goster(sis.gameObject, !aktif && yukselme < 1);
        sis.Rotate(0, 5 * Time.deltaTime, 0);
        // İsim yazısı her şeyin üstüne çizilir; savaşta devin önünü kapatmasın.
        Goster(isim.gameObject, !adada && !(koruyucu.Uyanik && koruyucu.Yasiyor));
        isim.rotation = Quaternion.LookRotation(isim.position - oyun.kamera.transform.position);
        Goster(iskeleIsareti, !Kilitli && !adada);
    }

    static void Goster(GameObject g, bool acik) { if (g.activeSelf != acik) g.SetActive(acik); }

    public void Yuksel() { StartCoroutine(YukselmeAkisi()); }

    IEnumerator YukselmeAkisi()
    {
        var oyun = OyunYoneticisi.Ornek;
        oyun.YukselenAda = this;
        oyun.ses.Cal(Ses.Tur.Gurleme);
        const float sure = 3.4f;
        float sonraki = 0;
        for (float t = 0; t < sure; t += Time.deltaTime)
        {
            float k = t / sure;
            yukselme = Mathf.Max(0.001f, 1 - (1 - k) * (1 - k));
            SisiDagit(Mathf.Clamp01(k * 2.2f));
            Deniz.Kabar(transform.position, 3f * (1 - k) * (1 - k), 20f);
            oyun.kamera.Sars(0.28f * (1 - k));
            if (t > sonraki)
            {
                sonraki += 0.16f;
                float a = Random.value * 2 * Mathf.PI;
                oyun.Sicrat(transform.position + new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * 16f, 2f, 6);
            }
            yield return null;
        }
        yukselme = 1;
        Deniz.Kabar(Vector3.zero, 0, 1);
        oyun.arayuz.Duyur(veri.ad + " Adası yükseldi!", "Işıklı iskeleye yanaş");
        oyun.ses.Cal(Ses.Tur.YolAcildi);
        foreach (var tabela in tabelalar)
        {
            oyun.ses.Cal(Ses.Tur.Tik);
            for (float t = 0; t < 0.24f; t += Time.deltaTime) { tabela.Acilis = Yayli(t / 0.24f); yield return null; }
            tabela.Acilis = 1;
        }
        yield return new WaitForSeconds(0.7f);
        Kilitli = false;
        oyun.YukselenAda = null;
        oyun.arayuz.AdalariGoster();
    }

    void SisiDagit(float k)
    {
        sis.localScale = Vector3.one * (1 + k * 0.5f);
        for (int i = 0; i < bulutBoyu.Length; i++) sis.GetChild(i).localScale = bulutBoyu[i] * (1 - k);
    }
}
