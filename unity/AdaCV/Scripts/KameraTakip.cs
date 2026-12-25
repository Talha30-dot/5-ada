using UnityEngine;

/// <summary>Başlangıçta geminin çevresinde döner, denizde arkadan izler, adada tabelalara bakar.</summary>
[RequireComponent(typeof(Camera))]
public class KameraTakip : MonoBehaviour
{
    public float mesafe = 19f;
    public float yukseklik = 11f;
    public Camera Kamera { get; private set; }
    float yon, sarsinti, acilis, savas;
    Vector3 konum, bakis;

    void Awake()
    {
        Kamera = GetComponent<Camera>();
        konum = transform.position;
        bakis = konum + transform.forward * 20;
    }

    public void Sars(float guc) { sarsinti = Mathf.Max(sarsinti, guc); }

    void LateUpdate()
    {
        var oyun = OyunYoneticisi.Ornek;
        float dt = Time.deltaTime;
        Transform g = oyun.gemi.transform;
        Vector3 hedefKonum, hedefBakis;
        float yumusaklik = 2.6f;

        if (oyun.Durum == OyunDurumu.Ada && oyun.AktifAda != null)
        {
            Transform a = oyun.AktifAda.transform;
            hedefKonum = a.TransformPoint(new Vector3(Mathf.Sin(Time.time * 0.25f) * 2.2f, 12.5f, 29f));
            hedefBakis = a.TransformPoint(new Vector3(0, 3.6f, 0));
        }
        else if (oyun.Durum == OyunDurumu.Deniz && oyun.YukselenAda != null)
        {
            // Ada yükselirken: önden, tabelaları gösteren ağır bir çekim
            Transform a = oyun.YukselenAda.transform;
            hedefKonum = a.TransformPoint(new Vector3(14f, 17f, 42f));
            hedefBakis = a.TransformPoint(new Vector3(0, 4.5f, 0));
            yumusaklik = 1.7f;
            yon = g.eulerAngles.y;
        }
        else if (oyun.Durum == OyunDurumu.Deniz)
        {
            // Devle karşılaşınca kamera geri çekilip yukarı bakar.
            savas = Mathf.MoveTowards(savas, oyun.SavasanKoruyucu() != null ? 1 : 0, 0.9f * dt);
            float s = Mathf.SmoothStep(0, 1, savas);
            yon = Mathf.LerpAngle(yon, g.eulerAngles.y, 1 - Mathf.Exp(-2.8f * dt));
            Vector3 ileri = Quaternion.Euler(0, yon, 0) * Vector3.forward;
            hedefKonum = g.position - ileri * (mesafe + 6f * s) + Vector3.up * yukseklik;
            hedefBakis = g.position + ileri * 9f + Vector3.up * (1.5f + 4f * s);
            yumusaklik = 7f;
        }
        else
        {
            acilis += dt * 5f;
            Vector3 ileri = Quaternion.Euler(0, acilis - 20f, 0) * Vector3.forward;
            hedefKonum = g.position - ileri * 24f + Vector3.up * 9f;
            hedefBakis = g.position + ileri * 10f + Vector3.up * 4f;
        }

        float k = 1 - Mathf.Exp(-yumusaklik * dt);
        konum = Vector3.Lerp(konum, hedefKonum, k);
        bakis = Vector3.Lerp(bakis, hedefBakis, k);
        sarsinti = Mathf.MoveTowards(sarsinti, 0, 1.8f * dt);
        transform.position = konum + Random.insideUnitSphere * sarsinti * 0.5f;
        transform.rotation = Quaternion.LookRotation(bakis - konum);
    }
}
