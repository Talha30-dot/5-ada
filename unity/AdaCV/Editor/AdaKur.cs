using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Atolye;

/// <summary>Bir adayı kurar: zemin, tema süsleri, tabelalar, iskele, sis ve koruyucu.</summary>
public static class AdaKur
{
    public const float Yukselti = 1.2f;
    const float Ust = 1.6f;   // ada yüzeyinin yüksekliği
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // Adanın yerel +Z yönü dünyanın ortasına, yani gemiye ve kameraya bakar.
    public static Ada Kur(KisiVerisi veri, Vector3 konum, Transform ebeveyn)
    {
        var kok = Grup("Ada_" + veri.ad, ebeveyn, konum);
        kok.rotation = Quaternion.LookRotation(-konum);
        var ada = kok.gameObject.AddComponent<Ada>();
        ada.veri = veri;

        var kara = ada.kara = Grup("Kara", kok);   // denizden yükselen her şey bunun altında

        var zemin = Grup("Zemin", kara);
        Parca("Kumsal", Donel("Kumsal", 22, 0.05f, new Vector2(16f, -2.5f), new Vector2(14.2f, 0.5f), new Vector2(12.6f, 1.15f)), Malzeme(Kum), zemin, V(0, 0, 0), Vector3.one);
        Color yuzey = veri.ozelZemin ? veri.zeminRengi : veri.tema == AdaTemasi.Sehir ? Hex("B9C0C4") : veri.tema == AdaTemasi.Teknoloji ? Hex("5B6B8C") : veri.tema == AdaTemasi.Muzik ? Hex("D79AB4") : Cim;
        Parca("Yuzey", Donel("Yuzey", 18, 0.03f, new Vector2(12.4f, 0.9f), new Vector2(11.6f, Ust)), Malzeme(yuzey), zemin, Vector3.zero, Vector3.one);
        for (int i = 0; i < 9; i++)
        {
            float a = (60 + i * 30) * Mathf.Deg2Rad, b = 1.6f + 1.1f * Mathf.Abs(Mathf.Sin(i * 2.4f));
            Parca("Kaya", Tas, Malzeme(Kaya), zemin, V(Mathf.Sin(a) * 13.4f, 0, Mathf.Cos(a) * 13.4f), V(b, b * 1.1f, b), V(0, i * 47, 0));
        }

        var iskele = Grup("Iskele", kara);
        for (int i = 0; i < 8; i++) Kutu("Tahta", i % 2 == 0 ? Ahsap : Hex("B87A4B"), iskele, V(0, 1.25f, 11.5f + i * 0.95f), V(2.6f, 0.18f, 0.85f));
        foreach (float x in new[] { -1.2f, 1.2f })
            foreach (float z in new[] { 13f, 15.6f, 18.2f }) Parca("Direk", Silindir, Malzeme(KoyuAhsap), iskele, V(x, -1.5f, z), V(0.3f, 3.4f, 0.3f));

        var sus = Grup("Tema_" + veri.tema, kara, V(0, Ust, 0));
        var koseler = new List<(Transform kok, Transform govde)>();   // kendi süsü olan eşyalar
        // Dosya kimliği, CV'deki görünen ad değişse bile sabit kalır.
        bool talha = veri.name == "2_Talha" && veri.tema == AdaTemasi.Sehir;
        bool mert = veri.name == "4_Mert" && veri.tema == AdaTemasi.Doga;
        bool halis = veri.tema == AdaTemasi.Halis;
        Color ana = halis ? Hex("D5001C") : talha ? Hex("09847D") : veri.renk;
        Color ikinci = mert ? Hex("FFBF27") : Hex("F7F7F5");
        var merkez = Platform(sus, ana, ikinci, halis);
        if (halis) koseler = HalisAdasi.Kur(merkez);
        else
        {
            Bayraklar(sus, ana, ikinci);
            // Köşeleri iç çime sığdır, çevredeki hareketli şeridi boş bırak.
            var dekor = Grup("Dekor", merkez, V(0, 0.02f, talha ? 0.85f : 1.2f));
            float olcek = mert ? 0.6f : talha ? 0.65f : 0.69f;
            dekor.localScale = V(olcek, mert ? 0.79f : 0.82f, olcek);
            if (talha) koseler = KisiselAdalar.Talha(dekor);
            else if (mert) koseler = KisiselAdalar.Mert(dekor);
            else switch (veri.tema)
            {
                case AdaTemasi.Teknoloji: Teknoloji(dekor, veri.renk); break;
                case AdaTemasi.Sehir: Sehir(dekor, veri.renk); break;
                case AdaTemasi.Spor: Spor(dekor, veri.renk); break;
                case AdaTemasi.Doga: Doga(dekor, veri.renk); break;
                case AdaTemasi.Muzik: Muzik(dekor, veri.renk); break;
            }
            Tur(merkez, ana, ikinci, veri.tema);
        }

        Karakter(veri, kara);
        Tabelalar(ada, kara);
        Esyalar(ada, kara, koseler);

        // İsim yazısı
        ada.isim = Grup("Isim", kok, V(0, 15.5f, 0));
        Yazi3D(veri.ad.ToUpper(new System.Globalization.CultureInfo("tr-TR")), Lacivert, ada.isim, Vector3.zero, 0.3f);

        // Ada yükselince yanan iskele işareti
        ada.iskeleNoktasi = Grup("IskeleNoktasi", kok, V(0, 0, 21));
        var isaret = Grup("IskeleIsareti", kok, V(0, 5.5f, 20));
        var ok = Parca("Ok", Koni, Malzeme(Vurgu, 0.1f, 0.6f), isaret, Vector3.zero, V(2.2f, 2.6f, 2.2f), V(180, 0, 0));
        ok.AddComponent<Donen>().salinim = 0.6f;
        ada.iskeleIsareti = isaret.gameObject;

        // Koruyucu yenilene kadar adanın yerini gösteren sis. Sahne düzenlenirken adayı örtmesin diye kapalı durur.
        ada.sis = Grup("Sis", kok);
        for (int i = 0; i < 22; i++)
        {
            float a = i * 137.5f * Mathf.Deg2Rad, r = 17f * Mathf.Sqrt(i / 21f), b = 8.5f + 3.5f * Mathf.Abs(Mathf.Sin(i * 1.7f));
            Parca("Bulut", Kure, Malzeme(i % 3 == 0 ? Hex("DCEAEE") : Hex("F3F8F9")), ada.sis, V(Mathf.Sin(a) * r, 1.2f + (1 - r / 17f) * 4f + i % 3, Mathf.Cos(a) * r), V(b, b * 0.55f, b), V(0, i * 40, 0));
        }
        ada.sis.gameObject.SetActive(false);

        ada.koruyucu = KoruyucuKur.Kur(ada);
        return ada;
    }

    // Her adada aynı set, Halis'in arabası için daha geniş asfalt.
    static Transform Platform(Transform t, Color ana, Color ikinci, bool halis)
    {
        var merkez = Grup("Merkez", t, V(0, Yukselti, -2.2f));
        Parca("SetDuvari", Donel("PistSetDuvari", 48, 0, new Vector2(8.95f, -Yukselti - 0.6f), new Vector2(8.85f, -0.12f)), Malzeme(Kaya), merkez, Vector3.zero, Vector3.one);
        Parca("SetUstu", Donel("PistSetUstu", 48, 0, new Vector2(8.95f, -0.12f), new Vector2(8.95f, 0)), Malzeme(Cim), merkez, Vector3.zero, Vector3.one);
        float ic = halis ? 5.9f : 6.75f;
        string tip = halis ? "Pist" : "Yol";
        Parca("Asfalt", Halka(tip + "Asfalt", ic, 8.5f, 48), Malzeme(Hex("4A4F57")), merkez, V(0, 0.05f, 0), Vector3.one);
        for (int i = 0; i < 2; i++)
        {
            var m = Malzeme(i == 0 ? ana : ikinci);
            Parca("DisBordur", Halka("PistDisBordur" + i, 8.5f, 8.8f, 72, 2, i), m, merkez, V(0, 0.09f, 0), Vector3.one);
            Parca("IcBordur", Halka(tip + "IcBordur" + i, ic - 0.3f, ic, 48, 2, i), m, merkez, V(0, 0.09f, 0), Vector3.one);
        }
        return merkez;
    }

    static void Bayraklar(Transform t, Color ana, Color ikinci)
    {
        foreach (int yon in new[] { -1, 1 })
        {
            var b = Grup("Bayrak", t, V(yon * 10f, 0, 1.5f));
            Parca("Direk", Silindir, Malzeme(Yelken), b, Vector3.zero, V(0.22f, 7.5f, 0.22f));
            for (int i = 0; i < 5; i++)
                Kutu("Serit", i % 2 == 0 ? ana : ikinci, b, V(0.31f + i * 0.52f, 6.6f, 0), V(0.52f, 1.7f, 0.1f));
        }
    }

    static void Tur(Transform merkez, Color ana, Color ikinci, AdaTemasi tema)
    {
        var tur = Grup("Tur", merkez);
        var donus = tur.gameObject.AddComponent<Donen>();
        donus.hiz = V(0, 30, 0);
        donus.salinim = 0;
        var t = Grup("Simge", tur, V(0, 0.82f, 7.62f));
        if (tema == AdaTemasi.Sehir)
        {
            // Küçük devriye robotu
            Kutu("Robot", Yelken, t, Vector3.zero, V(1.65f, 1.15f, 1.12f));
            Kutu("Vizor", Lacivert, t, V(0, 0, 0.57f), V(1.43f, 0.73f, 0.08f));
            foreach (int yon in new[] { -1, 1 })
            {
                Kutu("Goz", Hex("54FBE0"), t, V(yon * 0.36f, 0, 0.63f), V(0.17f, 0.32f, 0.05f));
                Kutu("Kulak", ana, t, V(yon * 0.91f, 0, 0), V(0.24f, 0.62f, 0.6f));
            }
            Kutu("Anten", Metal, t, V(0, 0.76f, 0), V(0.08f, 0.4f, 0.08f));
            Parca("Isik", Kure, Malzeme(Vurgu), t, V(0, 1, 0), Vector3.one * 0.32f);
        }
        else if (tema == AdaTemasi.Muzik)
        {
            Parca("Nota", Kure, Malzeme(Vurgu), t, V(-0.3f, -0.2f, 0), V(1.2f, 0.85f, 0.8f));
            Kutu("Sap", Vurgu, t, V(0.2f, 0.4f, 0), V(0.22f, 1.45f, 0.23f));
            Kutu("Kuyruk", Vurgu, t, V(0.54f, 0.97f, 0), V(0.8f, 0.3f, 0.25f), V(0, 0, -22));
        }
        else
        {
            var yuvarlan = t.gameObject.AddComponent<Donen>();
            yuvarlan.hiz = V(0, 0, -300);
            yuvarlan.salinim = 0;
            Parca("Top", Kure, Malzeme(ikinci), t, Vector3.zero, Vector3.one * 1.56f);
            foreach (var yon in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back })
                Parca("Benek", Kure, Malzeme(ana), t, yon * 0.65f, V(0.57f, 0.57f, 0.57f));
        }
    }

    static void Karakter(KisiVerisi veri, Transform kok)
    {
        if (veri.karakterModeli == null) return;
        var g = (GameObject)PrefabUtility.InstantiatePrefab(veri.karakterModeli);
        g.name = "Karakter";
        g.transform.SetParent(kok, false);
        g.transform.localPosition = V(0, Ust, 1.2f);
        Oturt(g, 4f, false, kok.position.y + Ust);
        if (veri.karakterAnimasyonu != null)
        {
            var an = g.GetComponentInChildren<Animator>();
            if (an == null) an = g.AddComponent<Animator>();
            an.runtimeAnimatorController = veri.karakterAnimasyonu;
            an.applyRootMotion = false;
        }
    }

    /// <summary>Modeli istenen boya getirir ve ayağını verilen yüksekliğe bastırır. enBuyuk: boy yerine en uzun kenar ölçülür.</summary>
    static void Oturt(GameObject g, float boy, bool enBuyuk, float zemin)
    {
        var rs = g.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds Sinir() { var s = rs[0].bounds; foreach (var r in rs) s.Encapsulate(r.bounds); return s; }
        Vector3 b = Sinir().size;
        g.transform.localScale *= boy / Mathf.Max(0.01f, enBuyuk ? Mathf.Max(b.x, b.y, b.z) : b.y);
        g.transform.position += Vector3.up * (zemin - Sinir().min.y);
    }

    // Eşyalar kumsalda, iskelenin iki yanında durur; tabelaların önünü kapatmaz.
    // Temanın hazır köşesi varsa eşya kumsala konmaz, cümlesi o köşede çıkar.
    static void Esyalar(Ada ada, Transform kok, List<(Transform kok, Transform govde)> koseler)
    {
        float[] acilar = { 21f, -21f, 43f, -43f };
        for (int i = 0; i < Mathf.Min(acilar.Length, ada.veri.esyalar.Count); i++)
        {
            if (i < koseler.Count)
            {
                var k = koseler[i].kok.gameObject.AddComponent<Esya>();
                k.ada = ada;
                k.sira = i;
                k.govde = koseler[i].govde;
                continue;
            }
            var veri = ada.veri.esyalar[i];
            var t = Grup("Esya_" + veri.ad, kok, Quaternion.Euler(0, acilar[i], 0) * V(0, 1.05f, 12.7f), V(0, acilar[i] * 0.5f, 0));
            var e = t.gameObject.AddComponent<Esya>();
            e.ada = ada;
            e.sira = i;
            e.govde = Grup("Govde", t);
            if (veri.model != null)
            {
                var g = (GameObject)PrefabUtility.InstantiatePrefab(veri.model);
                g.transform.SetParent(e.govde, false);
                Oturt(g, 1.9f, true, t.position.y);
            }
            else Sandik(e.govde, ada.veri.renk);
            var c = t.gameObject.AddComponent<BoxCollider>();
            c.center = V(0, 0.95f, 0);
            c.size = V(2.1f, 1.9f, 1.9f);
        }
    }

    static void Sandik(Transform t, Color renk)
    {
        Kutu("Govde", Ahsap, t, V(0, 0.45f, 0), V(1.7f, 0.9f, 1.1f));
        Kutu("Kapak", KoyuAhsap, t, V(0, 1.08f, 0), V(1.8f, 0.36f, 1.2f));
        foreach (float x in new[] { -0.6f, 0.6f }) Kutu("Kusak", renk, t, V(x, 0.64f, 0), V(0.18f, 1.3f, 1.26f));
        Kutu("Kilit", Vurgu, t, V(0, 0.85f, 0.6f), V(0.32f, 0.38f, 0.12f));
    }

    static void Tabelalar(Ada ada, Transform kok)
    {
        int n = Mathf.Min(5, ada.veri.bolumler.Count);
        ada.tabelalar = new Istasyon[n];
        for (int i = 0; i < n; i++)
        {
            float a = ((n - 1) * 0.5f - i) * 27f;   // +X kameranın solunda kalır: ilk bölüm solda
            Vector3 yer = Quaternion.Euler(0, a, 0) * V(0, 0, 10f) + V(0, Ust, -1.5f);
            var t = Grup("Tabela_" + ada.veri.bolumler[i].baslik, kok, yer, V(0, a * 0.5f, 0));
            var ist = t.gameObject.AddComponent<Istasyon>();
            ist.ada = ada;
            ist.bolum = i;
            ada.tabelalar[i] = ist;
            Parca("Taban", Silindir, Malzeme(ada.veri.renk), t, Vector3.zero, V(2.6f, 0.3f, 2.6f));
            foreach (float x in new[] { -1.2f, 1.2f }) Kutu("Ayak", KoyuAhsap, t, V(x, 0.9f, 0), V(0.22f, 1.8f, 0.22f));
            Kutu("Cerceve", KoyuAhsap, t, V(0, 2f, -0.06f), V(4.3f, 1.5f, 0.2f));
            Kutu("Levha", Yelken, t, V(0, 2f, 0.06f), V(4f, 1.2f, 0.2f));
            var yazi = Yazi3D(ada.veri.bolumler[i].baslik, Lacivert, t, V(0, 2f, 0.2f), 0.075f, V(0, 180, 0));
            // Uzun başlık levhaya sığsın
            int harf = ada.veri.bolumler[i].baslik.Length;
            if (harf > 11) yazi.characterSize *= 11f / harf;
            ist.yazi = yazi.gameObject;
            ist.ikon = Parca("Isaret", Kristal, Malzeme(Vurgu, 0.1f, 0.4f), t, V(0, 3.6f, 0), V(0.9f, 0.9f, 0.9f)).transform;
            var c = t.gameObject.AddComponent<BoxCollider>();
            c.center = V(0, 1.4f, 0);
            c.size = V(4.3f, 2.8f, 1f);
            // İşaretin kendi alanı ayrı: levhanın üstündeki boşluktan arkadaki eşya seçilebilsin
            var ci = t.gameObject.AddComponent<BoxCollider>();
            ci.center = V(0, 3.6f, 0);
            ci.size = V(1f, 1.2f, 1f);
        }
    }

    // ---- Temalar (zemin y = 0, tabelalar önde; süsler z < 2) ----
    static void Teknoloji(Transform t, Color renk)
    {
        var e = Grup("Ekran", t, V(0, 0, -4));
        Kutu("Ayak", Metal, e, V(0, 0.8f, 0), V(1, 1.6f, 0.6f));
        Kutu("Kasa", Koyu, e, V(0, 4.6f, 0), V(9.4f, 6f, 0.5f));
        Kutu("Cam", Hex("152238"), e, V(0, 4.6f, 0.24f), V(8.8f, 5.4f, 0.1f));
        Color[] satir = { renk, Vurgu, Hex("5FD6C0"), Yelken };
        float[] boy = { 3.2f, 5f, 2.4f, 4.2f, 1.8f, 3.6f, 2.8f };
        for (int i = 0; i < boy.Length; i++)
        {
            float girinti = i % 3 * 0.6f;
            Parca("KodSatiri", Kup, Malzeme(satir[i % 4], 0.1f, 0.7f), e, V(3.9f - girinti - boy[i] / 2, 6.7f - i * 0.68f, 0.32f), V(boy[i], 0.28f, 0.06f));
        }
        for (int i = 0; i < 2; i++)
        {
            var s = Grup("Sunucu", t, V(i == 0 ? -7.6f : 7.6f, 0, -3), V(0, i == 0 ? 25 : -25, 0));
            Kutu("Kabin", Koyu, s, V(0, 2.2f, 0), V(2, 4.4f, 1.8f));
            for (int j = 0; j < 5; j++)
            {
                Kutu("Raf", Metal, s, V(0, 0.7f + j * 0.75f, 0.9f), V(1.7f, 0.45f, 0.1f));
                Parca("Isik", Kup, Malzeme(j % 2 == 0 ? Hex("5FD6C0") : renk, 0.1f, 1), s, V(0.55f, 0.7f + j * 0.75f, 0.98f), V(0.2f, 0.2f, 0.06f));
            }
        }
        var kup = Grup("DonenModel", t, V(5.2f, 4.2f, 0.5f));
        Parca("Kristal", Kristal, Malzeme(renk, 0.5f, 0.25f), kup, Vector3.zero, Vector3.one * 2.4f);
        kup.gameObject.AddComponent<Donen>();
        Parca("Kaide", Silindir, Malzeme(Metal), t, V(5.2f, 0, 0.5f), V(2f, 1.4f, 2f));
        var disli = Grup("Disli", t, V(-5.4f, 2.6f, 0), V(0, 0, 0));
        Parca("Gobek", Silindir, Malzeme(Vurgu), disli, V(0, 0, -0.25f), V(2.6f, 0.5f, 2.6f), V(90, 0, 0));
        Parca("Delik", Silindir, Malzeme(Koyu), disli, V(0, 0, -0.29f), V(1f, 0.58f, 1f), V(90, 0, 0));
        for (int i = 0; i < 8; i++) Kutu("Dis", Vurgu, disli, Quaternion.Euler(0, 0, i * 45) * V(0, 1.45f, 0), V(0.55f, 0.6f, 0.5f), V(0, 0, i * 45));
        disli.gameObject.AddComponent<Donen>().hiz = V(0, 0, 25);
    }


    static void Sehir(Transform t, Color renk)
    {
        float[,] b = { { -7.5f, -3f, 5f }, { -4.6f, -5.5f, 8.5f }, { -1.2f, -4.5f, 6.4f }, { 2.2f, -6f, 10.5f }, { 5.2f, -4.4f, 7f }, { 7.8f, -2f, 4.4f } };
        Color[] c = { Hex("5E7C93"), Lacivert, Hex("C9826B"), Hex("3E5B73"), renk, Hex("7E98A8") };
        for (int i = 0; i < 6; i++)
        {
            var g = Grup("Bina", t, V(b[i, 0], 0, b[i, 1]));
            float h = b[i, 2];
            Kutu("Govde", c[i], g, V(0, h / 2, 0), V(2.5f, h, 2.5f));
            Kutu("Cati", Koyu, g, V(0, h + 0.12f, 0), V(2.7f, 0.25f, 2.7f));
            for (float y = 1.1f; y < h - 0.6f; y += 1.15f)
                foreach (float x in new[] { -0.7f, 0f, 0.7f })
                    Parca("Pencere", Kup, Malzeme((i + (int)(y * 3 + x * 5)) % 3 == 0 ? Hex("DCEBF2") : Hex("FFE29A"), 0.1f, 0.35f), g, V(x, y, 1.26f), V(0.42f, 0.6f, 0.05f));
        }
        var canta = Grup("EvrakCantasi", t, V(5.4f, 0, 1f), V(0, -20, 0));
        Kutu("Govde", KoyuAhsap, canta, V(0, 0.95f, 0), V(3f, 1.9f, 0.9f));
        Kutu("Serit", Vurgu, canta, V(0, 1.1f, 0.46f), V(0.5f, 0.5f, 0.08f));
        Kutu("Sap", Koyu, canta, V(0, 2.25f, 0), V(1.1f, 0.16f, 0.2f));
        foreach (float x in new[] { -0.5f, 0.5f }) Kutu("SapAyak", Koyu, canta, V(x, 2.05f, 0), V(0.16f, 0.4f, 0.2f));
        var goz = Grup("Gozluk", t, V(-5.2f, 0, 1f), V(0, 18, 0));
        foreach (float x in new[] { -1.05f, 1.05f })
        {
            Kutu("Cerceve", Koyu, goz, V(x, 1f, 0), V(1.8f, 1.2f, 0.25f));
            Parca("Cam", Kup, Malzeme(Hex("47606F"), 0.8f), goz, V(x, 1f, 0.1f), V(1.45f, 0.85f, 0.12f));
            Kutu("Sap", Koyu, goz, V(x * 1.8f, 1.35f, -1f), V(0.18f, 0.2f, 2f));
        }
        Kutu("Kopru", Koyu, goz, V(0, 1.25f, 0), V(0.5f, 0.2f, 0.2f));
    }

    static void Spor(Transform t, Color renk)
    {
        // Kale arkasındaki skorbord ve saha aydınlatması.
        var pano = Grup("Skorbord", t, V(0, 5.6f, -7.2f));
        Kutu("Cerceve", renk, pano, Vector3.zero, V(6.8f, 2.9f, 0.4f));
        Kutu("Ekran", Koyu, pano, V(0, 0, 0.21f), V(6.5f, 2.6f, 0.08f));
        foreach (int yon in new[] { -1, 1 })
        {
            Kutu("Destek", Metal, pano, V(yon * 2, -3.5f, 0), V(0.24f, 4.2f, 0.24f));
            string skor = yon > 0 ? "03" : "01";
            Parca("Skor", PikselYazi(skor), Malzeme(yon > 0 ? Vurgu : Yelken), pano,
                V(yon * 1.6f, 0, 0.28f), Vector3.one * 0.32f);
            Kutu("Nokta", Yelken, pano, V(0, yon * 0.39f, 0.28f), Vector3.one * 0.22f);

            var kule = Grup("Projektor", t, V(yon * 5.3f, 0, -6.4f), V(0, -yon * 18, 0));
            Kutu("Direk", Metal, kule, V(0, 3.5f, 0), V(0.26f, 7, 0.26f));
            Kutu("Kasa", Koyu, kule, V(0, 7, 0), V(2.4f, 1.6f, 0.32f));
            for (int i = 0; i < 6; i++)
                Kutu("Lamba", Yelken, kule, V((i%3-1)*0.74f, 6.64f+i/3*0.72f, 0.19f), V(0.61f, 0.61f, 0.1f));
        }
        Kutu("Saha", Yesil, t, V(0, 0.05f, -2.6f), V(13f, 0.12f, 8f));
        foreach (float x in new[] { -6.2f, 0f, 6.2f }) Kutu("Cizgi", Yelken, t, V(x, 0.12f, -2.6f), V(0.18f, 0.04f, 7.4f));
        foreach (float z in new[] { -6.2f, 1f }) Kutu("Cizgi", Yelken, t, V(0, 0.12f, z), V(12.5f, 0.04f, 0.18f));
        var kale = Grup("Kale", t, V(0, 0, -6.4f));
        foreach (float x in new[] { -2.8f, 2.8f }) Kutu("Direk", Yelken, kale, V(x, 1.7f, 0), V(0.25f, 3.4f, 0.25f));
        Kutu("Ust", Yelken, kale, V(0, 3.4f, 0), V(5.85f, 0.25f, 0.25f));
        for (int i = 1; i < 8; i++) Kutu("Ag", Hex("D5E2E6"), kale, V(-2.8f + i * 0.7f, 1.7f, -0.8f), V(0.05f, 3.3f, 0.05f));
        for (int i = 1; i < 5; i++) Kutu("Ag", Hex("D5E2E6"), kale, V(0, i * 0.7f, -0.8f), V(5.6f, 0.05f, 0.05f));
        Parca("Top", Kure, Malzeme(Yelken), t, V(1.7f, 1, -2f), V(2, 1.68f, 2));
        var pota = Grup("Pota", t, V(-7f, 0, -2.6f), V(0, 35, 0));
        Kutu("Direk", Metal, pota, V(0, 2.6f, 0), V(0.35f, 5.2f, 0.35f));
        Kutu("Panya", Yelken, pota, V(0, 5.4f, 0.3f), V(3f, 2f, 0.18f));
        Kutu("Kare", renk, pota, V(0, 5.1f, 0.42f), V(1f, 0.8f, 0.06f));
        Parca("Cember", Silindir, Malzeme(Tehlike), pota, V(0, 4.5f, 1.1f), V(1.3f, 0.14f, 1.3f));
        Parca("BasketTopu", Kure, Malzeme(Hex("E8833A")), t, V(-5f, 0.75f, 0.6f), V(1.4f, 1.18f, 1.4f));
        var k = Grup("Kursu", t, V(6.6f, 0, -1.4f), V(0, -25, 0));
        float[] y = { 1.2f, 1.9f, 0.8f };
        for (int i = 0; i < 3; i++) Kutu("Basamak", i == 1 ? Vurgu : renk, k, V((i - 1) * 1.45f, y[i] / 2, 0), V(1.4f, y[i], 1.5f));
        var kupa = Grup("Kupa", k, V(0, 1.9f, 0));
        Parca("Hazne", Donel("Kupa", 8, 0, new Vector2(0.45f, 0), new Vector2(0.15f, 0.25f), new Vector2(0.15f, 0.6f), new Vector2(0.6f, 0.95f), new Vector2(0.7f, 1.7f)), Malzeme(Vurgu, 0.6f, 0.15f), kupa, Vector3.zero, Vector3.one * 1.1f);
    }

    static void Doga(Transform t, Color renk)
    {
        float[,] a = { { -8.2f, -2f, 1f }, { -6.4f, -5f, 1.35f }, { -3.6f, -7f, 1.1f }, { -1f, -6.4f, 1.5f }, { 2f, -7.4f, 1.2f }, { 4.4f, -5.4f, 1.45f }, { 7f, -4.6f, 1.05f }, { 8.6f, -1f, 0.9f } };
        for (int i = 0; i < 8; i++)
        {
            var g = Grup("Cam", t, V(a[i, 0], 0, a[i, 1]), V(0, i * 31, 0));
            g.localScale = Vector3.one * a[i, 2];
            Parca("Govde", Silindir, Malzeme(KoyuAhsap), g, Vector3.zero, V(0.6f, 1.4f, 0.6f));
            Color c = i % 2 == 0 ? Yesil : Hex("2F7D53");
            Parca("Yaprak", Koni, Malzeme(c), g, V(0, 1f, 0), V(3.4f, 2.4f, 3.4f));
            Parca("Yaprak", Koni, Malzeme(c), g, V(0, 2.3f, 0), V(2.7f, 2.1f, 2.7f), V(0, 20, 0));
            Parca("Yaprak", Koni, Malzeme(c), g, V(0, 3.5f, 0), V(1.9f, 1.9f, 1.9f), V(0, 40, 0));
        }
        var c1 = Grup("Cadir", t, V(-4.4f, 0, -0.6f), V(0, 30, 0));
        Parca("Bez", Donel("Cadir", 4, 0, new Vector2(2.6f, 0), new Vector2(0, 3f)), Malzeme(renk), c1, Vector3.zero, V(1, 1, 1), V(0, 45, 0));
        Parca("Kapi", Donel("CadirKapi", 3, 0, new Vector2(0.8f, 0), new Vector2(0, 1.7f)), Malzeme(Koyu), c1, V(0, 0, 1.35f), V(1, 1, 0.5f), V(-12, 30, 0));
        var at = Grup("KampAtesi", t, V(0.6f, 0, -1.2f));
        for (int i = 0; i < 6; i++) Parca("Tas", Tas, Malzeme(Metal), at, Quaternion.Euler(0, i * 60, 0) * V(0, 0, 1.1f), Vector3.one * 0.7f, V(0, i * 50, 0));
        for (int i = 0; i < 3; i++) Kutu("Odun", KoyuAhsap, at, V(0, 0.3f, 0), V(0.25f, 0.25f, 1.7f), V(0, i * 60, 0));
        var alev = Grup("Alev", at, V(0, 0.4f, 0));
        Parca("Dis", Koni, Malzeme(Hex("F2762E"), 0.1f, 0.8f), alev, Vector3.zero, V(1f, 1.8f, 1f));
        Parca("Ic", Koni, Malzeme(Vurgu, 0.1f, 1f), alev, V(0, 0, 0.2f), V(0.6f, 1.2f, 0.7f));
        var alevDon = alev.gameObject.AddComponent<Donen>(); alevDon.hiz = V(0, 160, 0); alevDon.salinim = 0.08f;
        Parca("Kutuk", Silindir, Malzeme(Ahsap), t, V(3.4f, 0.55f, -0.8f), V(1.1f, 2.6f, 1.1f), V(0, 0, 90));
        Parca("Kaya", Tas, Malzeme(Kaya), t, V(6.4f, 0, 0.4f), V(2.4f, 2.4f, 2.4f));
    }

    static void Muzik(Transform t, Color renk)
    {
        for (int i = 0; i < 2; i++)
        {
            var h = Grup("Hoparlor", t, V(i == 0 ? -5.6f : 5.6f, 0, -4), V(0, i == 0 ? 15 : -15, 0));
            Kutu("Kasa", Koyu, h, V(0, 3.2f, 0), V(3.4f, 6.4f, 2.4f));
            foreach (var (y, r) in new[] { (2.1f, 2.6f), (4.9f, 1.6f) })
            {
                Parca("Halka", Silindir, Malzeme(Metal), h, V(0, y, 1.15f), V(r, 0.15f, r), V(90, 0, 0));
                Parca("Zar", Silindir, Malzeme(renk), h, V(0, y, 1.22f), V(r * 0.75f, 0.15f, r * 0.75f), V(90, 0, 0));
            }
        }
        for (int i = 0; i < 10; i++) Kutu("Tus", Yelken, t, V((i - 4.5f) * 0.78f, 0.3f, -0.6f), V(0.72f, 0.6f, 3f));
        foreach (int i in new[] { 0, 1, 3, 4, 5, 7, 8 }) Kutu("SiyahTus", Koyu, t, V((i - 4f) * 0.78f, 0.65f, -1.2f), V(0.42f, 0.5f, 1.8f));
        for (int i = 0; i < 3; i++)
        {
            var n = Grup("Nota", t, V((i - 1) * 2.4f, 4f + i % 2 * 1.2f, -3.4f));
            Parca("Bas", Kure, Malzeme(i == 1 ? Vurgu : renk), n, Vector3.zero, V(1f, 0.8f, 0.7f), V(0, 0, 20));
            Kutu("Sap", Koyu, n, V(0.42f, 1.1f, 0), V(0.14f, 2.1f, 0.14f));
            Kutu("Kuyruk", Koyu, n, V(0.75f, 1.95f, 0), V(0.8f, 0.3f, 0.14f), V(0, 0, -25));
            var d = n.gameObject.AddComponent<Donen>(); d.hiz = Vector3.zero; d.salinim = 0.4f + i * 0.1f;
        }
        // Davul takımı, hoparlörlerin arasında alçak bir sahnede
        var dv = Grup("Davul", t, V(0, 0, -5.6f));
        Parca("Sahne", Silindir, Malzeme(KoyuAhsap), dv, Vector3.zero, V(7f, 0.5f, 5f));
        Parca("Kasnak", Silindir, Malzeme(renk), dv, V(0, 1.75f, -0.6f), V(2.5f, 1.4f, 2.5f), V(90, 0, 0));
        Parca("Deri", Silindir, Malzeme(Yelken), dv, V(0, 1.75f, 0.76f), V(2.2f, 0.1f, 2.2f), V(90, 0, 0));
        foreach (float s in new[] { -1f, 1f })
        {
            Parca("Tom", Silindir, Malzeme(renk), dv, V(0.75f * s, 3.05f, 0), V(1.3f, 0.7f, 1.3f), V(12, 0, 0));
            Parca("TomDeri", Silindir, Malzeme(Yelken), dv, V(0.75f * s, 3.74f, 0.15f), V(1.2f, 0.08f, 1.2f), V(12, 0, 0));
            Parca("YerDavulu", Silindir, Malzeme(renk), dv, V(2.1f * s, 0.8f, 0.3f), V(1.4f, 1.2f, 1.4f));
            Parca("YerDeri", Silindir, Malzeme(Yelken), dv, V(2.1f * s, 2f, 0.3f), V(1.3f, 0.08f, 1.3f));
            Parca("ZilAyak", Silindir, Malzeme(Metal), dv, V(2.3f * s, 0.5f, -1f), V(0.12f, 4f, 0.12f));
            Parca("Zil", Koni, Malzeme(Vurgu, 0.6f, 0.15f), dv, V(2.3f * s, 4.4f, -1f), V(1.9f, 0.22f, 1.9f), V(14, 0, 0));
        }
        // Gitar, ayağında geriye yaslı
        var gt = Grup("Gitar", t, V(6.5f, 0.25f, 0.4f), V(-12, -18, 0));
        Parca("Alt", Silindir, Malzeme(Hex("D98A3D")), gt, V(0, 1f, 0), V(2f, 0.45f, 2f), V(90, 0, 0));
        Parca("Ust", Silindir, Malzeme(Hex("D98A3D")), gt, V(0, 2.1f, 0), V(1.5f, 0.45f, 1.5f), V(90, 0, 0));
        Parca("Delik", Silindir, Malzeme(Koyu), gt, V(0, 1.75f, 0.02f), V(0.65f, 0.46f, 0.65f), V(90, 0, 0));
        Kutu("Kopru", KoyuAhsap, gt, V(0, 0.75f, 0.48f), V(0.8f, 0.14f, 0.08f));
        Kutu("Sap", KoyuAhsap, gt, V(0, 3.5f, 0.42f), V(0.34f, 2.9f, 0.16f));
        Kutu("Burgu", Koyu, gt, V(0, 5.1f, 0.4f), V(0.55f, 0.7f, 0.16f));
        Kutu("Ayak", Metal, t, V(6.6f, 0.9f, 0f), V(0.18f, 1.8f, 0.18f), V(-25, -18, 0));
        // Mikrofon
        var mk = Grup("Mikrofon", t, V(-5.6f, 0, 0.6f));
        Parca("Taban", Silindir, Malzeme(Koyu), mk, Vector3.zero, V(1.5f, 0.18f, 1.5f));
        Parca("Cubuk", Silindir, Malzeme(Metal), mk, V(0, 0.1f, 0), V(0.14f, 3.6f, 0.14f));
        Parca("Govde", Silindir, Malzeme(Koyu), mk, V(0, 3.5f, -0.1f), V(0.4f, 0.95f, 0.4f), V(35, 0, 0));
        Parca("Bas", Kure, Malzeme(Metal, 0.5f), mk, V(0, 4.4f, 0.52f), Vector3.one * 0.75f);
    }
}
