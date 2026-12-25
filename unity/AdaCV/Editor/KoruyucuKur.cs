using System.Collections.Generic;
using UnityEngine;
using static Atolye;

public static class KoruyucuKur
{
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    public static Koruyucu Kur(Ada ada)
    {
        var kok = Grup("Koruyucu_" + ada.veri.koruyucu, ada.transform, V(0, 0, 30));
        var k = kok.gameObject.AddComponent<Koruyucu>();
        k.ada = ada;
        k.govde = Grup("Govde", kok);
        var oynayan = new List<Transform>();
        switch (ada.veri.koruyucu)
        {
            case KoruyucuTuru.Ahtapot: Ahtapot(k.govde, oynayan); break;
            case KoruyucuTuru.KopekBaligi: KopekBaligi(k.govde, oynayan); break;
            case KoruyucuTuru.Yengec: Yengec(k.govde, oynayan); break;
            case KoruyucuTuru.Robot: Robot(k.govde, oynayan); break;
            case KoruyucuTuru.Denizanasi: Denizanasi(k.govde, oynayan); break;
        }
        k.govde.localScale = Vector3.one * k.boy;
        k.oynayan = oynayan.ToArray();
        k.canCubugu = Grup("CanCubugu", kok, V(0, 21.5f, 0));
        k.canCubugu.localScale = V(9f, 1f, 0.1f);
        Kutu("Zemin", Koyu, k.canCubugu, Vector3.zero, V(1.06f, 1.3f, 1));
        k.canDolgu = Grup("Dolgu", k.canCubugu, V(0, 0, -0.6f));
        Kutu("Renk", Tehlike, k.canDolgu, Vector3.zero, Vector3.one);
        return k;
    }

    static void Gozler(Transform t, float x, float y, float z, float r)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            Parca("Goz", Kure, Malzeme(Yelken), t, V(x * s, y, z), Vector3.one * r);
            Parca("GozBebegi", Kure, Malzeme(Koyu), t, V(x * s * 0.92f, y, z + r * 0.36f), Vector3.one * r * 0.5f);
            Kutu("Kas", Koyu, t, V(x * s, y + r * 0.55f, z + r * 0.25f), V(r * 1.1f, r * 0.2f, r * 0.3f), V(0, 0, 22 * s));
        }
    }

    static void Ahtapot(Transform t, List<Transform> oynayan)
    {
        Color c = Hex("9A5BC4");
        Parca("Kafa", Donel("AhtapotKafa", 10, 0.03f, new Vector2(1.3f, -0.4f), new Vector2(1.5f, 0.8f), new Vector2(1.9f, 2.4f), new Vector2(1.5f, 3.9f), new Vector2(0, 4.7f)), Malzeme(c), t, Vector3.zero, Vector3.one);
        Gozler(t, 0.75f, 2.1f, 1.55f, 0.95f);
        for (int i = 0; i < 8; i++)
        {
            var kol = Grup("Kol", t, Quaternion.Euler(0, 22.5f + i * 45, 0) * V(0, 0.2f, 1.2f), V(0, 22.5f + i * 45, 0));
            Parca("Alt", Koni, Malzeme(Hex("8449AE")), kol, Vector3.zero, V(1f, 2.6f, 1f), V(75, 0, 0));
            Parca("Uc", Koni, Malzeme(c), kol, V(0, 0.4f, 2f), V(0.55f, 1.6f, 0.55f), V(10, 0, 0));
            oynayan.Add(kol);
        }
    }

    static void KopekBaligi(Transform govde, List<Transform> oynayan)
    {
        var t = Grup("Dik", govde, V(0, 1.4f, 0), V(-32, 0, 0));   // başı sudan dışarı
        Color c = Hex("5F7F95");
        Parca("Govde", Donel("BalikGovde", 8, 0, new Vector2(0.25f, -3.2f), new Vector2(0.95f, -1.2f), new Vector2(1.25f, 0.8f), new Vector2(0.85f, 2.4f), new Vector2(0, 3.6f)), Malzeme(c), t, V(0, 0.8f, 0), Vector3.one, V(90, 0, 0));
        Kutu("Karin", Yelken, t, V(0, 0.15f, 0.9f), V(1.3f, 0.5f, 2.6f));
        Parca("SirtYuzgeci", Koni, Malzeme(Hex("4B687C")), t, V(0, 1.6f, -0.2f), V(0.5f, 2.2f, 2f), V(-20, 0, 0));
        foreach (float s in new[] { -1f, 1f }) Parca("YanYuzgec", Koni, Malzeme(Hex("4B687C")), t, V(1f * s, 0.6f, 0.6f), V(1.2f, 1.9f, 0.3f), V(0, 0, -100 * s));
        var kuyruk = Grup("Kuyruk", t, V(0, 0.8f, -3f));
        Parca("Ust", Koni, Malzeme(Hex("4B687C")), kuyruk, V(0, 0, 0), V(0.35f, 2.2f, 1.1f), V(-30, 0, 0));
        Parca("Alt", Koni, Malzeme(Hex("4B687C")), kuyruk, V(0, 0, 0), V(0.35f, 1.4f, 0.9f), V(-150, 0, 0));
        oynayan.Add(kuyruk);
        Gozler(t, 0.72f, 1.35f, 2.2f, 0.55f);
        for (int i = 0; i < 5; i++) Parca("Dis", Koni, Malzeme(Yelken), t, V((i - 2) * 0.26f, 0.5f, 2.95f - Mathf.Abs(i - 2) * 0.12f), V(0.22f, 0.4f, 0.22f), V(180, 0, 0));
    }

    static void Yengec(Transform t, List<Transform> oynayan)
    {
        Color c = Hex("E2573F");
        Parca("Kabuk", Kure, Malzeme(c), t, V(0, 1.3f, 0), V(5f, 2.4f, 3.6f));
        Kutu("Karin", Hex("F6B48F"), t, V(0, 0.7f, 0.8f), V(2.8f, 0.9f, 1.6f));
        foreach (float s in new[] { -1f, 1f })
        {
            Kutu("GozSapi", c, t, V(0.7f * s, 2.7f, 0.9f), V(0.22f, 1.2f, 0.22f));
            var kol = Grup("Kiskac", t, V(2.2f * s, 1.5f, 1f), V(0, 20 * s, 0));
            Kutu("Kol", Hex("C9462F"), kol, V(0.3f * s, 0.2f, 0.7f), V(0.6f, 0.6f, 1.6f));
            Parca("Pence", Kure, Malzeme(c), kol, V(0.4f * s, 0.6f, 2f), V(1.5f, 1.2f, 1.5f));
            Parca("Ust", Koni, Malzeme(c), kol, V(0.4f * s, 0.95f, 2.4f), V(0.7f, 1.4f, 0.8f), V(62, 0, 0));
            Parca("Alt", Koni, Malzeme(Hex("C9462F")), kol, V(0.4f * s, 0.3f, 2.4f), V(0.6f, 1.2f, 0.7f), V(105, 0, 0));
            oynayan.Add(kol);
            for (int i = 0; i < 3; i++)
            {
                var b = Grup("Bacak", t, V(2f * s, 0.8f, 0.4f - i * 0.8f));
                Parca("Uc", Koni, Malzeme(Hex("C9462F")), b, Vector3.zero, V(0.45f, 2f, 0.45f), V(0, 0, -115 * s));
                oynayan.Add(b);
            }
        }
        Gozler(t, 0.7f, 3.4f, 0.95f, 0.8f);
    }

    static void Denizanasi(Transform t, List<Transform> oynayan)
    {
        Color c = Hex("F08FB4"), koyu = Hex("CF5F8E");
        Parca("Can", Donel("DenizanasiCan", 12, 0.02f, new Vector2(1.9f, 1.75f), new Vector2(2.55f, 2f), new Vector2(2.35f, 3.1f), new Vector2(1.5f, 4.2f), new Vector2(0, 4.8f)), Malzeme(c), t, Vector3.zero, Vector3.one);
        Parca("Ic", Silindir, Malzeme(koyu), t, V(0, -0.4f, 0), V(2.2f, 2.4f, 2.2f));
        // Çanın kenarındaki ışıklı boncuklar
        for (int i = 0; i < 12; i++) Parca("Boncuk", Kure, Malzeme(Vurgu, 0.1f, 0.5f), t, Quaternion.Euler(0, i * 30, 0) * V(0, 1.9f, 2.5f), Vector3.one * 0.42f);
        foreach (var p in new[] { V(-1.1f, 3.95f, 0.75f), V(0.9f, 4.2f, 0.5f), V(0, 3.9f, -1.35f) }) Parca("Benek", Kure, Malzeme(Hex("FBD3E1")), t, p, V(0.75f, 0.5f, 0.75f));
        Gozler(t, 0.85f, 2.9f, 2.15f, 0.95f);
        for (int i = 0; i < 8; i++)
        {
            var kol = Grup("Dokunac", t, Quaternion.Euler(0, 22.5f + i * 45, 0) * V(0, 1.7f, 1.75f), V(0, 22.5f + i * 45, 0));
            Parca("Ust", Silindir, Malzeme(i % 2 == 0 ? c : koyu), kol, V(0, -1.2f, 0.25f), V(0.5f, 1.3f, 0.5f), V(-12, 0, 0));
            Parca("Uc", Koni, Malzeme(i % 2 == 0 ? koyu : c), kol, V(0, -1.1f, 0.25f), V(0.5f, 1.6f, 0.5f), V(150, 0, 0));
            oynayan.Add(kol);
        }
    }

    static void Robot(Transform t, List<Transform> oynayan)
    {
        Parca("Yuzer", Silindir, Malzeme(Koyu), t, V(0, -0.2f, 0), V(4.2f, 0.7f, 4.2f));
        Kutu("Govde", Metal, t, V(0, 1.6f, 0), V(2.6f, 2.2f, 2.2f));
        Kutu("Kafa", Hex("DCE5EA"), t, V(0, 3.5f, 0), V(2.2f, 1.4f, 1.8f));
        Kutu("Yuz", Koyu, t, V(0, 3.5f, 0.88f), V(1.8f, 0.9f, 0.1f));
        foreach (float s in new[] { -1f, 1f })
        {
            Parca("Goz", Kure, Malzeme(Tehlike, 0.1f, 1f), t, V(0.45f * s, 3.5f, 0.95f), Vector3.one * 0.42f);
            var kol = Grup("Kol", t, V(1.6f * s, 2f, 0));
            Parca("Omuz", Kure, Malzeme(Vurgu), kol, Vector3.zero, Vector3.one * 0.95f);
            Parca("Namlu", Silindir, Malzeme(Koyu), kol, V(0.1f * s, 0, 0.2f), V(0.65f, 1.9f, 0.65f), V(90, 0, 0));
            oynayan.Add(kol);
        }
        Kutu("Anten", Koyu, t, V(0, 4.6f, 0), V(0.12f, 0.9f, 0.12f));
        Parca("AntenTopu", Kure, Malzeme(Tehlike, 0.1f, 1f), t, V(0, 5.1f, 0), Vector3.one * 0.4f);
    }
}
