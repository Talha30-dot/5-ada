using UnityEngine;

/// <summary>Kumsaldaki kişisel eşya. Üzerine gelince zıplar ve cümlesini gösterir.</summary>
public class Esya : MonoBehaviour
{
    public Ada ada;
    public int sira;
    public Transform govde;
    float vurgu;

    public KisiselEsya temaEsyasi;
    public KisiselEsya Veri => sira < 0 ? temaEsyasi : ada.veri.esyalar[sira];

    void Update()
    {
        vurgu = Mathf.MoveTowards(vurgu, OyunYoneticisi.Ornek.UzerindekiEsya == this ? 1 : 0, 6 * Time.deltaTime);
        govde.localPosition = Vector3.up * vurgu * (0.25f + 0.25f * Mathf.Abs(Mathf.Sin(Time.time * 5f)));
        govde.localScale = Vector3.one * (1 + 0.15f * vurgu);
    }
}
