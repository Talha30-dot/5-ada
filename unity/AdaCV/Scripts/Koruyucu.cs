using System.Collections;
using UnityEngine;

/// <summary>Adayı koruyan dev. Gemi yaklaşınca denizden çıkar, üç isabette batar ve ada yükselir.</summary>
public class Koruyucu : MonoBehaviour
{
    public Ada ada;
    public int azamiCan = 3;
    public float boy = 3.8f;
    public float govdeYaricapi = 11f;
    public float hiz = 7f;
    public float yorunge = 30f;
    public float gorusMesafesi = 58f;
    public float gulleHizi = 15f;
    public Transform govde;
    public Transform canCubugu;
    public Transform canDolgu;
    [Tooltip("Sallanan parçalar: kol, kuyruk, kıskaç")]
    public Transform[] oynayan;

    const float Derinlik = 23f;
    public bool Yasiyor { get; private set; } = true;
    public bool Uyanik { get; private set; }   // denizden çıkmaya başladı
    public bool Hazir { get; private set; }    // tamamen çıktı, savaş başladı
    public Vector3 Surat { get; private set; }

    int can;
    float aci, dalis = Derinlik, sonrakiAtis, vurulma;
    Quaternion[] ilkAci;

    void Awake()
    {
        can = azamiCan;
        ilkAci = new Quaternion[oynayan.Length];
        for (int i = 0; i < oynayan.Length; i++) ilkAci[i] = oynayan[i].localRotation;
        canCubugu.gameObject.SetActive(false);
        govde.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!Yasiyor) return;
        var oyun = OyunYoneticisi.Ornek;
        // CV listesinden açılan adada tabelaların önünü kapatmasın.
        bool gorunur = Uyanik && !ada.Aktif;
        if (govde.gameObject.activeSelf != gorunur) govde.gameObject.SetActive(gorunur);

        Vector3 merkez = ada.transform.position; merkez.y = 0;
        Vector3 gemiFark = oyun.gemi.transform.position - merkez; gemiFark.y = 0;
        bool savas = oyun.Durum == OyunDurumu.Deniz && gemiFark.magnitude < gorusMesafesi;
        float gemiAcisi = Mathf.Atan2(gemiFark.x, gemiFark.z) * Mathf.Rad2Deg;
        if (!Uyanik)
        {
            if (!savas) return;
            aci = gemiAcisi;
            StartCoroutine(DenizdenCik());
        }

        // Ada ile gemi arasında kalır.
        if (savas) aci = Mathf.MoveTowardsAngle(aci, gemiAcisi + Mathf.Sin(Time.time * 0.8f) * 9f, hiz / yorunge * Mathf.Rad2Deg * Time.deltaTime);
        float r = aci * Mathf.Deg2Rad;
        Vector3 eski = transform.position;
        Vector3 yeni = merkez + new Vector3(Mathf.Sin(r), 0, Mathf.Cos(r)) * yorunge;
        Surat = Hazir && Time.deltaTime > 0 ? new Vector3(yeni.x - eski.x, 0, yeni.z - eski.z) / Time.deltaTime : Vector3.zero;
        yeni.y = Deniz.Yukseklik(yeni.x, yeni.z) - dalis;
        transform.position = yeni;

        Vector3 gemiye = oyun.gemi.transform.position - yeni; gemiye.y = 0;
        Quaternion bak = Quaternion.LookRotation(gemiye);
        transform.rotation = Hazir ? Quaternion.Slerp(transform.rotation, bak, 5 * Time.deltaTime) : bak;

        if (savas && Hazir && oyun.YukselenAda == null && Time.time > sonrakiAtis)
        {
            sonrakiAtis = Time.time + Random.Range(2.4f, 3.4f);
            Vector3 agiz = yeni + Vector3.up * 8f + gemiye.normalized * 6f;
            oyun.GulleAt(agiz, (oyun.gemi.transform.position + Vector3.up - agiz).normalized * gulleHizi, true);
            vurulma = 0.5f;
        }
        Canlandir();
    }

    IEnumerator DenizdenCik()
    {
        Uyanik = true;
        var oyun = OyunYoneticisi.Ornek;
        oyun.ses.Cal(Ses.Tur.Kukreme);
        string soz = ada.veri.devinSozu;
        if (string.IsNullOrWhiteSpace(soz)) oyun.arayuz.Duyur("Adanın koruyucusu uyandı!", "Gemin kendisi ateş eder, sen yalnız sür", 2f);
        else oyun.arayuz.Duyur("Adanın koruyucusu uyandı!", "\"" + soz.Trim() + "\"", 4f);
        // Önce deniz kabarır, sonra dev suyu yararak çıkar.
        for (float t = 0; t < 0.9f; t += Time.deltaTime)
        {
            Deniz.Kabar(transform.position, 7f * Mathf.SmoothStep(0, 1, t / 0.9f), 11f);
            oyun.kamera.Sars(0.35f);
            yield return null;
        }
        oyun.Sicrat(transform.position, 8f, 50);
        oyun.kamera.Sars(1.3f);
        for (float t = 0; t < 1.3f; t += Time.deltaTime)
        {
            dalis = Derinlik * (1 - Ada.Yayli(t / 1.3f));
            Deniz.Kabar(transform.position, 7f * (1 - t / 1.3f), 11f);
            yield return null;
        }
        dalis = 0;
        Deniz.Kabar(Vector3.zero, 0, 1);
        sonrakiAtis = Time.time + 1f;
        Hazir = true;
    }

    void Canlandir()
    {
        for (int i = 0; i < oynayan.Length; i++)
            oynayan[i].localRotation = ilkAci[i] * Quaternion.Euler(Mathf.Sin(Time.time * 2.2f + i * 1.1f) * 14f, 0, Mathf.Cos(Time.time * 1.7f + i) * 8f);
        vurulma = Mathf.MoveTowards(vurulma, 0, 3 * Time.deltaTime);
        govde.localScale = Vector3.one * boy * (1 + 0.16f * vurulma);
        if (canCubugu.gameObject.activeSelf) canCubugu.rotation = OyunYoneticisi.Ornek.kamera.transform.rotation;
    }

    public void HasarAl(Vector3 yer)
    {
        if (!Yasiyor || !Hazir) return;
        can--;
        vurulma = 1;
        canCubugu.gameObject.SetActive(true);
        float oran = (float)can / azamiCan;
        canDolgu.localScale = new Vector3(oran, 1, 1);
        canDolgu.localPosition = new Vector3((oran - 1) * 0.5f, 0, -0.6f);
        OyunYoneticisi.Ornek.Patlat(yer, 14, 2f);
        OyunYoneticisi.Ornek.kamera.Sars(0.3f);
        OyunYoneticisi.Ornek.ses.Cal(Ses.Tur.Isabet);
        if (can <= 0) StartCoroutine(Bat());
    }

    IEnumerator Bat()
    {
        Yasiyor = false;
        var oyun = OyunYoneticisi.Ornek;
        canCubugu.gameObject.SetActive(false);
        oyun.Patlat(transform.position + Vector3.up * 6f, 30, 2.6f);
        oyun.kamera.Sars(1f);
        oyun.ses.Cal(Ses.Tur.Batma);
        oyun.arayuz.AdalariGoster();
        float sonraki = 0;
        for (float t = 0; t < 1.7f; t += Time.deltaTime)
        {
            transform.position += Vector3.down * (4f + 11f * t) * Time.deltaTime;
            govde.Rotate(22 * Time.deltaTime, 0, 30 * Time.deltaTime);
            if (t > sonraki) { sonraki += 0.3f; oyun.Sicrat(transform.position, 6f, 9); }
            yield return null;
        }
        ada.Yuksel();
        gameObject.SetActive(false);
    }
}
