using UnityEngine;

/// <summary>Adadaki CV tabelası. Üzerine gelince özet, tıklayınca ayrıntı açılır.</summary>
public class Istasyon : MonoBehaviour
{
    public Ada ada;
    public int bolum;
    public GameObject yazi;
    public Transform ikon;
    float vurgu;

    /// <summary>Ada yükselince tabela 0'dan 1'e büyüyerek açılır.</summary>
    public float Acilis { get; set; }
    public CvBolumu Bolum => ada.veri.bolumler[bolum];

    void Update()
    {
        bool secili = OyunYoneticisi.Ornek.UzerindekiIstasyon == this;
        vurgu = Mathf.MoveTowards(vurgu, secili ? 1 : 0, 6 * Time.deltaTime);
        transform.localScale = Vector3.one * (ada.Aktif ? 1 : Acilis) * (1 + 0.16f * vurgu);
        ikon.Rotate(0, (40 + 160 * vurgu) * Time.deltaTime, 0);
        // 3D yazı her şeyin üstüne çizilir; uzaktan karmaşa olmasın diye yalnız adadayken görünür.
        if (yazi.activeSelf != ada.Aktif) yazi.SetActive(ada.Aktif);
    }
}
