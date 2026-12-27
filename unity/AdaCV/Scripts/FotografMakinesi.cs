using UnityEngine;

/// <summary>Arada bir, ve üzerine gelinince hemen, flaş patlatıp altından fotoğraf çıkaran makine.</summary>
public class FotografMakinesi : MonoBehaviour
{
    public Transform flas;
    [Tooltip("Makineden aşağı kayan fotoğraf")]
    public Transform fotograf;
    public float kayma = 1.25f;
    public float aralik = 6f;
    const float FlasSuresi = 0.35f;

    Esya esya;
    bool uzerinde;
    float sure;
    Vector3 yuva;

    void Awake()
    {
        esya = GetComponentInParent<Esya>();
        yuva = fotograf.localPosition;
        sure = aralik - 1.5f;
        Ciz();
    }

    void Update()
    {
        bool simdi = esya != null && OyunYoneticisi.Ornek.UzerindekiEsya == esya;
        sure += Time.deltaTime;
        if (sure >= aralik || (simdi && !uzerinde && sure > 1.5f)) sure = 0;
        uzerinde = simdi;
        Ciz();
    }

    void Ciz()
    {
        float f = sure < FlasSuresi ? Mathf.Sin(sure / FlasSuresi * Mathf.PI) : 0;
        flas.gameObject.SetActive(f > 0.01f);
        flas.localScale = Vector3.one * f;
        // Fotoğraf flaştan sonra çıkar, bir sonraki çekimden hemen önce geri çekilir
        float k = Mathf.SmoothStep(0, 1, (sure - 0.4f) / 1.1f) * Mathf.Clamp01((aralik - sure) / 0.3f);
        fotograf.gameObject.SetActive(k > 0.01f);
        fotograf.localPosition = yuva + Vector3.down * (kayma * k);
    }
}
