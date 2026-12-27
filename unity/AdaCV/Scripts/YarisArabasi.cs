using UnityEngine;

/// <summary>Pistin ortasında durur ve arabayı çevresinde döndürür. Arabanın eşyasının üzerine gelinince fren yapar, okunabilsin.</summary>
public class YarisArabasi : MonoBehaviour
{
    [Tooltip("Saniyede kaç derece döner")]
    public float hiz = 48f;
    public Transform[] tekerler;
    Esya esya;
    float anlik;

    void Awake() { esya = GetComponentInParent<Esya>(); }

    void Update()
    {
        bool dur = esya != null && OyunYoneticisi.Ornek.UzerindekiEsya == esya;
        anlik = Mathf.MoveTowards(anlik, dur ? 0 : hiz, (dur ? 160f : 40f) * Time.deltaTime);
        transform.Rotate(0, anlik * Time.deltaTime, 0, Space.Self);
        foreach (var t in tekerler) t.Rotate(anlik * 15f * Time.deltaTime, 0, 0, Space.Self);
    }
}
