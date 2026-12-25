using UnityEngine;

/// <summary>Ses efektleri kodla üretilir; dışarıdan ses dosyası gerekmez.</summary>
[RequireComponent(typeof(AudioSource))]
public class Ses : MonoBehaviour
{
    public enum Tur { Top, Isabet, Batma, YolAcildi, Tik, Kukreme, Gurleme }
    const int Hz = 22050;
    AudioSource kaynak;
    AudioClip[] klipler;

    void Awake()
    {
        kaynak = GetComponent<AudioSource>();
        klipler = new[]
        {
            Uret("Top", 0.35f, (t, g) => (Mathf.Sin(2 * Mathf.PI * (110 - 170 * t) * t) * 0.7f + g * 0.35f) * Mathf.Exp(-11 * t)),
            Uret("Isabet", 0.22f, (t, g) => (g * 0.6f + Mathf.Sin(2 * Mathf.PI * 240 * t) * 0.3f) * Mathf.Exp(-18 * t)),
            Uret("Batma", 0.9f, (t, g) => (Mathf.Sin(2 * Mathf.PI * (260 - 120 * t) * t) * 0.4f + g * 0.2f) * Mathf.Exp(-3.5f * t)),
            Uret("YolAcildi", 1f, (t, g) => Nota(t, 0, 523) + Nota(t, 0.13f, 659) + Nota(t, 0.26f, 784) + Nota(t, 0.39f, 1047)),
            Uret("Tik", 0.09f, (t, g) => Mathf.Sin(2 * Mathf.PI * 700 * t) * 0.35f * Mathf.Exp(-40 * t)),
            Uret("Kukreme", 1.6f, (t, g) => Mathf.Sin(2 * Mathf.PI * (75 - 14 * t) * t + 5 * Mathf.Sin(2 * Mathf.PI * 23 * t)) * 0.8f * Mathf.Min(1, 6 * t) * Mathf.Exp(-1.6f * t) + g * 0.12f * Mathf.Exp(-3 * t)),
            Uret("Gurleme", 3.4f, (t, g) => (Mathf.Sin(2 * Mathf.PI * 46 * t + 3 * Mathf.Sin(2 * Mathf.PI * 7 * t)) * 0.5f + g * 0.1f) * Mathf.Sin(Mathf.PI * t / 3.4f)),
        };
    }

    static float Nota(float t, float bas, float f) => t < bas ? 0 : Mathf.Sin(2 * Mathf.PI * f * (t - bas)) * 0.22f * Mathf.Exp(-5 * (t - bas));

    static AudioClip Uret(string ad, float sure, System.Func<float, float, float> f)
    {
        var veri = new float[(int)(sure * Hz)];
        var r = new System.Random(7);
        for (int i = 0; i < veri.Length; i++) veri[i] = Mathf.Clamp(f(i / (float)Hz, (float)r.NextDouble() * 2 - 1), -1, 1);
        var klip = AudioClip.Create(ad, veri.Length, 1, Hz, false);
        klip.SetData(veri, 0);
        return klip;
    }

    public void Cal(Tur tur) { kaynak.PlayOneShot(klipler[(int)tur]); }
}
