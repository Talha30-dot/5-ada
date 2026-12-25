using UnityEngine;

public class Gulle : MonoBehaviour
{
    [HideInInspector] public Vector3 surat;
    [HideInInspector] public bool dusman;
    float omur;

    void Update()
    {
        var oyun = OyunYoneticisi.Ornek;
        if (oyun.Durum != OyunDurumu.Deniz) { Destroy(gameObject); return; }
        omur += Time.deltaTime;
        transform.position += surat * Time.deltaTime;
        Vector3 p = transform.position;

        if (dusman)
        {
            if (Yakin(p, oyun.gemi.transform.position, 2.6f))
            {
                oyun.Patlat(p, 6);
                oyun.gemi.Sarsil();
                Destroy(gameObject);
                return;
            }
        }
        else
            foreach (var ada in oyun.adalar)
                if (ada.koruyucu.Yasiyor && ada.koruyucu.Hazir && Yakin(p, ada.koruyucu.transform.position, 7f)) { ada.koruyucu.HasarAl(p); Destroy(gameObject); return; }

        if (p.y < -0.5f || omur > (dusman ? 4f : 1.6f)) { oyun.Kopuk(p); Destroy(gameObject); }
    }

    static bool Yakin(Vector3 a, Vector3 b, float r)
    {
        float x = a.x - b.x, z = a.z - b.z;
        return x * x + z * z < r * r;
    }
}
