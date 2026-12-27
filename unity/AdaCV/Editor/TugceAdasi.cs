using System.Collections.Generic;
using UnityEngine;
using static Atolye;

/// <summary>Tuğçe'nin adası: dev bir ressam paletinin üstünde resim, fotoğraf ve Formula 1 köşesi.
/// Her köşe, verideki aynı sıradaki kişisel eşyanın cümlesini gösterir: 0 resim, 1 fotoğraf, 2 Formula 1.</summary>
public static class TugceAdasi
{
    static readonly Color Siyah = Hex("22222B"), Beyaz = Hex("FBF8F2"), Pembe = Hex("F2649A"), Sari = Hex("FFCB3D"), Mavi = Hex("3D7DE0"),
        Turkuaz = Hex("35BFB2"), Mor = Hex("7D5BC9"), Kirmizi = Hex("E8413C"), Turuncu = Hex("FF9148"), PaletRengi = Hex("DDA867"), Kursun = Hex("8F98A6");
    const float Yukselti = 1.2f;   // palet, tabelaların arkasında kaybolmasın diye yüksekte
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // Kameradan bakınca +X soldadır, +Z öndedir. Tabelalar önde durur.
    public static List<(Transform kok, Transform govde)> Kur(Transform t)
    {
        var merkez = Grup("Palet", t, V(0, Yukselti, -2.2f));
        Palet(merkez);
        return new List<(Transform, Transform)> { Resim(merkez), Fotograf(merkez), Formula1(merkez) };
    }

    // ---- Zemin: ressam paleti ----
    static void Palet(Transform t)
    {
        // Yuvarlağın bir yanı içe girer, yanında parmak deliği vardır
        var kenar = new Vector2[56];
        for (int i = 0; i < kenar.Length; i++)
        {
            float a = i * 360f / kenar.Length, girinti = Mathf.DeltaAngle(a, 52f) / 17f;
            float r = 8.95f + 0.25f * Mathf.Sin(a * Mathf.Deg2Rad * 3) - 2.3f * Mathf.Exp(-girinti * girinti);
            kenar[i] = new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * r;
        }
        Parca("PaletAlti", Levha("PaletAlti", 1.6f, kenar), Malzeme(KoyuAhsap), t, V(0, -0.3f, 0), V(0.95f, 1, 0.95f));
        Parca("PaletTahtasi", Levha("PaletTahtasi", 0.42f, kenar), Malzeme(PaletRengi), t, Vector3.zero, Vector3.one);
        Parca("ParmakDeligi", Silindir, Malzeme(KoyuAhsap), t, V(1.7f, -0.2f, 5.6f), V(1.7f, 0.23f, 1.3f));

        // Kenardaki boya öbekleri
        Color[] c = { Turkuaz, Mavi, Mor, Pembe, Kirmizi, Turuncu, Sari };
        float[] aci = { 27f, 80f, 99f, 116f, 132f, 148f, 164f };
        for (int i = 0; i < c.Length; i++)
        {
            float a = aci[i] * Mathf.Deg2Rad;
            var o = Grup("BoyaObegi", t, V(Mathf.Cos(a) * 7.5f, 0, Mathf.Sin(a) * 7.5f), V(0, i * 50, 0));
            Parca("Yayilan", Leke(i % 3), Malzeme(c[i], 0.6f), o, V(0, 0.05f, 0), V(1.05f, 1, 1.05f));
            Parca("Tepe", Donel("BoyaTepesi", 9, 0.06f, new Vector2(0.72f, 0), new Vector2(0.6f, 0.26f), new Vector2(0.3f, 0.44f), new Vector2(0, 0.62f)), Malzeme(c[i], 0.6f), o, Vector3.zero, Vector3.one);
        }

        // Adanın iki yanında yere saplanmış dev fırçalar, dibinde dökülen boya
        foreach (var (x, boya, sap) in new[] { (9.9f, Pembe, Turkuaz), (-9.9f, Mavi, Sari) })
        {
            var g = Grup("DevFirca", t, V(x, -Yukselti, 3.4f), V(0, 0, x > 0 ? -5 : 5));
            Firca(Grup("Boy", g, V(0, 7.6f, 0)), boya, sap, 1.95f);
            Parca("Damla", Leke(1), Malzeme(boya, 0.6f), g, V(0, 0.06f, 0), V(1.2f, 1, 1.2f), V(0, x * 9, 0));
        }
        // Adanın zeminine sıçramış boyalar
        foreach (var (x, z, i, b) in new[] { (5.2f, 9.4f, 3, 0.75f), (-4.6f, 9.9f, 6, 0.8f), (1.9f, 10.9f, 0, 0.6f), (-9.3f, 6.2f, 4, 0.6f), (8.7f, 6.6f, 6, 0.55f) })
            Parca("Sicrayan", Leke(i % 3), Malzeme(c[i], 0.6f), t, V(x, -Yukselti + 0.05f, z), V(b, 1, b), V(0, x * 40, 0));
    }

    /// <summary>Dökülmüş boya lekesi; üç ayrı biçimi var.</summary>
    static Mesh Leke(int tur)
    {
        var k = new Vector2[22];
        for (int i = 0; i < k.Length; i++)
        {
            float a = 2 * Mathf.PI * i / k.Length, r = 1 + 0.17f * Mathf.Sin(a * (3 + tur) + tur) + 0.12f * Mathf.Sin(a * (5 + tur) + 2 * tur);
            k[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
        }
        return Levha("Leke" + tur, 0.08f, k);
    }

    /// <summary>Resim fırçası: kılların ucu sıfır noktasında, sapı -Y yönünde. Boyu 4 x boy. Kılları verir.</summary>
    static Renderer Firca(Transform t, Color boya, Color sap, float boy)
    {
        t.localScale = Vector3.one * boy;
        var kil = Parca("Kil", Donel("FircaKili", 8, 0, new Vector2(0.15f, -0.8f), new Vector2(0.22f, -0.5f), new Vector2(0.14f, -0.18f), new Vector2(0, 0)), Malzeme(boya, 0.6f), t, Vector3.zero, Vector3.one);
        Parca("Bilezik", Donel("FircaBilezik", 8, 0, new Vector2(0.12f, -1.25f), new Vector2(0.17f, -0.76f)), Malzeme(Metal, 0.5f), t, Vector3.zero, Vector3.one);
        Parca("Sap", Donel("FircaSapi", 8, 0, new Vector2(0.05f, -4), new Vector2(0.09f, -3.4f), new Vector2(0.16f, -1.8f), new Vector2(0.12f, -1.2f)), Malzeme(sap), t, Vector3.zero, Vector3.one);
        return kil.GetComponent<Renderer>();
    }

    /// <summary>Kurşun kalem: ucu yukarıda.</summary>
    static void Kalem(Transform t, Color renk, float boy)
    {
        Parca("Silgi", Silindir, Malzeme(Pembe), t, Vector3.zero, V(0.4f, 0.3f, 0.4f));
        Parca("Bilezik", Silindir, Malzeme(Metal), t, V(0, 0.3f, 0), V(0.43f, 0.25f, 0.43f));
        Parca("Govde", Donel("KalemGovde", 6, 0, new Vector2(0.21f, 0), new Vector2(0.21f, 1)), Malzeme(renk), t, V(0, 0.55f, 0), V(1, boy - 1.15f, 1));
        Parca("Agac", Donel("KalemAgac", 6, 0, new Vector2(0.21f, 0), new Vector2(0.07f, 0.42f)), Malzeme(Hex("F0D2A2")), t, V(0, boy - 0.6f, 0), Vector3.one);
        Parca("Uc", Donel("KalemUc", 6, 0, new Vector2(0.07f, 0), new Vector2(0, 0.18f)), Malzeme(Siyah), t, V(0, boy - 0.18f, 0), Vector3.one);
    }

    // ---- Tuval ve fırçalar ----
    static (Transform, Transform) Resim(Transform t)
    {
        var kok = Grup("ResimKosesi", t);

        // Şövale
        var s = Grup("Sovale", kok, V(0.1f, 0, -3.5f));
        foreach (float x in new[] { -1f, 1f }) Kutu("Ayak", Ahsap, s, V(1.55f * x, 2.9f, -0.35f), V(0.26f, 6.2f, 0.26f), V(-5, 0, 10 * x));
        Kutu("ArkaAyak", KoyuAhsap, s, V(0, 2.8f, -1.35f), V(0.26f, 6f, 0.26f), V(16, 0, 0));
        Kutu("OrtaCubuk", Ahsap, s, V(0, 3.6f, -0.42f), V(0.3f, 6f, 0.2f), V(-5, 0, 0));
        Kutu("AltRaf", Ahsap, s, V(0, 1.72f, 0.1f), V(4.4f, 0.24f, 0.75f));

        // Tuval: kendi kendini boyayan resim
        var govde = Grup("Tuval", s);
        var r = Grup("Resim", govde, V(0, 3.75f, 0), V(-5, 0, 0));
        Kutu("Kasnak", Hex("E3CFA8"), r, V(0, 0, -0.08f), V(5.7f, 3.9f, 0.22f));
        Kutu("Bez", Beyaz, r, V(0, 0, 0.05f), V(5.6f, 3.8f, 0.1f));
        Kutu("Mandal", KoyuAhsap, r, V(0, 2.02f, 0), V(0.7f, 0.3f, 0.4f));
        Boya(r);
        Carpisma(s, V(0, 3.4f, 0), V(5.8f, 5f, 0.8f));

        // Fırça kavanozu
        var k = Grup("FircaKavanozu", kok, V(2.35f, 0, 0.9f));
        Parca("Kavanoz", Donel("Kavanoz", 12, 0, new Vector2(0.7f, 0), new Vector2(0.78f, 0.15f), new Vector2(0.78f, 1.35f), new Vector2(0.86f, 1.5f)), Malzeme(Turkuaz, 0.5f), k, Vector3.zero, Vector3.one);
        Parca("Kusak", Silindir, Malzeme(Beyaz), k, V(0, 0.5f, 0), V(1.64f, 0.5f, 1.64f));
        Parca("Ic", Silindir, Malzeme(Siyah), k, V(0, 1.46f, 0), V(1.4f, 0.06f, 1.4f));
        foreach (var (x, z, egim, yuk, boya, sap) in new[] { (0.35f, -0.1f, -17f, 3.5f, Sari, Mor), (-0.4f, -0.15f, 20f, 3.35f, Kirmizi, Mavi), (0.02f, -0.3f, 2f, 3.95f, Mavi, Turuncu), (-0.08f, 0.25f, 9f, 2.95f, Pembe, Sari) })
        {
            // Sapı kavanozun içinden geçer: önce eğ, sonra ucu yukarı taşı
            var e = Grup("Firca", k, V(x * 0.5f, 0.3f, z), V(0, 0, egim));
            Firca(Grup("Boy", e, V(0, yuk - 0.3f, 0)), boya, sap, 0.8f);
        }
        Carpisma(k, V(0, 1.7f, 0), V(1.9f, 3.4f, 1.6f));

        // Sıkılmış boya tüpleri
        foreach (var (x, z, aci, c) in new[] { (-0.5f, 2.7f, 62f, Pembe), (-0.35f, 0.6f, 205f, Mavi) })
        {
            var b = Grup("BoyaTupu", kok, V(x, 0.36f, z), V(0, aci, 0));
            // Tüp yatık: arkası ezik, önünde kapağı açık ağzı var
            Parca("Tup", Donel("Tup", 10, 0, new Vector2(0.36f, 0), new Vector2(0.36f, 1.1f), new Vector2(0.14f, 1.3f)), Malzeme(Beyaz, 0.4f), b, V(0, 0, -0.65f), Vector3.one, V(90, 0, 0));
            Parca("Etiket", Silindir, Malzeme(c), b, V(0, 0, -0.35f), V(0.76f, 0.6f, 0.76f), V(90, 0, 0));
            Kutu("EzikUc", Metal, b, V(0, 0, -0.78f), V(0.82f, 0.12f, 0.36f));
            Parca("Agiz", Silindir, Malzeme(Metal), b, V(0, 0, 0.62f), V(0.24f, 0.2f, 0.24f), V(90, 0, 0));
            Parca("AkanBoya", Leke(2), Malzeme(c, 0.6f), b, V(0, -0.3f, 1.35f), V(0.5f, 1, 0.75f));
            Carpisma(b, V(0, 0, 0.2f), V(0.9f, 0.8f, 2.2f));
        }
        return (kok, govde);
    }

    /// <summary>Resimdeki darbeleri boyanma sırasıyla kurar: gün batımı, dağ, deniz ve yelkenli. u sağa, v yukarı.</summary>
    static void Boya(Transform r)
    {
        var darbeler = new List<Transform>();
        var boylar = new List<float>();
        var firca = Mesh1("FircaDarbesi", (-0.5f, -0.5f), (0.496f, -0.5f), (0.5f, -0.32f), (0.485f, -0.2f), (0.492f, 0.12f), (0.478f, 0.3f), (0.488f, 0.5f), (-0.5f, 0.5f), (-0.488f, 0.22f), (-0.497f, 0.05f), (-0.48f, -0.28f));

        // Darbe u0,v0 noktasından u1,v1 noktasına uzar; bicim boşsa fırça izidir
        void D(float u0, float v0, float u1, float v1, float en, Color c, Mesh bicim = null)
        {
            Vector3 bas = V(-u0, v0, 0.11f + darbeler.Count * 0.012f), yon = V(u0 - u1, v1 - v0, 0);
            var d = Grup("Darbe", r, bas, V(0, 0, Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg));
            float boy = yon.magnitude;
            // Sağa giden darbe 180 derece dönüktür; biçim baş aşağı kalmasın diye geri çevrilir
            Parca("Boya", bicim ?? firca, Malzeme(c), d, V(boy / 2, 0, 0), V(boy, 1, en), V(90, 0, 0)).transform.localRotation = Quaternion.Euler(0, 0, yon.x < 0 ? 180 : 0) * Quaternion.Euler(90, 0, 0);
            darbeler.Add(d);
            boylar.Add(boy);
        }

        var ucgen = Mesh1("BoyaUcgeni", (-0.5f, -0.5f), (0.5f, -0.5f), (0.04f, 0.5f));
        var daire = Mesh1("BoyaDairesi", Cember(14));
        D(-2.72f, 1.5f, 2.72f, 1.5f, 0.72f, Mor);
        D(2.72f, 0.88f, -2.72f, 0.9f, 0.7f, Pembe);
        D(-2.72f, 0.28f, 2.72f, 0.26f, 0.72f, Turuncu);
        D(0.55f, 0.42f, 1.75f, 0.42f, 1.2f, Hex("FFE680"), daire);
        D(-2.6f, 0.45f, 0.4f, 0.45f, 1.9f, Hex("4B3D8F"), ucgen);
        D(-1.33f, 1.18f, -0.62f, 1.18f, 0.45f, Beyaz, ucgen);
        D(2.72f, -0.42f, -2.72f, -0.42f, 0.72f, Hex("2FA7C4"));
        D(-2.72f, -1.02f, 2.72f, -1.02f, 0.68f, Mavi);
        D(2.72f, -1.58f, -2.72f, -1.58f, 0.6f, Hex("2A55A8"));
        D(0.6f, -0.35f, 1.7f, -0.35f, 0.14f, Hex("FFE680"));
        D(1.5f, -0.65f, 0.75f, -0.65f, 0.13f, Hex("FFE680"));
        D(0.9f, -0.95f, 1.4f, -0.95f, 0.12f, Hex("FFE680"));
        D(-1.75f, -1.05f, -0.35f, -1.05f, 0.28f, Kirmizi);
        D(-1.5f, -0.35f, -0.6f, -0.35f, 1.1f, Beyaz, ucgen);

        var f = Grup("CalisanFirca", r, V(-3.1f, -1.2f, 0.75f), V(-48, 0, 40));
        var uc = Firca(Grup("Boy", f), Pembe, Sari, 0.62f);
        var b = r.gameObject.AddComponent<TuvalBoyama>();
        b.firca = f;
        b.fircaUcu = uc;
        b.darbeler = darbeler.ToArray();
        b.boylar = boylar.ToArray();
    }

    static (float, float)[] Cember(int n)
    {
        var k = new (float, float)[n];
        for (int i = 0; i < n; i++) k[i] = (Mathf.Cos(2 * Mathf.PI * i / n) * 0.5f, Mathf.Sin(2 * Mathf.PI * i / n) * 0.5f);
        return k;
    }

    /// <summary>Bir birimlik ince düz biçim. (90, 0, 0) döndürülünce öne bakar; köşeler o duruşta (x, yukarı) verilir.</summary>
    static Mesh Mesh1(string ad, params (float x, float y)[] kose)
    {
        // Döndürünce z aşağı bakar; sıra da tersine çevrilir ki yüzler dışa baksın
        var k = new Vector2[kose.Length];
        for (int i = 0; i < k.Length; i++) { var p = kose[k.Length - 1 - i]; k[i] = new Vector2(p.x, -p.y); }
        return Levha(ad, 0.01f, k);
    }

    // ---- Fotoğraf ----
    static (Transform, Transform) Fotograf(Transform t)
    {
        var kok = Grup("FotografKosesi", t);

        // Üç ayaklı sehpada şipşak fotoğraf makinesi
        var s = Grup("Sehpa", kok, V(5f, 0, 1.3f), V(0, -10, 0));
        for (int i = 0; i < 3; i++)
        {
            var a = Grup("AyakYonu", s, V(0, 2.3f, 0), V(0, 60 + i * 120, 0));
            Parca("Ayak", Silindir, Malzeme(Siyah), a, V(0, -2.35f, 1.05f), V(0.16f, 2.6f, 0.16f), V(-24, 0, 0));
        }
        Parca("Baslik", Silindir, Malzeme(Kursun), s, V(0, 2.1f, 0), V(0.5f, 0.4f, 0.5f));

        var govde = Grup("Makine", s);
        var m = Grup("Govde", govde, V(0, 3.4f, 0));
        Kutu("Kasa", Beyaz, m, V(0, 0, 0), V(2.7f, 1.8f, 1.1f));
        Kutu("AltKasa", Pembe, m, V(0, -0.62f, 0.04f), V(2.74f, 0.6f, 1.14f));
        Color[] serit = { Kirmizi, Turuncu, Sari, Turkuaz, Mavi };
        for (int i = 0; i < 5; i++) Kutu("Serit", serit[i], m, V((i - 2) * 0.13f, -0.62f, 0.62f), V(0.13f, 0.6f, 0.03f));
        Kutu("CikisYuvasi", Siyah, m, V(0, -0.88f, 0.42f), V(1.5f, 0.1f, 0.4f));
        Parca("ObjektifHalka", Silindir, Malzeme(Siyah), m, V(0, 0.18f, 0.5f), V(1.36f, 0.34f, 1.36f), V(90, 0, 0));
        Parca("Objektif", Silindir, Malzeme(Kursun), m, V(0, 0.18f, 0.6f), V(1.08f, 0.38f, 1.08f), V(90, 0, 0));
        Parca("Cam", Silindir, Malzeme(Hex("1F3A6B"), 0.8f), m, V(0, 0.18f, 0.65f), V(0.8f, 0.37f, 0.8f), V(90, 0, 0));
        Parca("CamParlak", Silindir, Malzeme(Hex("9CC8F5"), 0.8f), m, V(0.17f, 0.35f, 0.7f), V(0.22f, 0.34f, 0.22f), V(90, 0, 0));
        Kutu("Vizor", Siyah, m, V(0.95f, 0.55f, 0.55f), V(0.5f, 0.4f, 0.08f));
        Kutu("FlasYuvasi", Siyah, m, V(-0.92f, 0.52f, 0.55f), V(0.62f, 0.5f, 0.1f));
        Parca("FlasCami", Kup, Malzeme(Hex("FFF7D6"), 0.1f, 0.5f), m, V(-0.92f, 0.52f, 0.6f), V(0.48f, 0.36f, 0.06f));
        Parca("Deklansor", Silindir, Malzeme(Kirmizi), m, V(0.9f, 0.88f, 0.1f), V(0.42f, 0.18f, 0.42f));
        var flas = Grup("Flas", m, V(-0.92f, 0.52f, 0.85f));
        Parca("Isin", Mesh1("Parlama", Yildiz(8, 0.36f)), Malzeme(Hex("FFFDF0"), 0.1f, 1.2f), flas, Vector3.zero, V(3.4f, 1, 3.4f), V(90, 0, 0));
        // Dururken makinenin içinde saklı duran fotoğraf, çekimde aşağı kayar
        var cikan = Grup("CikanFotograf", m, V(0, -0.2f, 0.42f));
        Polaroid(cikan, 0, 1.25f);
        var mk = govde.gameObject.AddComponent<FotografMakinesi>();
        mk.flas = flas;
        mk.fotograf = cikan;
        Carpisma(s, V(0, 2.4f, 0), V(2.9f, 4.8f, 1.6f));

        // İki dev kalemin arasındaki ipte asılı fotoğraflar
        Vector3 bas = V(7.9f, 0, -1.6f), son = V(3.6f, 0, -5.4f);
        Kalem(Grup("KalemDirek", kok, bas), Sari, 5.9f);
        Kalem(Grup("KalemDirek", kok, son), Turkuaz, 6.3f);
        Vector3 Ip(float k) => Vector3.Lerp(bas + Vector3.up * 5.2f, son + Vector3.up * 5.6f, k) + Vector3.down * (2.4f * k * (1 - k));
        const int parca = 10;
        for (int i = 0; i < parca; i++)
        {
            Vector3 a = Ip(i / (float)parca), b = Ip((i + 1) / (float)parca);
            var ip = Kutu("Ip", KoyuAhsap, kok, (a + b) / 2, V(0.07f, 0.07f, (b - a).magnitude + 0.03f));
            ip.transform.localRotation = Quaternion.LookRotation(b - a);
        }
        for (int i = 0; i < 4; i++)
        {
            var f = Grup("AsiliFotograf", kok, Ip(0.17f + i * 0.22f), V(0, 22, i % 2 == 0 ? 5 : -6));
            Kutu("Mandal", i % 2 == 0 ? Kirmizi : Mavi, f, V(0, -0.02f, 0.06f), V(0.13f, 0.34f, 0.14f));
            Polaroid(Grup("Fotograf", f, V(0, -0.78f, 0)), i, 1.2f);
            Carpisma(f, V(0, -0.75f, 0), V(1.3f, 1.6f, 0.3f));
        }
        return (kok, govde);
    }

    static (float, float)[] Yildiz(int kol, float ic)
    {
        var k = new (float, float)[kol * 2];
        for (int i = 0; i < k.Length; i++)
        {
            float a = Mathf.PI / 2 + Mathf.PI * i / kol, r = i % 2 == 0 ? 0.5f : 0.5f * ic;
            k[i] = (Mathf.Cos(a) * r, Mathf.Sin(a) * r);
        }
        return k;
    }

    /// <summary>Şipşak fotoğraf, ortası sıfır noktasında. tur: 0 kalp, 1 gülen yüz, 2 yıldız, 3 gün batımı.</summary>
    static void Polaroid(Transform t, int tur, float en)
    {
        t.localScale = Vector3.one * en;
        Kutu("Kart", Beyaz, t, Vector3.zero, V(1, 1.2f, 0.06f));
        Color[] fon = { Hex("FFC7DA"), Hex("8FD3F0"), Hex("6B57C0"), Hex("FF9F6B") };
        Kutu("Fon", fon[tur], t, V(0, 0.1f, 0.03f), V(0.84f, 0.84f, 0.04f));
        void B(string ad, Mesh m, Color c, float x, float y, float g, float b, float z = 0.07f) => Parca(ad, m, Malzeme(c), t, V(x, 0.1f + y, z), V(g, 1, b), V(90, 0, 0));
        var daire = Mesh1("BoyaDairesi", Cember(14));
        switch (tur)
        {
            case 0:
                B("Kalp", Mesh1("Kalp", (0, -0.5f), (0.36f, -0.12f), (0.5f, 0.14f), (0.46f, 0.36f), (0.28f, 0.47f), (0.1f, 0.42f), (0, 0.26f), (-0.1f, 0.42f), (-0.28f, 0.47f), (-0.46f, 0.36f), (-0.5f, 0.14f), (-0.36f, -0.12f)), Kirmizi, 0, 0, 0.6f, 0.58f);
                break;
            case 1:
                B("Yuz", daire, Sari, 0, 0, 0.62f, 0.62f);
                foreach (float x in new[] { -0.12f, 0.12f }) B("Goz", daire, Siyah, x, 0.08f, 0.09f, 0.13f, 0.085f);
                B("Gulus", Mesh1("Gulus", (-0.5f, 0.3f), (-0.32f, -0.2f), (0, -0.45f), (0.32f, -0.2f), (0.5f, 0.3f)), Siyah, 0, -0.12f, 0.36f, 0.17f, 0.085f);
                break;
            case 2:
                B("Yildiz", Mesh1("Yildiz", Yildiz(5, 0.45f)), Sari, 0, 0, 0.68f, 0.68f);
                break;
            default:
                B("Gunes", daire, Hex("FFE680"), 0, 0.02f, 0.44f, 0.44f);
                Kutu("Deniz", Mavi, t, V(0, -0.17f, 0.08f), V(0.84f, 0.3f, 0.04f));
                break;
        }
    }

    // ---- Formula 1: boyanmış kask, lastikler, damalı bayrak, pit panosu ----
    static (Transform, Transform) Formula1(Transform t)
    {
        var kok = Grup("Formula1", t);
        var s = Grup("KaskKaidesi", kok, V(-4.3f, 0, -0.4f), V(0, 12, 0));
        Lastik(Grup("AltLastik", s, V(0, 0.42f, 0)), Sari);
        Lastik(Grup("UstLastik", s, V(0.06f, 1.26f, 0), V(0, 25, 0)), Kirmizi);
        var govde = Grup("Kask", s);
        Kask(Grup("Boy", govde, V(0, 2.95f, 0), V(0, 8, 0)));
        Carpisma(s, V(0, 2.2f, 0), V(2.9f, 4.4f, 2.9f));

        // Öne dayanmış lastik: yanağındaki renk hamurunu gösterir
        var d = Grup("DayaliLastik", kok, V(-2.55f, 1.12f, 1.55f), V(74, 14, 0));
        Lastik(d, Beyaz, 0.92f);
        Carpisma(d, Vector3.zero, V(2.3f, 0.9f, 2.3f));

        // Dalgalanan damalı bayrak
        var b = Grup("DamaliBayrak", kok, V(-5.2f, 0, -3.6f), V(0, 0, 4));
        Parca("Direk", Silindir, Malzeme(Kursun), b, Vector3.zero, V(0.18f, 6.9f, 0.18f));
        Parca("Topuz", Kure, Malzeme(Sari, 0.5f), b, V(0, 6.95f, 0), Vector3.one * 0.36f);
        const float kare = 0.46f;
        var dilimler = new Transform[7];
        for (int i = 0; i < dilimler.Length; i++)
        {
            dilimler[i] = i == 0 ? Grup("Dilim", b, V(-0.08f, 5.75f, 0)) : Grup("Dilim", dilimler[i - 1], V(-kare, 0, 0));
            for (int j = 0; j < 4; j++) Kutu("Kare", (i + j) % 2 == 0 ? Siyah : Beyaz, dilimler[i], V(-kare / 2, (j - 1.5f) * kare, 0), V(kare + 0.02f, kare, 0.06f));
        }
        b.gameObject.AddComponent<DalgalananBayrak>().dilimler = dilimler;
        Carpisma(b, V(-1.7f, 5.75f, 0), V(3.4f, 2f, 0.8f));

        // Pit duvarından sürücüye gösterilen pano
        var p = Grup("PitPanosu", kok, V(-7.15f, 0, -0.5f), V(0, 16, 0));
        Kutu("Sap", Kursun, p, V(0, 0.9f, -0.06f), V(0.18f, 1.8f, 0.14f));
        Kutu("Taban", Siyah, p, V(0, 0.08f, 0), V(1.3f, 0.16f, 0.9f));
        Kutu("Cerceve", Mavi, p, V(0, 2.75f, -0.03f), V(2.5f, 2.3f, 0.16f));
        Kutu("Levha", Siyah, p, V(0, 2.75f, 0.03f), V(2.3f, 2.1f, 0.16f));
        Yazi("TUĞÇE", Beyaz, p, V(0, 3.38f, 0.13f), 0.105f);
        Yazi("P1", Sari, p, V(0, 2.38f, 0.13f), 0.21f);
        Carpisma(p, V(0, 2.2f, 0), V(2.5f, 3.6f, 0.5f));
        return (kok, govde);
    }

    /// <summary>Yatık yarış lastiği, ortası sıfır noktasında. Yanağındaki halka hamurun rengidir.</summary>
    static void Lastik(Transform t, Color hamur, float boy = 1)
    {
        t.localScale = Vector3.one * boy;
        Parca("Lastik", Donel("YarisLastigi", 18, 0, new Vector2(1.05f, -0.42f), new Vector2(1.22f, -0.3f), new Vector2(1.22f, 0.3f), new Vector2(1.05f, 0.42f)), Malzeme(Siyah), t, Vector3.zero, Vector3.one);
        Parca("HamurSeridi", Halka("LastikSeridi", 0.82f, 1f, 36, 1), Malzeme(hamur), t, V(0, 0.435f, 0), Vector3.one);
        // Lastik üst üsteyken de renk görünsün
        Parca("SirtSeridi", Donel("LastikSirtSeridi", 18, 0, new Vector2(1.235f, -0.07f), new Vector2(1.235f, 0.07f)), Malzeme(hamur), t, Vector3.zero, Vector3.one);
        Parca("Jant", Silindir, Malzeme(Kursun, 0.5f), t, V(0, 0.4f, 0), V(1.3f, 0.05f, 1.3f));
        for (int i = 0; i < 5; i++) Kutu("JantKolu", Beyaz, t, Quaternion.Euler(0, i * 72, 0) * V(0, 0.46f, 0.32f), V(0.13f, 0.06f, 0.6f), V(0, i * 72, 0));
        Parca("Bijon", Silindir, Malzeme(Kirmizi), t, V(0, 0.44f, 0), V(0.3f, 0.12f, 0.3f));
    }

    /// <summary>Elle boyanmış yarış kaskı; yüzü +Z'ye bakar, ortası sıfır noktasında.</summary>
    static void Kask(Transform t)
    {
        t.localScale = V(1.16f, 1.16f, 1.3f);
        Vector2 P(float r, float y) => new Vector2(r, y);
        Parca("Kabuk", Donel("KaskKabuk", 20, 0, P(0.78f, -1f), P(1f, -0.75f), P(1.1f, -0.2f), P(1.08f, 0.35f), P(0.86f, 0.8f), P(0.48f, 1.05f), P(0, 1.13f)), Malzeme(Beyaz, 0.6f), t, Vector3.zero, Vector3.one);
        // Tepedeki boya dilimleri, alnın üstünden enseye
        Color[] c = { Pembe, Turuncu, Sari, Turkuaz, Mavi, Mor };
        for (int i = 0; i < 12; i++)
            Parca("BoyaliDilim", Dilim("KaskDilim" + i, i * 30, i * 30 + 30, 2, P(1.095f, 0.42f - i % 2 * 0.1f), P(0.88f, 0.82f), P(0.5f, 1.075f), P(0.16f, 1.13f)), Malzeme(c[i % 6], 0.6f), t, Vector3.zero, Vector3.one);
        // Vizör ve çevresindeki siyah lastik
        Parca("VizorLastigi", Dilim("KaskVizorLastigi", 14, 166, 14, P(1.12f, -0.3f), P(1.135f, 0f), P(1.125f, 0.36f), P(1.06f, 0.5f)), Malzeme(Siyah), t, Vector3.zero, Vector3.one);
        Parca("Vizor", Dilim("KaskVizor", 20, 160, 14, P(1.145f, -0.2f), P(1.16f, 0f), P(1.145f, 0.32f)), Malzeme(Hex("2B4F8F"), 0.85f), t, Vector3.zero, Vector3.one);
        Parca("VizorParilti", Dilim("KaskVizorParilti", 108, 138, 3, P(1.17f, 0.08f), P(1.165f, 0.24f)), Malzeme(Hex("A9D4FA"), 0.85f), t, Vector3.zero, Vector3.one);
        // Çene
        Parca("Cene", Dilim("KaskCene", 30, 150, 10, P(0.9f, -0.98f), P(1.2f, -0.82f), P(1.24f, -0.45f), P(1.1f, -0.28f)), Malzeme(Pembe, 0.6f), t, Vector3.zero, Vector3.one);
        for (int i = -1; i <= 1; i++) Kutu("HavaDeligi", Siyah, t, V(i * 0.3f, -0.62f, 1.2f - 0.05f * i * i), V(0.2f, 0.14f, 0.1f), V(0, i * 15, 0));
        foreach (float s in new[] { -1f, 1f }) Parca("VizorVidasi", Silindir, Malzeme(Sari, 0.5f), t, V(1.06f * s, 0.08f, 0.24f), V(0.34f, 0.1f, 0.34f), V(0, 0, -90 * s));
    }
}
