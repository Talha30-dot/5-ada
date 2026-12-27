using System.Collections.Generic;
using UnityEngine;
using static Atolye;

/// <summary>Berkant'ın adası: Iced Matcha Latte ve kitap köşesi, Galatasaray aslan heykeli,
/// ahşap tamir masası ve Kobe Bryant (#24) basketbol köşesi.
/// Sıra: 0 Matcha ve Kitap, 1 Galatasaray, 2 Tamir Masası, 3 Basketbol.</summary>
public static class BerkantAdasi
{
    static readonly Color Siyah = Hex("181A1F"), Beyaz = Hex("F7F7F5"),
        SutBeyazi = Hex("FAF8F2"), MatchaGecis = Hex("A9D68B"), MatchaYesili = Hex("4E9E38"), MatchaKoyu = Hex("2E6E22"),
        BuzRengi = Hex("EBF9FC"), PlastikCam = Hex("E6F7FC"), KitapCilt = Hex("23456B"), Kurdele = Hex("D63838"),
        GsKirmizi = Hex("A90432"), GsCanliKirmizi = Hex("C8102E"), GsSari = Hex("FDB912"),
        AslanAltin = Hex("E5A124"), AslanAcik = Hex("F2C15A"), AslanYele = Hex("7D1E14"), AslanYeleAcik = Hex("A32E1D"),
        AcikCam = Hex("E4BA82"), Celik = Hex("C8D3DC"), KoyuCelik = Hex("4A5560"), SapKirmizi = Hex("C83E2B"),
        Parke = Hex("C98345"), LakersSari = Hex("FDB927"), LakersMor = Hex("552583"), KoyuTen = Hex("4A2E1B"), TopTuruncu = Hex("E6601A");

    const float Yukselti = 1.15f;   // köşeler tabelaların arkasında kaybolmasın diye yükseltili terasta durur
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // Kameradan bakınca +X soldadır, +Z öndedir.
    public static List<(Transform kok, Transform govde)> Kur(Transform t)
    {
        var merkez = Grup("Merkez", t, V(0, Yukselti, -2.2f));
        Parca("SetDuvari", Donel("BerkantSetDuvari", 48, 0, new Vector2(8.85f, -Yukselti - 0.6f), new Vector2(8.75f, -0.12f)), Malzeme(Kaya), merkez, Vector3.zero, Vector3.one);
        Parca("SetUstu", Donel("BerkantSetUstu", 48, 0, new Vector2(8.85f, -0.12f), new Vector2(8.85f, 0)), Malzeme(Cim), merkez, Vector3.zero, Vector3.one);
        return new List<(Transform, Transform)>
        {
            MatchaVeKitap(merkez),
            Galatasaray(merkez),
            TamirMasasi(merkez),
            Basketbol(merkez)
        };
    }

    public static KisiselEsya VarsayilanEsya(int sira)
    {
        switch (sira)
        {
            case 0: return new KisiselEsya { ad = "Iced Matcha Latte ve Kitap", cumle = "Iced matcha latte eşliğinde kitap okumayı çok seviyorum." };
            case 1: return new KisiselEsya { ad = "Galatasaray", cumle = "Tuttuğum takım Galatasaray." };
            case 2: return new KisiselEsya { ad = "Tamir ve Ahşap Atölyesi", cumle = "Tamir işleriyle ve ahşap işçiliğiyle uğraşmayı seviyorum." };
            default: return new KisiselEsya { ad = "Basketbol ve Kobe Bryant", cumle = "Basketbol vazgeçilmezim; idolüm Kobe Bryant." };
        }
    }

    static void Carpisma(Transform t, Vector3 orta, Vector3 boy)
    {
        var c = t.gameObject.AddComponent<BoxCollider>();
        c.center = orta;
        c.size = boy;
    }

    static void Yazi(string yazi, Color renk, Transform t, Vector3 konum, float piksel, Vector3 aci = default)
        => Parca("Yazi_" + yazi, PikselYazi(yazi), Malzeme(renk), t, konum, Vector3.one * piksel, aci);

    // ---- 1. Köşe: Şeffaf bardakta altı beyaz süt, üstü yeşil Iced Matcha Latte ve yanında kitap ----
    static (Transform, Transform) MatchaVeKitap(Transform t)
    {
        var kok = Grup("MatchaVeKitap", t, V(5.55f, 0, 1.35f), V(0, -18, 0));

        // Ahşap okuma sehpası
        Parca("SehpaTaban", Silindir, Malzeme(KoyuAhsap), kok, Vector3.zero, V(1.9f, 0.14f, 1.9f));
        Parca("SehpaAyak", Silindir, Malzeme(KoyuAhsap), kok, V(0, 0.12f, 0), V(0.42f, 1.22f, 0.42f));
        Parca("SehpaTabla", Silindir, Malzeme(Ahsap), kok, V(0, 1.32f, 0), V(3.6f, 0.18f, 3.6f));
        Parca("SehpaKenar", Halka("BerkantSehpaHalka", 1.66f, 1.80f, 24), Malzeme(KoyuAhsap), kok, V(0, 1.505f, 0), Vector3.one);

        var yuva = Grup("UstYuva", kok, V(0, 1.50f, 0));
        var govde = Grup("Govde", yuva);

        // Iced Matcha Latte: altı beyaz süt, üstü yeşil matcha, buzlar, şeffaf plastik bardak ve kubbe kapak
        var bardak = Grup("IcedMatchaLatte", govde, V(-0.68f, 0, 0.18f));
        Parca("SutKatmani", Donel("BerkantMatchaSut", 16, 0, new Vector2(0.40f, 0.05f), new Vector2(0.465f, 0.88f)), Malzeme(SutBeyazi, 0.25f), bardak, Vector3.zero, Vector3.one);
        Parca("GecisKatmani", Donel("BerkantMatchaGecis", 16, 0, new Vector2(0.465f, 0.88f), new Vector2(0.48f, 1.03f)), Malzeme(MatchaGecis, 0.25f), bardak, Vector3.zero, Vector3.one);
        Parca("MatchaKatmani", Donel("BerkantMatchaYesil", 16, 0, new Vector2(0.48f, 1.03f), new Vector2(0.535f, 1.66f)), Malzeme(MatchaYesili, 0.3f), bardak, Vector3.zero, Vector3.one);

        Kutu("Buz1", BuzRengi, bardak, V(0.18f, 1.58f, 0.14f), V(0.24f, 0.22f, 0.24f), V(14, 22, -10));
        Kutu("Buz2", BuzRengi, bardak, V(-0.19f, 1.55f, 0.12f), V(0.22f, 0.22f, 0.22f), V(-12, 40, 16));
        Kutu("Buz3", BuzRengi, bardak, V(0.02f, 1.60f, -0.18f), V(0.23f, 0.21f, 0.23f), V(18, -15, 8));

        Parca("Pipet", Silindir, Malzeme(MatchaKoyu, 0.4f), bardak, V(0.04f, 1.05f, 0f), V(0.11f, 1.45f, 0.11f), V(-5, 0, -8));

        Material seffafPlastik = SaydamMalzeme(PlastikCam, 0.28f, 0.92f);
        Parca("PlastikBardak", Donel("BerkantPlastikBardak", 16, 0, new Vector2(0.44f, 0f), new Vector2(0.59f, 1.76f)), seffafPlastik, bardak, Vector3.zero, Vector3.one);
        Parca("KapakHalkasi", Donel("BerkantBardakAgiz", 16, 0, new Vector2(0.56f, 1.74f), new Vector2(0.63f, 1.77f), new Vector2(0.63f, 1.81f), new Vector2(0.57f, 1.82f)), SaydamMalzeme(Beyaz, 0.45f, 0.9f), bardak, Vector3.zero, Vector3.one);
        Parca("KubbeKapak", Donel("BerkantKubbeKapak", 16, 0, new Vector2(0.59f, 1.81f), new Vector2(0.51f, 2.00f), new Vector2(0.20f, 2.13f)), seffafPlastik, bardak, Vector3.zero, Vector3.one);

        // Yanında kalın ciltli kitap ve kırmızı kurdele ayracı
        var kitap = Grup("Kitap", govde, V(0.72f, 0, 0.05f), V(0, 20, 0));
        Kutu("AltKapak", KitapCilt, kitap, V(0, 0.035f, 0), V(1.42f, 0.07f, 1.88f));
        Kutu("Sayfalar", Yelken, kitap, V(-0.04f, 0.19f, 0), V(1.32f, 0.25f, 1.78f));
        Kutu("UstKapak", KitapCilt, kitap, V(0, 0.345f, 0), V(1.42f, 0.07f, 1.88f));
        Kutu("Sirt", KitapCilt, kitap, V(0.68f, 0.19f, 0), V(0.09f, 0.38f, 1.88f));
        Kutu("KapakCerceveDis", Vurgu, kitap, V(-0.02f, 0.385f, 0.12f), V(0.88f, 0.02f, 0.56f));
        Kutu("KapakCerceveIc", KitapCilt, kitap, V(-0.02f, 0.39f, 0.12f), V(0.74f, 0.02f, 0.42f));
        Kutu("KapakBaslik", Vurgu, kitap, V(-0.02f, 0.395f, 0.12f), V(0.50f, 0.02f, 0.10f));
        Kutu("AyracUst", Kurdele, kitap, V(-0.15f, 0.20f, 0.95f), V(0.14f, 0.03f, 0.20f));
        Kutu("AyracSarkan", Kurdele, kitap, V(-0.15f, 0.09f, 1.05f), V(0.14f, 0.22f, 0.03f), V(-12, 0, 0));

        Carpisma(kok, V(0, 2.0f, 0), V(3.7f, 4.0f, 3.7f));
        return (kok, govde);
    }

    // ---- 2. Köşe: Galatasaray Aslan Heykeli, GALATASARAY 1905 kaidesi ve Sarı-Kırmızı bayrak ----
    static (Transform, Transform) Galatasaray(Transform t)
    {
        var kok = Grup("Galatasaray", t);
        var s = Grup("AslanHeykeli", kok, V(2.35f, 0, -2.75f), V(0, -10, 0));

        // Sarı-kırmızı halkalı kaide
        for (int i = 0; i < 4; i++)
        {
            float r = i == 0 ? 2.6f : 2.2f;
            Parca("Halka", Silindir, Malzeme(i % 2 == 0 ? GsKirmizi : GsSari), s, V(0, i * 0.45f, 0), V(r, 0.45f, r));
        }
        Kutu("LevhaCerceve", GsSari, s, V(0, 0.95f, 1.06f), V(2.74f, 1.28f, 0.12f));
        Kutu("Levha", GsKirmizi, s, V(0, 0.95f, 1.09f), V(2.60f, 1.14f, 0.12f));
        Yazi("GALATASARAY", GsSari, s, V(0, 1.18f, 1.17f), 0.052f);
        Yazi("1905", GsSari, s, V(0, 0.66f, 1.17f), 0.076f);

        var yuva = Grup("AslanYuva", s, V(0, 1.8f, 0));
        var govde = Grup("Govde", yuva);
        var aslan = Grup("Boy", govde);
        aslan.localScale = Vector3.one * 1.15f;
        Aslan(aslan);
        Carpisma(s, V(0, 2.35f, 0), V(3.0f, 4.7f, 2.8f));

        // Sol tarafta parçalı Sarı-Kırmızı Galatasaray bayrağı
        var b = Grup("GalatasarayBayragi", kok, V(9.8f, -Yukselti, 3.4f));
        Parca("Direk", Silindir, Malzeme(Yelken), b, Vector3.zero, V(0.22f, 7.5f, 0.22f));
        Parca("Alem", Kure, Malzeme(GsSari, 0.5f), b, V(0, 7.6f, 0), Vector3.one * 0.36f);
        Kutu("SolUst", GsSari, b, V(0.70f, 7.02f, 0), V(1.3f, 0.85f, 0.1f));
        Kutu("SolAlt", GsCanliKirmizi, b, V(0.70f, 6.17f, 0), V(1.3f, 0.85f, 0.1f));
        Kutu("SagUst", GsCanliKirmizi, b, V(2.00f, 7.02f, 0), V(1.3f, 0.85f, 0.1f));
        Kutu("SagAlt", GsSari, b, V(2.00f, 6.17f, 0), V(1.3f, 0.85f, 0.1f));

        return (kok, govde);
    }

    // Dört ayağı üzerinde göğsü dik duran gür yeleli aslan; ayağı y = 0'da, yüzü +Z'ye bakar.
    static void Aslan(Transform t)
    {
        Kutu("TabanPlaka", AslanYele, t, V(0, 0.04f, -0.05f), V(1.25f, 0.08f, 1.95f));
        Parca("Sagri", Kure, Malzeme(AslanAltin, 0.25f), t, V(0, 0.88f, -0.48f), V(0.92f, 0.95f, 1.05f));
        Parca("Govde", Kure, Malzeme(AslanAltin, 0.25f), t, V(0, 1.02f, -0.05f), V(0.96f, 1.02f, 1.25f), V(-12, 0, 0));
        Parca("Gogus", Kure, Malzeme(AslanAltin, 0.25f), t, V(0, 1.24f, 0.36f), V(1.08f, 1.18f, 0.95f), V(-15, 0, 0));

        foreach (float s in new[] { -1f, 1f })
        {
            Parca("OnBacak", Silindir, Malzeme(AslanAltin, 0.25f), t, V(0.32f * s, 0.06f, 0.44f), V(0.30f, 1.05f, 0.30f));
            Kutu("OnPence", AslanAcik, t, V(0.32f * s, 0.12f, 0.56f), V(0.34f, 0.18f, 0.42f));
            Parca("ArkaUyluk", Kure, Malzeme(AslanAltin, 0.25f), t, V(0.38f * s, 0.72f, -0.52f), V(0.38f, 0.72f, 0.58f), V(18, 0, 0));
            Parca("ArkaBacak", Silindir, Malzeme(AslanAltin, 0.25f), t, V(0.36f * s, 0.06f, -0.56f), V(0.28f, 0.65f, 0.28f));
            Kutu("ArkaPence", AslanAcik, t, V(0.36f * s, 0.12f, -0.44f), V(0.32f, 0.17f, 0.40f));
        }

        // Gür aslan yelesi
        Parca("YeleAna", Kure, Malzeme(AslanYele), t, V(0, 1.72f, 0.36f), V(1.42f, 1.48f, 1.15f));
        Parca("GogusYelesi", Koni, Malzeme(AslanYele), t, V(0, 1.55f, 0.56f), V(1.05f, 1.05f, 0.72f), V(165, 0, 0));
        for (int i = 0; i < 12; i++)
        {
            float a = i * 30f * Mathf.Deg2Rad;
            Color yc = i % 2 == 0 ? AslanYele : AslanYeleAcik;
            Vector3 yon = V(Mathf.Cos(a) * 0.62f, Mathf.Sin(a) * 0.66f, 0);
            Parca("YeleTutam", Kristal, Malzeme(yc), t, V(0, 1.82f, 0.44f) + yon, V(0.42f, 0.56f, 0.44f), V(0, 0, i * 30f - 90f));
        }

        // Baş ve yüz detayları
        Parca("Bas", Kure, Malzeme(AslanAltin, 0.25f), t, V(0, 1.84f, 0.66f), V(0.84f, 0.80f, 0.82f));
        Kutu("BurunUstu", AslanAltin, t, V(0, 1.82f, 0.96f), V(0.34f, 0.24f, 0.36f), V(12, 0, 0));
        Kutu("AltCene", AslanYele, t, V(0, 1.58f, 0.92f), V(0.28f, 0.14f, 0.30f));
        Kutu("BurunUcu", Siyah, t, V(0, 1.84f, 1.13f), V(0.18f, 0.12f, 0.08f));
        foreach (float s in new[] { -1f, 1f })
        {
            Parca("Kulak", Kure, Malzeme(AslanAltin), t, V(0.38f * s, 2.22f, 0.56f), V(0.24f, 0.24f, 0.14f));
            Parca("AgizYan", Kure, Malzeme(AslanAcik), t, V(0.14f * s, 1.72f, 0.98f), V(0.26f, 0.22f, 0.26f));
            Parca("Goz", Kure, Malzeme(GsSari, 0.2f, 0.3f), t, V(0.20f * s, 1.94f, 0.96f), Vector3.one * 0.14f);
            Parca("GozBebegi", Kure, Malzeme(Siyah), t, V(0.20f * s, 1.94f, 1.02f), Vector3.one * 0.08f);
            Kutu("Kas", AslanYele, t, V(0.20f * s, 2.04f, 0.98f), V(0.24f, 0.07f, 0.14f), V(0, 0, -18 * s));
        }

        // Kıvrık kuyruk ve püskülü
        Kutu("KuyrukAlt", AslanAltin, t, V(0, 1.08f, -1.04f), V(0.12f, 0.65f, 0.12f), V(-38, 0, 0));
        Kutu("KuyrukUst", AslanAltin, t, V(0, 1.52f, -1.22f), V(0.11f, 0.55f, 0.11f), V(12, 0, 0));
        Parca("KuyrukPuskul", Kristal, Malzeme(AslanYele), t, V(0, 1.84f, -1.16f), V(0.26f, 0.38f, 0.26f));
    }

    // ---- 3. Köşe: Ahşap Tamir Masası (üstünde çekiç, çiviler, kesilen kalas ve el testeresi) ----
    static (Transform, Transform) TamirMasasi(Transform t)
    {
        var kok = Grup("TamirMasasi", t, V(-5.55f, 0, 1.35f), V(0, 18, 0));

        // Marangoz tezgâhı ve mengenesi
        foreach (float x in new[] { -1.55f, 1.55f })
            foreach (float z in new[] { -0.75f, 0.75f })
                Kutu("Ayak", KoyuAhsap, kok, V(x, 0.70f, z), V(0.24f, 1.40f, 0.24f));
        Kutu("AltRaf", Ahsap, kok, V(0, 0.35f, 0), V(3.1f, 0.10f, 1.45f));
        foreach (float x in new[] { -1.55f, 1.55f }) Kutu("YanKayit", KoyuAhsap, kok, V(x, 0.38f, 0), V(0.16f, 0.16f, 1.5f));
        Kutu("Tabla", Ahsap, kok, V(0, 1.50f, 0), V(3.75f, 0.22f, 2.05f));
        Kutu("TablaKenar", KoyuAhsap, kok, V(0, 1.50f, 1.03f), V(3.77f, 0.22f, 0.08f));

        Kutu("MengeneSabit", KoyuCelik, kok, V(-1.25f, 1.48f, 1.12f), V(0.62f, 0.24f, 0.14f));
        Kutu("MengeneHareketli", KoyuCelik, kok, V(-1.25f, 1.48f, 1.32f), V(0.62f, 0.24f, 0.12f));
        Parca("MengeneMil", Silindir, Malzeme(Celik, 0.6f), kok, V(-1.25f, 1.48f, 1.08f), V(0.10f, 0.42f, 0.10f), V(90, 0, 0));
        Parca("MengeneKol", Silindir, Malzeme(Celik, 0.6f), kok, V(-1.50f, 1.48f, 1.46f), V(0.07f, 0.50f, 0.07f), V(0, 0, -90));

        var yuva = Grup("UstYuva", kok, V(0, 1.61f, 0));
        var govde = Grup("Govde", yuva);

        // Kesilen ahşap kalas
        var kalas = Grup("AhsapKalas", govde, V(-0.75f, 0.12f, -0.15f), V(0, -6, 0));
        Kutu("KalasSol", AcikCam, kalas, V(0.46f, 0, 0), V(0.86f, 0.24f, 0.78f));
        Kutu("KalasSag", AcikCam, kalas, V(-0.46f, 0, 0), V(0.86f, 0.24f, 0.78f));
        Kutu("KesimIzi", KoyuAhsap, kalas, V(0, -0.04f, 0), V(0.06f, 0.16f, 0.79f));

        // Ahşap kesme el testeresi (dişli çelik pala ve kavrama kabzası)
        var testere = Grup("ElTesteresi", govde, V(-0.30f, 0.38f, 0.20f), V(0, 12, -14));
        Material parlakCelik = Malzeme(Celik, 0.7f);
        Parca("Pala", Kup, parlakCelik, testere, V(-0.35f, 0, 0), V(1.45f, 0.32f, 0.04f));
        Parca("PalaUc", Kup, parlakCelik, testere, V(-1.05f, -0.03f, 0), V(0.22f, 0.24f, 0.04f), V(0, 0, 12));
        for (int i = 0; i < 9; i++)
            Parca("TestereDis", Kup, parlakCelik, testere, V(0.25f - i * 0.15f, -0.17f, 0), V(0.09f, 0.09f, 0.04f), V(0, 0, 45));
        Kutu("KabzaUst", SapKirmizi, testere, V(0.48f, 0.14f, 0), V(0.42f, 0.11f, 0.12f));
        Kutu("KabzaAlt", SapKirmizi, testere, V(0.48f, -0.14f, 0), V(0.42f, 0.11f, 0.12f));
        Kutu("KabzaOn", SapKirmizi, testere, V(0.32f, 0, 0), V(0.12f, 0.38f, 0.12f));
        Kutu("KabzaArka", SapKirmizi, testere, V(0.64f, 0, 0), V(0.11f, 0.38f, 0.12f));

        // Tırnaklı marangoz çekici
        var cekic = Grup("Cekic", govde, V(0.95f, 0.08f, 0.18f), V(0, -32, 0));
        Parca("Sap", Silindir, Malzeme(AcikCam), cekic, V(0, 0.06f, -0.55f), V(0.13f, 1.10f, 0.13f), V(90, 0, 0));
        Kutu("CekicGobek", KoyuCelik, cekic, V(0, 0.08f, 0.52f), V(0.32f, 0.22f, 0.24f));
        Parca("VurusBasi", Silindir, parlakCelik, cekic, V(0.14f, 0.08f, 0.52f), V(0.24f, 0.20f, 0.24f), V(0, 0, -90));
        foreach (float z in new[] { 0.45f, 0.59f })
            Kutu("SokmeTirnagi", Celik, cekic, V(-0.26f, 0.11f, z), V(0.26f, 0.08f, 0.08f), V(0, 0, -18));

        // Kalasa çakılı dik çiviler ve masadaki yedek çiviler
        Vector3[] dikCiviler = { V(-0.95f, 0.24f, -0.10f), V(-0.55f, 0.24f, -0.24f), V(-1.18f, 0.24f, -0.26f) };
        for (int i = 0; i < dikCiviler.Length; i++)
        {
            var cv = Grup("CakiliCivi", govde, dikCiviler[i], V(i == 1 ? 8 : -4, 0, i * 6 - 6));
            Parca("Govde", Silindir, parlakCelik, cv, Vector3.zero, V(0.055f, 0.28f, 0.055f));
            Parca("Bas", Silindir, parlakCelik, cv, V(0, 0.27f, 0), V(0.16f, 0.035f, 0.16f));
        }
        for (int i = 0; i < 3; i++)
        {
            var cv = Grup("YedekCivi", govde, V(0.32f + i * 0.15f, 0.04f, -0.35f + (i % 2) * 0.12f), V(90, 20 + i * 28, 0));
            Parca("Govde", Silindir, parlakCelik, cv, Vector3.zero, V(0.05f, 0.34f, 0.05f));
            Parca("Bas", Silindir, parlakCelik, cv, V(0, 0.33f, 0), V(0.15f, 0.035f, 0.15f));
        }

        Carpisma(kok, V(0, 1.45f, 0), V(3.9f, 2.9f, 2.4f));
        return (kok, govde);
    }

    // ---- 4. Köşe: Basketbol sahası, pota ve arkası dönük Kobe Bryant (#24 Lakers forması, elinde basket topu) ----
    static (Transform, Transform) Basketbol(Transform t)
    {
        var kok = Grup("Basketbol", t, V(-2.35f, 0, -2.2f), V(0, 8, 0));

        // Parke saha zemini ve çizgileri
        Kutu("ParkeSaha", Parke, kok, V(0, 0.03f, -1.2f), V(3.6f, 0.06f, 4.6f));
        Kutu("ArkaCizgi", Beyaz, kok, V(0, 0.065f, -3.35f), V(3.4f, 0.02f, 0.10f));
        foreach (float s in new[] { -1f, 1f }) Kutu("YanCizgi", Beyaz, kok, V(1.65f * s, 0.065f, -1.2f), V(0.10f, 0.02f, 4.4f));
        Parca("Yay", Halka("BerkantBasketYay", 1.25f, 1.36f, 24), Malzeme(Beyaz), kok, V(0, 0.07f, -1.8f), Vector3.one);

        // Basketbol potası (kameraya +Z yönüne bakar)
        var pota = Grup("Pota", kok, V(0, 0, -3.3f));
        Parca("Direk", Silindir, Malzeme(Koyu), pota, Vector3.zero, V(0.26f, 4.4f, 0.26f));
        Kutu("Boyun", Koyu, pota, V(0, 4.25f, 0.32f), V(0.22f, 0.22f, 0.65f));
        Kutu("PanyaCerceve", LakersMor, pota, V(0, 4.45f, 0.62f), V(2.75f, 1.78f, 0.10f));
        Kutu("Panya", Beyaz, pota, V(0, 4.45f, 0.65f), V(2.58f, 1.62f, 0.10f));
        Kutu("NisanDis", LakersMor, pota, V(0, 4.24f, 0.71f), V(0.92f, 0.70f, 0.03f));
        Kutu("NisanIc", Beyaz, pota, V(0, 4.24f, 0.72f), V(0.76f, 0.54f, 0.03f));
        Parca("Cember", Halka("BerkantCember", 0.48f, 0.58f, 20), Malzeme(TopTuruncu, 0.4f), pota, V(0, 3.88f, 1.24f), Vector3.one);
        Kutu("CemberBag", TopTuruncu, pota, V(0, 3.88f, 0.72f), V(0.18f, 0.08f, 0.14f));
        for (int i = 0; i < 10; i++)
        {
            float a = i * 36f * Mathf.Deg2Rad;
            Vector3 ust = V(Mathf.Cos(a) * 0.50f, 3.86f, 1.24f + Mathf.Sin(a) * 0.50f);
            Vector3 alt = V(Mathf.Cos(a + 0.35f) * 0.34f, 3.32f, 1.24f + Mathf.Sin(a + 0.35f) * 0.34f);
            Vector3 fark = alt - ust;
            var ip = Kutu("FileIp", Beyaz, pota, (ust + alt) * 0.5f, V(0.035f, fark.magnitude, 0.035f));
            ip.transform.localRotation = Quaternion.FromToRotation(Vector3.up, fark.normalized);
        }

        // Kobe Bryant: potaya (-Z) dönük, sırtı (+Z) kameraya bakar; yüzü görünmez
        var yuva = Grup("OyuncuYuva", kok, V(0, 0.06f, 0.15f));
        var govde = Grup("Govde", yuva);
        Basketbolcu(govde);

        Carpisma(kok, V(0, 2.1f, -1.0f), V(3.6f, 4.2f, 4.6f));
        return (kok, govde);
    }

    // Potaya (-Z) bakan, sırtı (+Z) kameraya dönük #24 Kobe Bryant figürü ve sağ elinde basketbol topu.
    static void Basketbolcu(Transform g)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            Kutu("Taban", Beyaz, g, V(0.27f * s, 0.05f, -0.06f), V(0.26f, 0.10f, 0.56f));
            Kutu("Ayakkabi", LakersMor, g, V(0.27f * s, 0.17f, -0.04f), V(0.24f, 0.18f, 0.50f));
            Kutu("AyakkabiTopuk", LakersSari, g, V(0.27f * s, 0.20f, 0.12f), V(0.25f, 0.12f, 0.18f));
            Parca("Corap", Silindir, Malzeme(Beyaz), g, V(0.27f * s, 0.24f, 0.02f), V(0.21f, 0.22f, 0.21f));
            Parca("Bacak", Silindir, Malzeme(KoyuTen), g, V(0.27f * s, 0.44f, 0.02f), V(0.23f, 0.68f, 0.23f));

            Parca("SortPaca", Silindir, Malzeme(LakersSari), g, V(0.27f * s, 1.05f, 0.02f), V(0.42f, 0.48f, 0.42f));
            Parca("SortAltSerit", Silindir, Malzeme(LakersMor), g, V(0.27f * s, 1.04f, 0.02f), V(0.43f, 0.07f, 0.43f));
            Kutu("SortYanSerit", LakersMor, g, V(0.47f * s, 1.34f, 0.02f), V(0.04f, 0.56f, 0.10f));
            Kutu("FormaYanSerit", LakersMor, g, V(0.50f * s, 2.14f, 0.02f), V(0.05f, 0.96f, 0.49f));
            Parca("Omuz", Kure, Malzeme(KoyuTen), g, V(0.58f * s, 2.54f, 0.02f), V(0.32f, 0.32f, 0.32f));
            Parca("Kulak", Kure, Malzeme(KoyuTen), g, V(0.24f * s, 3.00f, 0.01f), V(0.08f, 0.13f, 0.09f));
        }

        Kutu("SortBel", LakersSari, g, V(0, 1.50f, 0.02f), V(0.94f, 0.32f, 0.48f));
        Kutu("Forma", LakersSari, g, V(0, 2.16f, 0.02f), V(1.02f, 1.02f, 0.48f));
        Kutu("YakaSerit", LakersMor, g, V(0, 2.64f, 0.02f), V(0.44f, 0.08f, 0.50f));

        // Sırt yazısı (+Z yönü doğrudan kameraya bakar): BRYANT ve 24
        Yazi("BRYANT", LakersMor, g, V(0, 2.44f, 0.275f), 0.032f);
        Yazi("24", Beyaz, g, V(-0.02f, 2.02f, 0.272f), 0.078f);
        Yazi("24", LakersMor, g, V(0, 2.04f, 0.278f), 0.078f);

        Parca("Boyun", Silindir, Malzeme(KoyuTen), g, V(0, 2.64f, 0.02f), V(0.26f, 0.22f, 0.26f));
        Parca("Bas", Kure, Malzeme(KoyuTen), g, V(0, 3.02f, 0.01f), V(0.48f, 0.54f, 0.50f));

        // Sol kol (+X tarafı)
        Parca("SolUstKol", Silindir, Malzeme(KoyuTen), g, V(0.62f, 2.06f, 0.02f), V(0.21f, 0.52f, 0.21f), V(0, 0, 8));
        Parca("SolOnKol", Silindir, Malzeme(KoyuTen), g, V(0.68f, 1.60f, 0.00f), V(0.18f, 0.48f, 0.18f), V(4, 0, 8));
        Parca("SolBileklik", Silindir, Malzeme(LakersMor), g, V(0.68f, 1.60f, 0.00f), V(0.20f, 0.10f, 0.20f));
        Parca("SolEl", Kure, Malzeme(KoyuTen), g, V(0.69f, 1.50f, -0.01f), V(0.19f, 0.22f, 0.19f));

        // Sağ kol (-X tarafı, mor şut kolluğu ve elinde tuttuğu basketbol topu)
        Parca("SagUstKol", Silindir, Malzeme(KoyuTen), g, V(-0.66f, 2.08f, 0.02f), V(0.21f, 0.50f, 0.21f), V(0, 0, -14));
        Parca("SagKolluk", Silindir, Malzeme(LakersMor), g, V(-0.82f, 1.66f, 0.05f), V(0.20f, 0.46f, 0.20f), V(-4, 0, -20));
        Parca("SagEl", Kure, Malzeme(KoyuTen), g, V(-0.84f, 1.64f, 0.06f), V(0.22f, 0.20f, 0.22f));

        var top = Grup("BasketTopu", g, V(-0.88f, 1.34f, 0.06f), V(12, -20, 15));
        Parca("Kure", Kure, Malzeme(TopTuruncu, 0.3f), top, Vector3.zero, Vector3.one * 0.66f);
        Parca("SeritYatay", Silindir, Malzeme(Siyah), top, V(0, -0.02f, 0), V(0.675f, 0.04f, 0.675f));
        Parca("SeritDikey1", Silindir, Malzeme(Siyah), top, V(-0.02f, 0, 0), V(0.675f, 0.04f, 0.675f), V(0, 0, -90));
        Parca("SeritDikey2", Silindir, Malzeme(Siyah), top, V(0, 0, -0.02f), V(0.675f, 0.04f, 0.675f), V(90, 0, 0));
    }
}
