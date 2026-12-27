using UnityEngine;

/// <summary>Tuvali fırça darbeleriyle kendi kendine boyar; resim bitince biraz bekler, tuvali silip baştan başlar.</summary>
public class TuvalBoyama : MonoBehaviour
{
    [Tooltip("Ucu kendi sıfır noktasında olan fırça")]
    public Transform firca;
    public Renderer fircaUcu;
    [Tooltip("Boyanma sırasıyla darbeler. Her biri kendi +X yönünde uzar.")]
    public Transform[] darbeler;
    public float[] boylar;
    public float hiz = 5.5f;
    public float bekleme = 7f;
    const float GecisSuresi = 0.3f, SilmeSuresi = 0.6f;

    Vector3 dinlenme, onceki;
    int sira;
    float gecis, boya, bitis;

    void Awake()
    {
        dinlenme = onceki = firca.localPosition;
        foreach (var d in darbeler) Uzat(d, 0);
    }

    static void Uzat(Transform d, float k)
    {
        d.gameObject.SetActive(k > 0);
        if (k > 0) d.localScale = new Vector3(k, 1, 1);
    }

    Vector3 Uc(float k) => darbeler[sira].localPosition + darbeler[sira].localRotation * Vector3.right * (boylar[sira] * k);

    void Git(Vector3 hedef)
    {
        float s = Mathf.SmoothStep(0, 1, gecis);
        firca.localPosition = Vector3.Lerp(onceki, hedef, s) + Vector3.forward * (0.4f * Mathf.Sin(s * Mathf.PI));
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (sira < darbeler.Length)
        {
            if (gecis < 1)
            {
                gecis = Mathf.Min(1, gecis + dt / GecisSuresi);
                Git(Uc(0));
                if (gecis >= 1) fircaUcu.sharedMaterial = darbeler[sira].GetComponentInChildren<Renderer>(true).sharedMaterial;
                return;
            }
            boya = Mathf.Min(1, boya + dt * hiz / boylar[sira]);
            Uzat(darbeler[sira], boya);
            firca.localPosition = Uc(boya);
            if (boya < 1) return;
            onceki = firca.localPosition;
            sira++;
            boya = gecis = 0;
            return;
        }
        // Resim bitti: fırça kenara çekilir, sonra tuval silinir
        gecis = Mathf.Min(1, gecis + dt / 0.6f);
        Git(dinlenme);
        bitis += dt;
        float kalan = 1 - (bitis - bekleme) / SilmeSuresi;
        if (kalan >= 1) return;
        foreach (var d in darbeler) Uzat(d, kalan);
        if (kalan > 0) return;
        onceki = dinlenme;
        sira = 0;
        gecis = bitis = 0;
    }
}
