using System.Collections.Generic;
using UnityEngine;
using static Atolye;

/// <summary>Halis'in adası: çevresinde Ferrari'nin tur attığı pist, içinde oyun köşesi ve Beşiktaş köşesi.
/// Her köşe, verideki aynı sıradaki kişisel eşyanın cümlesini gösterir: 0 oyun, 1 Formula 1, 2 Beşiktaş.</summary>
public static class HalisAdasi
{
    static readonly Color Siyah = Hex("17181C"), Beyaz = Hex("F7F7F5"), Kirmizi = Hex("D5001C"), Sari = Hex("FFD200"), Asfalt = Hex("4A4F57");
    const float PistYaricapi = 7.2f, Yukselti = 1.2f;   // pist, tabelaların arkasında kaybolmasın diye yüksekte
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // Kameradan bakınca +X soldadır, +Z öndedir. Tabelalar önde durur.
    public static List<(Transform kok, Transform govde)> Kur(Transform t)
    {
        var merkez = Grup("Merkez", t, V(0, Yukselti, -2.2f));
        Parca("SetDuvari", Donel("PistSetDuvari", 48, 0, new Vector2(8.95f, -Yukselti - 0.6f), new Vector2(8.85f, -0.12f)), Malzeme(Kaya), merkez, Vector3.zero, Vector3.one);
        Parca("SetUstu", Donel("PistSetUstu", 48, 0, new Vector2(8.95f, -0.12f), new Vector2(8.95f, 0)), Malzeme(Cim), merkez, Vector3.zero, Vector3.one);
        return new List<(Transform, Transform)> { OyunKosesi(merkez), Formula1(merkez), Besiktas(merkez) };
    }

    static void Carpisma(Transform t, Vector3 orta, Vector3 boy)
    {
        var c = t.gameObject.AddComponent<BoxCollider>();
        c.center = orta;
        c.size = boy;
    }

    static void Yazi(string yazi, Color renk, Transform t, Vector3 konum, float piksel, Vector3 aci = default)
        => Parca("Yazi_" + yazi, PikselYazi(yazi), Malzeme(renk), t, konum, Vector3.one * piksel, aci);

    // ---- Formula 1 ----
    static (Transform, Transform) Formula1(Transform t)
    {
        var kok = Grup("Formula1", t);
        Parca("Asfalt", Halka("PistAsfalt", 5.9f, 8.5f, 48), Malzeme(Asfalt), kok, V(0, 0.05f, 0), Vector3.one);
        for (int i = 0; i < 2; i++)
        {
            Color c = i == 0 ? Kirmizi : Beyaz;
            Parca("DisBordur", Halka("PistDisBordur" + i, 8.5f, 8.8f, 72, 2, i), Malzeme(c), kok, V(0, 0.09f, 0), Vector3.one);
            Parca("IcBordur", Halka("PistIcBordur" + i, 5.6f, 5.9f, 48, 2, i), Malzeme(c), kok, V(0, 0.09f, 0), Vector3.one);
        }

        // Başlangıç çizgisi ve ışıklı kapı, solda
        var kapi = Grup("BaslangicKapisi", kok, V(PistYaricapi, 0, 0));
        string[] dama = { "#.#.#.#.", ".#.#.#.#", "#.#.#.#." };
        Kutu("CizgiZemin", Siyah, kapi, V(0, 0.06f, 0), V(2.6f, 0.03f, 0.98f));
        Parca("Dama", Piksel("Dama", dama, '#'), Malzeme(Beyaz), kapi, V(0, 0.1f, 0), V(0.325f, 0.325f, 1), V(-90, 0, 0));
        foreach (float x in new[] { -1.75f, 1.75f })
        {
            Kutu("Ayak", Metal, kapi, V(x, 2.4f, 0), V(0.24f, 4.8f, 0.24f));
            Kutu("Taban", Siyah, kapi, V(x, 0.12f, 0), V(0.55f, 0.24f, 0.7f));
        }
        Kutu("Pano", Kirmizi, kapi, V(0, 4.75f, 0), V(4.3f, 1.15f, 0.36f));
        Kutu("PanoSerit", Sari, kapi, V(0, 4.1f, 0), V(4.3f, 0.16f, 0.4f));
        Yazi("FERRARI", Beyaz, kapi, V(0, 4.76f, 0.2f), 0.14f);
        Kutu("IsikKutusu", Siyah, kapi, V(0, 3.62f, 0), V(3f, 0.62f, 0.3f));
        for (int i = 0; i < 5; i++)
            Parca("Isik", Kure, Malzeme(Hex("FF2A2A"), 0.1f, 1f), kapi, V((i - 2) * 0.56f, 3.62f, 0.14f), V(0.42f, 0.42f, 0.24f));
        Carpisma(kapi, V(0, 4.4f, 0), V(4.3f, 2.2f, 0.6f));

        // Kırmızı-sarı takım bayrağı
        var b = Grup("TakimBayragi", kok, V(10f, -Yukselti, 3.7f));
        Parca("Direk", Silindir, Malzeme(Yelken), b, Vector3.zero, V(0.22f, 7.5f, 0.22f));
        Kutu("Kumas", Kirmizi, b, V(1.35f, 6.6f, 0), V(2.6f, 1.5f, 0.1f));
        Kutu("Arma", Sari, b, V(1.35f, 6.6f, 0), V(0.75f, 0.95f, 0.14f));

        // Tur atan araba: "Tur" pistin ortasında döner
        var tur = Grup("Tur", kok, V(0, 0.06f, 0), V(0, -55, 0));
        var araba = Grup("Araba", tur, V(0, 0, PistYaricapi), V(0, 90, 0));
        var govde = Grup("Govde", araba);
        var yaris = tur.gameObject.AddComponent<YarisArabasi>();
        yaris.tekerler = Araba(govde);
        Carpisma(araba, V(0, 0.8f, 0), V(2.4f, 1.8f, 5f));
        return (kok, govde);
    }

    // Önü +Z, boyu yaklaşık 4,8 birim. Döndürülecek tekerleri verir.
    static Transform[] Araba(Transform t)
    {
        Kutu("Taban", Siyah, t, V(0, 0.2f, -0.2f), V(1.5f, 0.08f, 3f));
        Parca("Sasi", Donel("F1Sasi", 6, 0, new Vector2(0.2f, -2f), new Vector2(0.42f, -1.1f), new Vector2(0.46f, 0.2f), new Vector2(0.3f, 1.1f), new Vector2(0.15f, 2.2f), new Vector2(0.08f, 2.45f)), Malzeme(Kirmizi, 0.5f), t, V(0, 0.52f, 0), V(1, 1, 0.8f), V(90, 0, 0));
        foreach (float s in new[] { -1f, 1f })
        {
            Kutu("YanPod", Kirmizi, t, V(0.52f * s, 0.48f, -0.5f), V(0.5f, 0.44f, 1.6f));
            Kutu("HavaGirisi", Siyah, t, V(0.52f * s, 0.52f, 0.31f), V(0.4f, 0.28f, 0.04f));
            Yazi("FERRARI", Beyaz, t, V(0.78f * s, 0.5f, -0.5f), 0.05f, V(0, 90 * s, 0));
            Kutu("HaloYan", Siyah, t, V(0.25f * s, 1.12f, 0.1f), V(0.07f, 0.07f, 0.75f));
            Kutu("OnKanatUcu", Kirmizi, t, V(0.86f * s, 0.28f, 2.3f), V(0.05f, 0.3f, 0.55f));
            Kutu("ArkaKanatUcu", Kirmizi, t, V(0.66f * s, 0.95f, -2.2f), V(0.06f, 0.65f, 0.6f));
        }
        Kutu("Kokpit", Siyah, t, V(0, 0.88f, 0.12f), V(0.44f, 0.1f, 0.75f));
        Parca("Kask", Kure, Malzeme(Sari, 0.5f), t, V(0, 1.02f, 0), Vector3.one * 0.38f);
        Kutu("Vizor", Siyah, t, V(0, 1.03f, 0.15f), V(0.26f, 0.1f, 0.1f));
        Kutu("HaloOn", Siyah, t, V(0, 1.12f, 0.48f), V(0.55f, 0.07f, 0.07f));
        Kutu("HaloAyak", Siyah, t, V(0, 0.98f, 0.56f), V(0.06f, 0.34f, 0.06f), V(-25, 0, 0));
        Kutu("MotorKapagi", Kirmizi, t, V(0, 0.98f, -0.55f), V(0.34f, 0.5f, 0.6f));
        Kutu("HavaKutusu", Siyah, t, V(0, 1.1f, -0.24f), V(0.22f, 0.18f, 0.04f));
        Kutu("Yuzgec", Kirmizi, t, V(0, 0.92f, -1.25f), V(0.08f, 0.42f, 0.9f));
        Kutu("OnKanat", Siyah, t, V(0, 0.18f, 2.35f), V(1.7f, 0.06f, 0.5f));
        Kutu("OnFlap", Kirmizi, t, V(0, 0.28f, 2.18f), V(1.7f, 0.05f, 0.24f), V(-18, 0, 0));
        Kutu("ArkaKanat", Kirmizi, t, V(0, 1.24f, -2.2f), V(1.34f, 0.07f, 0.5f));
        Kutu("ArkaKanatAlt", Siyah, t, V(0, 0.98f, -2.15f), V(1.3f, 0.06f, 0.34f));
        Kutu("ArkaDestek", Siyah, t, V(0, 0.75f, -2.05f), V(0.1f, 0.6f, 0.16f));

        var tekerler = new List<Transform>();
        foreach (float z in new[] { 1.45f, -1.55f })
            foreach (float s in new[] { -1f, 1f })
            {
                bool arka = z < 0;
                float cap = arka ? 0.8f : 0.74f, en = arka ? 0.46f : 0.38f;
                Kutu("Salincak", Siyah, t, V(0.45f * s, 0.42f, z), V(0.6f, 0.06f, 0.1f));
                var w = Grup("Teker", t, V(0.8f * s, cap / 2, z));
                Parca("Lastik", Silindir, Malzeme(Siyah), w, V(-en / 2, 0, 0), V(cap, en, cap), V(0, 0, -90));
                Parca("Serit", Silindir, Malzeme(Kirmizi), w, V(-en / 2 - 0.012f, 0, 0), V(cap * 0.74f, en + 0.024f, cap * 0.74f), V(0, 0, -90));
                Parca("LastikIc", Silindir, Malzeme(Siyah), w, V(-en / 2 - 0.024f, 0, 0), V(cap * 0.62f, en + 0.048f, cap * 0.62f), V(0, 0, -90));
                Kutu("Jant", Metal, w, Vector3.zero, V(en + 0.08f, cap * 0.46f, 0.1f));
                Kutu("Jant", Metal, w, Vector3.zero, V(en + 0.08f, 0.1f, cap * 0.46f));
                tekerler.Add(w);
            }
        return tekerler.ToArray();
    }

    // ---- Oyun yapmak ve oynamak ----
    static (Transform, Transform) OyunKosesi(Transform t)
    {
        var kok = Grup("OyunKosesi", t);

        // Oyun motoru açık bir ekran: solda nesne listesi, ortada bölüm, seçili karakterde taşıma okları
        var e = Grup("OyunMotoruEkrani", kok, V(0.6f, 0, -3.8f));
        Kutu("Taban", Metal, e, V(0, 0.1f, 0), V(2.6f, 0.2f, 1.3f));
        Kutu("Ayak", Metal, e, V(0, 0.8f, -0.1f), V(0.6f, 1.4f, 0.3f));
        Kutu("Kasa", Siyah, e, V(0, 3.45f, 0), V(6.4f, 4.3f, 0.36f));
        string[] ekran =
        {
            "pppppppppppppppppppppppppppp",
            "ppkpppppppppprrpgpppppppkkpp",
            "pppppppppppppppppppppppppppp",
            "pbbbbp......................",
            "pppppp....mmm...........mm..",
            "pbbbpp...mmmmm.........mmmm.",
            "pppppp......................",
            "pvvvvp.........s.s.s........",
            "pppppp......................",
            "pbbbpp....y...ccccccc...s...",
            "pppppp....y.................",
            "pbbbbp....y............ccc..",
            "pppppp...hhh................",
            "pbbppp...hehxxxx............",
            "pppppp...hhh......cc........",
            "pbbbpp...h.h.....ccc........",
            "ppppppggggggggggggg...gggggg",
            "ppppppttttttttttttt...tttttt",
        };
        var renkler = new Dictionary<char, Color>
        {
            { 'p', Hex("2B3140") }, { '.', Hex("6EC6F0") }, { 'k', Metal }, { 'r', Kirmizi }, { 'g', Hex("58B95A") }, { 'b', Hex("66718A") }, { 'v', Vurgu },
            { 'm', Beyaz }, { 's', Hex("FFD84A") }, { 'c', Hex("B8743F") }, { 'y', Hex("3BE05B") }, { 'x', Hex("FF4030") }, { 'h', Hex("7B5CE0") }, { 'e', Hex("FFE6C7") }, { 't', Hex("8A5A36") }
        };
        foreach (var r in renkler)
            Parca("Ekran_" + r.Key, Piksel("OyunEkrani_" + r.Key, ekran, r.Key), Malzeme(r.Value, 0.1f, 0.12f), e, V(0, 3.45f, 0.2f), V(0.214f, 0.214f, 1));
        Carpisma(e, V(0, 3f, 0), V(6.4f, 5.2f, 0.6f));

        // Atari kabini
        var a = Grup("AtariKabini", kok, V(4f, 0, -1.2f), V(0, -14, 0));
        Kutu("Govde", Hex("5B3FC4"), a, V(0, 1.2f, -0.1f), V(1.7f, 2.4f, 1.4f));
        Kutu("Ust", Hex("5B3FC4"), a, V(0, 3.1f, -0.35f), V(1.7f, 1.6f, 0.9f));
        foreach (float s in new[] { -1f, 1f }) Kutu("Yan", Siyah, a, V(0.88f * s, 2f, -0.1f), V(0.1f, 4f, 1.5f));
        Kutu("Tepe", Vurgu, a, V(0, 3.68f, 0.05f), V(1.7f, 0.6f, 0.9f));
        Yazi("OYUN", Siyah, a, V(0, 3.68f, 0.52f), 0.075f);
        Kutu("Cam", Siyah, a, V(0, 2.92f, 0.12f), V(1.5f, 0.95f, 0.08f));
        string[] uzayli = { "..#.....#..", "...#...#...", "..#######..", ".##.###.##.", "###########", "#.#######.#", "#.#.....#.#", "...##.##..." };
        Parca("Uzayli", Piksel("Uzayli", uzayli, '#'), Malzeme(Hex("3BE05B"), 0.1f, 0.45f), a, V(0, 2.92f, 0.18f), V(0.09f, 0.09f, 1));
        Kutu("Panel", Siyah, a, V(0, 2.3f, 0.62f), V(1.7f, 0.16f, 0.75f), V(14, 0, 0));
        Parca("KolCubuk", Silindir, Malzeme(Metal), a, V(0.42f, 2.35f, 0.62f), V(0.08f, 0.4f, 0.08f));
        Parca("KolTopu", Kure, Malzeme(Kirmizi), a, V(0.42f, 2.8f, 0.62f), Vector3.one * 0.26f);
        for (int i = 0; i < 3; i++) Parca("Dugme", Silindir, Malzeme(i == 0 ? Vurgu : i == 1 ? Kirmizi : Beyaz), a, V(-0.05f - i * 0.26f, 2.34f, 0.62f), V(0.2f, 0.1f, 0.2f), V(14, 0, 0));
        Kutu("JetonKapagi", Siyah, a, V(0, 1f, 0.62f), V(0.8f, 0.8f, 0.06f));
        foreach (float s in new[] { -1f, 1f }) Kutu("JetonYuvasi", Kirmizi, a, V(0.18f * s, 1.1f, 0.66f), V(0.12f, 0.24f, 0.04f));
        Carpisma(a, V(0, 2f, 0), V(1.9f, 4f, 1.6f));

        // Dev WASD tuşları
        var k = Grup("WasdTuslari", kok, V(3.1f, 0, 2.6f), V(0, -8, 0));
        void Tus(string harf, float x, float z)
        {
            Kutu("Tus", Siyah, k, V(x, 0.3f, z), V(0.86f, 0.5f, 0.86f));
            Kutu("TusUst", Beyaz, k, V(x, 0.58f, z), V(0.7f, 0.1f, 0.7f));
            Yazi(harf, Siyah, k, V(x, 0.65f, z), 0.09f, V(-90, 0, 0));
        }
        Tus("W", 0, -0.92f); Tus("A", 0.92f, 0); Tus("S", 0, 0); Tus("D", -0.92f, 0);
        Carpisma(k, V(0, 0.35f, -0.4f), V(2.8f, 0.7f, 1.9f));

        // Dev oyun kolu, kaidenin üstünde
        var kaide = Grup("OyunKoluKaidesi", kok, V(0.2f, 0, 1.4f));
        Parca("Kaide", Silindir, Malzeme(Siyah), kaide, Vector3.zero, V(1.9f, 0.5f, 1.9f));
        var govde = Grup("OyunKolu", kaide, V(0, 0, 0));
        var g = Grup("Kol", govde, V(0, 1.7f, 0), V(-28, 0, 0));
        g.gameObject.AddComponent<Donen>().hiz = Vector3.zero;
        g.GetComponent<Donen>().salinim = 0.1f;
        Kutu("Orta", Beyaz, g, V(0, 0.15f, 0), V(2f, 1.1f, 0.5f));
        foreach (float s in new[] { -1f, 1f })
        {
            Parca("Yan", Silindir, Malzeme(Beyaz), g, V(1f * s, 0.15f, -0.27f), V(1.35f, 0.54f, 1.35f), V(90, 0, 0));
            Parca("Tutamak", Donel("KolTutamak", 8, 0, new Vector2(0.2f, -0.6f), new Vector2(0.36f, -0.4f), new Vector2(0.48f, 0.5f)), Malzeme(Beyaz), g, V(1.25f * s, -0.45f, 0), V(1, 1, 0.62f), V(0, 0, 16 * s));
            Kutu("Tetik", Siyah, g, V(1f * s, 0.82f, -0.05f), V(0.75f, 0.2f, 0.36f));
            Parca("CubukYuva", Silindir, Malzeme(Metal), g, V(0.48f * s, -0.18f, 0.2f), V(0.6f, 0.1f, 0.6f), V(90, 0, 0));
            Parca("Cubuk", Silindir, Malzeme(Siyah), g, V(0.48f * s, -0.18f, 0.25f), V(0.44f, 0.22f, 0.44f), V(90, 0, 0));
        }
        Kutu("Yon", Siyah, g, V(1.05f, 0.3f, 0.3f), V(0.66f, 0.2f, 0.12f));
        Kutu("Yon", Siyah, g, V(1.05f, 0.3f, 0.3f), V(0.2f, 0.66f, 0.12f));
        Color[] dugme = { Hex("3FB55B"), Kirmizi, Vurgu, Hex("3D7DE0") };
        for (int i = 0; i < 4; i++)
            Parca("Dugme", Silindir, Malzeme(dugme[i]), g, V(-1.05f, 0.3f, 0.22f) + Quaternion.Euler(0, 0, i * 90) * V(0, -0.26f, 0), V(0.23f, 0.16f, 0.23f), V(90, 0, 0));
        Parca("AnaDugme", Silindir, Malzeme(Hex("7B5CE0"), 0.1f, 0.5f), g, V(0, 0.42f, 0.2f), V(0.3f, 0.12f, 0.3f), V(90, 0, 0));
        Carpisma(kaide, V(0, 1.3f, 0), V(3.4f, 2.6f, 1.6f));
        return (kok, govde);
    }

    // ---- Beşiktaş ----
    static (Transform, Transform) Besiktas(Transform t)
    {
        var kok = Grup("Besiktas", t);
        var s = Grup("KartalHeykeli", kok, V(-4.25f, 0, -0.7f), V(0, 14, 0));
        // Siyah beyaz halkalı kaide
        for (int i = 0; i < 4; i++)
        {
            float r = i == 0 ? 2.5f : 2.1f;
            Parca("Halka", Silindir, Malzeme(i % 2 == 0 ? Siyah : Beyaz), s, V(0, i * 0.45f, 0), V(r, 0.45f, r));
        }
        Kutu("Levha", Siyah, s, V(0, 0.95f, 1.02f), V(2.5f, 1.2f, 0.14f));
        Yazi("BEŞİKTAŞ", Beyaz, s, V(0, 1.18f, 1.1f), 0.066f);
        Yazi("1903", Beyaz, s, V(0, 0.65f, 1.1f), 0.075f);
        var govde = Grup("Kartal", s, V(0, 1.8f, 0));
        var kartal = Grup("Boy", govde);
        kartal.localScale = Vector3.one * 1.2f;
        Kartal(kartal);
        Carpisma(s, V(0, 2.4f, 0), V(3f, 4.8f, 2f));

        // Siyah beyaz bayrak, sağda
        var b = Grup("SiyahBeyazBayrak", kok, V(-10f, -Yukselti, 3.7f));
        Parca("Direk", Silindir, Malzeme(Yelken), b, Vector3.zero, V(0.22f, 7.5f, 0.22f));
        for (int i = 0; i < 5; i++) Kutu("Serit", i % 2 == 0 ? Siyah : Beyaz, b, V(0.31f + i * 0.52f, 6.6f, 0), V(0.52f, 1.7f, 0.1f));

        // Mini saha: top, kale çizgisi
        var m = Grup("MiniSaha", kok, V(-2.5f, 0, 3.1f), V(0, 8, 0));
        Parca("Yuvarlak", Halka("SahaYuvarlagi", 1.15f, 1.3f, 24), Malzeme(Beyaz), m, V(0, 0.05f, 0), Vector3.one);
        var top = Grup("Top", m, V(0, 0.85f, 0), V(18, 20, 0));
        Parca("Kure", Kure, Malzeme(Beyaz), top, Vector3.zero, Vector3.one * 1.6f);
        // Siyah benekler kürenin yüzeyine oturur
        foreach (var y in new[] { V(0, 0, 1), V(0, 0, -1), V(1, 0.35f, 0.35f), V(-1, 0.35f, 0.35f), V(0, 1, 0.25f), V(0.6f, -0.75f, 0.5f), V(-0.6f, -0.75f, 0.5f), V(0.55f, 0.6f, -0.8f), V(-0.55f, 0.6f, -0.8f) })
        {
            var p = Parca("Benek", Donel("TopBenek", 5, 0, new Vector2(0.27f, 0), new Vector2(0.24f, 0.07f)), Malzeme(Siyah), top, y.normalized * 0.72f, Vector3.one);
            p.transform.localRotation = Quaternion.FromToRotation(Vector3.up, y);
        }
        Carpisma(m, V(0, 0.85f, 0), V(1.7f, 1.7f, 1.7f));
        return (kok, govde);
    }

    // Kanatlarını kaldırmış kara kartal; ayağı y = 0'da, yüzü +Z'ye bakar.
    static void Kartal(Transform t)
    {
        Parca("Govde", Kure, Malzeme(Siyah), t, V(0, 1.15f, 0), V(1.15f, 1.7f, 1.05f), V(14, 0, 0));
        Parca("Gogus", Kure, Malzeme(Beyaz), t, V(0, 1.2f, 0.2f), V(0.8f, 1.25f, 0.8f), V(14, 0, 0));
        Parca("Boyun", Kure, Malzeme(Siyah), t, V(0, 1.85f, 0.1f), V(0.78f, 0.8f, 0.78f));
        Parca("Bas", Kure, Malzeme(Siyah), t, V(0, 2.25f, 0.2f), V(0.72f, 0.66f, 0.82f));
        Parca("Gaga", Koni, Malzeme(Sari), t, V(0, 2.22f, 0.5f), V(0.32f, 0.55f, 0.34f), V(108, 0, 0));
        for (int i = 0; i < 3; i++) Kutu("Kuyruk", i == 1 ? Beyaz : Siyah, t, V((i - 1) * 0.28f, 0.35f, -0.65f), V(0.3f, 1f, 0.1f), V(35, 0, (i - 1) * 12));
        foreach (float s in new[] { -1f, 1f })
        {
            Parca("Goz", Kure, Malzeme(Beyaz), t, V(0.23f * s, 2.34f, 0.48f), Vector3.one * 0.2f);
            Parca("GozBebegi", Kure, Malzeme(Siyah), t, V(0.23f * s, 2.34f, 0.57f), Vector3.one * 0.1f);
            Kutu("Kas", Siyah, t, V(0.22f * s, 2.46f, 0.52f), V(0.28f, 0.08f, 0.16f), V(0, 0, 20 * s));
            Parca("Bacak", Silindir, Malzeme(Siyah), t, V(0.26f * s, 0.12f, 0.05f), V(0.3f, 0.5f, 0.3f));
            for (int i = 0; i < 3; i++) Kutu("Pence", Sari, t, V((0.26f + (i - 1) * 0.12f) * s, 0.06f, 0.24f), V(0.09f, 0.12f, 0.4f), V(0, (i - 1) * 18 * s, 0));

            var kanat = Grup("Kanat", t, V(0.4f * s, 1.6f, -0.1f));
            Vector3 uc = V(0.95f * s, 1.15f, 0);
            Kutu("KanatKolu", Siyah, kanat, uc / 2, V(0.4f, uc.magnitude + 0.3f, 0.26f), V(0, 0, -40 * s));
            for (int i = 0; i < 7; i++)
            {
                // Tüyler gövdede aşağı, kanat ucunda dışa ve yukarı bakar
                float u = i / 6f, boy = 0.9f + 0.35f * u;
                var tuy = Grup("Tuy", kanat, uc * u + V(0, 0, i % 2 * 0.06f - 0.03f), V(0, 0, Mathf.Lerp(12, 138, u) * s));
                Kutu("Siyah", Siyah, tuy, V(0, -boy / 2, 0), V(0.38f, boy, 0.09f));
                Kutu("BeyazUc", Beyaz, tuy, V(0, -boy - 0.12f, 0), V(0.34f, 0.26f, 0.09f));
            }
        }
    }
}
