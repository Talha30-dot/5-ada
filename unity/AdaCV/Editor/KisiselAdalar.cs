using System.Collections.Generic;
using UnityEngine;
using static Atolye;

/// <summary>Ön sırayı tabelalara bırakan kişisel ada maketleri.</summary>
public static class KisiselAdalar
{
    static readonly Color Altin = Hex("FFBF27"), Bordo = Hex("B61735"), Turkuaz = Hex("09847D");
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    static Transform Kose(Transform ada, string ad, float x, float z, Vector3 boy)
    {
        var t = Grup(ad, ada, V(x, 0, z), V(0, -x * 1.7f, 0));
        var c = t.gameObject.AddComponent<BoxCollider>();
        c.center = Vector3.up * boy.y / 2;
        c.size = boy;
        return Grup("Govde", t);
    }

    static void Yuvarlak(Transform t, string ad, Color renk, float y, float cap, float boy)
        => Parca(ad, Silindir, Malzeme(renk), t, V(0, y, 0), V(cap, boy, cap));

    static void Etiket(Transform t, string metin, Color renk, float y, float z, float boy)
        => Yazi3D(metin, renk, t, V(0, y, z), boy, V(0, 180, 0));

    public static List<(Transform, Transform)> Talha(Transform ada)
    {
        var cami = Kose(ada, "Cami", 0, -4.9f, V(8, 8, 5));
        var forma = Kose(ada, "Messi", 6.8f, -1.7f, V(5.3f, 6, 3));
        var ekran = Kose(ada, "Atolye", -6.8f, -1.7f, V(5.6f, 6, 3));
        forma.parent.localScale = ekran.parent.localScale = Vector3.one*0.88f;
        Cami(cami);
        Forma(forma);
        AtolyeKur(ekran);
        Avlu(ada);
        return new() { (cami.parent, cami), (forma.parent, forma), (ekran.parent, ekran) };
    }

    static void Avlu(Transform ada)
    {
        // Sekizgen şadırvan, çini kuşak ve iki kademeli su çanağı.
        var havuz = Grup("Sadirvan", ada, V(0, 0, 1.4f));
        Parca("Mermer", Donel("SadirvanTas", 8, 0, new Vector2(2.3f, 0),
            new Vector2(2.3f, 0.2f), new Vector2(2.1f, 0.35f), new Vector2(2.1f, 0.7f)),
            Malzeme(Yelken), havuz, Vector3.zero, Vector3.one);
        var su = Hex("39CAF2");
        Yuvarlak(havuz, "Su", su, 0.7f, 3.74f, 0.06f);
        Yuvarlak(havuz, "Sutun", Kum, 0.74f, 0.42f, 1.72f);
        for (int kat = 0; kat < 2; kat++)
        {
            float r = 1.05f - kat*0.5f, y = 1.42f + kat*0.98f;
            Parca("Canak", Koni, Malzeme(Turkuaz), havuz, V(0,y,0), V(r*2,0.41f,r*2), V(180,0,0));
            Yuvarlak(havuz, "Yaldiz", Altin, y, 2*r, 0.09f);
            Yuvarlak(havuz, "Su", su, y+0.09f, 1.87f*r, 0.05f);
            for (int i = 0; i < 6; i++)
            {
                var akinti = Grup("Akinti", havuz, V(0,y,0), V(0,60*i,0));
                float boy = kat == 0 ? 0.72f : 0.9f;
                Kutu("Su", su, akinti, V(0,-boy/2+0.08f,r), V(0.07f,boy,0.07f));
            }
        }
        Parca("Fiskiye", Kure, Malzeme(su), havuz, V(0,2.72f,0), V(0.27f,0.54f,0.27f))
            .AddComponent<Donen>().salinim = 0.12f;
        foreach (int yon in new[] { -1, 1 })
        {
            for (int i = 0; i < 4; i++)
            {
                var agac = Grup("Servi", ada, V(yon*(4.7f+i*1.47f), 0, -7.2f+i*0.9f));
                Yuvarlak(agac, "Govde", KoyuAhsap, 0, 0.34f, 1.4f);
                Parca("Tac", Kure, Malzeme(i%2 == 0 ? Hex("19574D") : Hex("368865")),
                    agac, V(0,3.65f,0), V(1.92f,6.1f+i%2*2.3f,1.92f));
            }
            var agacUcu = Grup("Servi", ada, V(yon*9.78f,0,-2.75f));
            Yuvarlak(agacUcu, "Govde", KoyuAhsap, 0, 0.36f, 1.4f);
            Parca("Tac", Kure, Malzeme(Hex("267956")), agacUcu, V(0,2.68f,0), V(1.64f,4.82f,1.64f));
            var bahce = Grup("LaleBahcesi", ada, V(yon*3.64f,0,2.4f), V(0, -yon*30, 0));
            Kutu("Mermer", Yelken, bahce, V(0,0.24f,0), V(1.22f,0.48f,4.75f));
            Kutu("Cali", Hex("267956"), bahce, V(0,0.63f,0), V(1.04f,0.45f,4.6f));
            for (int i = 0; i < 7; i++)
            {
                var c = i%2 == 0 ? Tehlike : Altin;
                Parca("Lale", Kure, Malzeme(c), bahce, V((i%2-0.5f)*0.4f,1.02f,i*0.64f-1.92f), V(0.48f,0.65f,0.48f));
            }
            var f = Grup("Fener", ada, V(yon*2.85f,0,-0.95f));
            Yuvarlak(f, "Direk", Lacivert, 0, 0.15f, 2.4f);
            Yuvarlak(f, "Cam", Hex("FFDA77"), 2.4f, 0.58f, 0.84f);
            Parca("Sapka", Koni, Malzeme(Turkuaz), f, V(0,3.24f,0), V(0.94f,0.63f,0.94f));
        }
    }

    static void Cami(Transform t)
    {
        Kutu("Temel", Kum, t, V(0, 0.23f, 0), V(6.6f, 0.46f, 5.6f));
        for (int i = 0; i < 3; i++)
            Kutu("Basamak", Yelken, t, V(0, 0.08f+i*0.15f, 3.45f-i*0.4f), V(3.2f-i*0.32f,0.16f,0.8f));
        Kutu("Harim", Yelken, t, V(0, 2.2f, 0), V(5.8f, 3.6f, 4.6f));
        Kutu("Silme", Altin, t, V(0, 4, 0), V(6.1f, 0.2f, 4.9f));
        Kutu("Cini", Turkuaz, t, V(0,3.56f,2.34f), V(5.84f,0.49f,0.1f));
        for (int i = -5; i <= 5; i++)
            Kutu("Motif", Yelken, t, V(i*0.51f,3.56f,2.41f), V(0.24f,0.24f,0.05f), V(0,0,45));
        Yuvarlak(t, "Kasnak", Yelken, 4.1f, 4.6f, 0.6f);
        Parca("Kubbe", Donel("AnaKubbe", 20, 0, new Vector2(2.5f, 0), new Vector2(2.35f, 0.8f),
            new Vector2(1.9f, 1.5f), new Vector2(1, 2.1f), new Vector2(0, 2.4f)), Malzeme(Turkuaz), t, V(0, 4.65f, 0), Vector3.one);
        Yuvarlak(t, "Alem", Altin, 7, 0.16f, 0.67f);
        for (int i = 0; i < 13; i++)
        {
            float a = (-135 + i*22.5f) * Mathf.Deg2Rad;
            float r = 0.065f + 0.17f * Mathf.Cos(a/1.6f);
            Kutu("Hilal", Altin, t, V(Mathf.Sin(a)*0.53f, 8.1f-Mathf.Cos(a)*0.53f, 0), V(0.25f,r,0.16f), V(0,0,a*Mathf.Rad2Deg));
        }
        for (int i = -2; i <= 2; i++)
        {
            var renk = i == 0 ? KoyuAhsap : Lacivert;
            float w = i == 0 ? 1.35f : 0.63f;
            Kutu("Kemer", renk, t, V(i*1.08f, i == 0 ? 1.37f : 1.9f, 2.32f), V(w, i == 0 ? 2 : 0.95f, 0.1f));
            Parca("Kavis", Kure, Malzeme(renk), t, V(i*1.08f, 2.36f, 2.32f), V(w,w,0.12f));
            Kutu("Cita", Altin, t, V(i*1.08f, 2, 2.4f), V(0.05f, 1, 0.05f));
        }
        foreach (int yon in new[] { -1, 1 })
        {
            var m = Grup("Minare", t, V(yon*3.55f, 0, -0.75f));
            Yuvarlak(m, "Kaide", Kum, 0, 1.4f, 1.7f);
            Yuvarlak(m, "Gövde", Yelken, 1.7f, 0.87f, 6.4f);
            Yuvarlak(m, "Serefe", Turkuaz, 5.85f, 1.55f, 0.46f);
            Yuvarlak(m, "Korkuluk", Altin, 6.31f, 1.58f, 0.15f);
            Parca("Kulah", Koni, Malzeme(Turkuaz), m, V(0, 8, 0), V(1.2f, 2.45f, 1.2f));
            Yuvarlak(m, "Alem", Altin, 10.2f, 0.13f, 0.6f);
        }
    }

    static void Forma(Transform t)
    {
        // Çerçeveli forma ve Dünya Kupası vitrini.
        Kutu("Cerceve", Altin, t, V(0,3.27f,-0.64f), V(5.62f,6.52f,0.35f));
        Kutu("Kadife", Lacivert, t, V(0,3.27f,-0.42f), V(5.36f,6.26f,0.14f));
        Kutu("Raf", KoyuAhsap, t, V(0,1.2f,0.59f), V(5.7f,0.32f,2.64f));
        Kutu("Kenar", Altin, t, V(0,1.22f,1.94f), V(5.7f,0.12f,0.12f));
        var kupa = Grup("Kupa", t, V(1.98f,1.35f,1.26f));
        Yuvarlak(kupa,"Taban",Turkuaz,0,1.15f,0.32f);
        Parca("Altin", Donel("DunyaKupasi", 10, 0, new Vector2(0.53f,0.29f), new Vector2(0.26f,0.87f),
            new Vector2(0.54f,1.48f)), Malzeme(Altin,0.7f), kupa, Vector3.zero, Vector3.one);
        Parca("Dunya", Kure, Malzeme(Altin,0.7f), kupa, V(0,1.83f,0), Vector3.one*1.24f);
        var top = Grup("ImzaliTop", t, V(-1.9f,2.05f,1.17f));
        FutbolTopu(top);
        top.localScale = Vector3.one*0.8f;
        for (int i = -1; i <= 1; i++)
            Kutu("Yildiz", Altin, t, V(i*0.73f,0.65f,0), V(0.36f,0.36f,0.14f), V(0,0,45));
        Color mavi = Hex("70C7FA");
        foreach (int yon in new[] { -1, 1 })
        {
            Kutu("Kol", mavi, t, V(yon*1.78f, 5.26f, 0), V(1.45f, 1.5f, 0.54f), V(0,0,-yon*27));
            Kutu("Manset", Lacivert, t, V(yon*2.36f, 4.96f, 0), V(0.18f, 1.51f, 0.56f), V(0,0,-yon*27));
        }
        for (int i = -2; i <= 2; i++) Kutu("Forma", i%2 == 0 ? Color.white : mavi, t, V(i*0.59f, 4, 0), V(0.59f, 4.2f, 0.6f));
        Kutu("Yaka", Lacivert, t, V(0, 6.1f, 0), V(1.3f, 0.23f, 0.62f));
        Etiket(t, "MESSI", Lacivert, 5.32f, 0.34f, 0.113f);
        Etiket(t, "10", Lacivert, 3.56f, 0.34f, 0.29f);
    }

    static void AtolyeKur(Transform t)
    {
        Color neon = Hex("49F5CE");
        Kutu("Masa", KoyuAhsap, t, V(0,1.7f,0.64f), V(5.84f,0.34f,3.45f));
        foreach (int yon in new[] { -1, 1 })
            Kutu("Ayak", Lacivert, t, V(yon*2.46f,0.8f,0.64f), V(0.4f,1.6f,2.8f));
        Kutu("Ayak", Koyu, t, V(0,2.18f,0), V(1.1f,0.75f,0.55f));
        Kutu("Klavye", Koyu, t, V(0.35f,1.94f,1.49f), V(3.25f,0.18f,1.17f));
        for (int i = 0; i < 3; i++)
            Kutu("Tuslar", neon, t, V(0.35f,2.05f,1.18f+0.33f*i), V(2.96f,0.06f,0.12f));
        Parca("Fare", Kure, Malzeme(Yelken), t, V(-1.91f,2.03f,1.49f), V(0.58f,0.37f,0.8f));
        var bot = Grup("Asistan", t, V(2.3f,2.94f,1.84f));
        var ucus = bot.gameObject.AddComponent<Donen>();
        ucus.hiz = Vector3.zero;
        ucus.salinim = 0.19f;
        Kutu("Kasa", Yelken, bot, Vector3.zero, V(1.56f,1.24f,1.16f));
        Kutu("Vizor", Lacivert, bot, V(0,0,0.59f), V(1.33f,0.84f,0.08f));
        foreach (int yon in new[] { -1, 1 })
        {
            Kutu("Goz", neon, bot, V(yon*0.32f,0,0.65f), V(0.16f,0.35f,0.05f));
            Kutu("Kulak", Turkuaz, bot, V(yon*0.84f,0,0), V(0.23f,0.65f,0.62f));
        }
        Kutu("Monitor", Lacivert, t, V(0, 4.35f, 0), V(5.6f, 3.9f, 0.65f));
        Kutu("Panel", Hex("111631"), t, V(0, 4.35f, 0.34f), V(5.22f, 3.5f, 0.1f));
        for (int i = 0; i < 3; i++)
            Parca("Dugme", Kure, Malzeme(i == 0 ? Tehlike : i == 1 ? Altin : neon), t, V(2.27f-i*0.33f,5.85f,0.43f), Vector3.one*0.21f);
        Etiket(t, "< AI />", neon, 5.12f, 0.43f, 0.15f);
        for (int i = -1; i <= 1; i++)
        {
            if (i != 0) for (int j = -1; j <= 1; j++)
                Kutu("Bag", Turkuaz, t, V(i*0.66f, 3.57f+j*0.25f, 0.42f), V(1.42f, 0.06f, 0.03f), V(0,0,-i*j*21));
            Parca("Dugum", Kure, Malzeme(neon), t, V(0, 3.57f+i*0.52f, 0.48f), V(0.3f,0.3f,0.2f));
            if (i != 0) Parca("Dugum", Kure, Malzeme(Altin), t, V(i*1.32f, 3.57f, 0.48f), V(0.42f,0.42f,0.2f));
        }
    }

    // Sıra, 4_Mert içindeki kişisel eşyalarla aynıdır.
    public static List<(Transform, Transform)> Mert(Transform ada)
    {
        var saha = Kose(ada, "Galatasaray", 0, -4, V(10, 7, 5));
        for (int i = -4; i <= 4; i++)
            Kutu("Cim", i%2 == 0 ? Yesil : Hex("268C58"), ada, V(i, 0.05f, 0), V(1, 0.1f, 8));
        foreach (int yon in new[] { -1, 1 })
        {
            Kutu("Tac", Color.white, ada, V(yon*4.3f, 0.12f, 0), V(0.1f, 0.06f, 7.6f));
            Kutu("Cizgi", Color.white, ada, V(0, 0.12f, yon*3.8f), V(8.6f, 0.06f, 0.1f));
            Kutu("Direk", Color.white, saha, V(yon*2.55f, 1.4f, 0.6f), V(0.18f, 2.8f, 0.18f));
            var kule = Grup("StatIsiklari", saha, V(yon*5.58f,0,-2.38f), V(0,-yon*19,0));
            Yuvarlak(kule, "Direk", Metal, 0, 0.24f, 7.6f);
            Kutu("Cerceve", Lacivert, kule, V(0,7.56f,0), V(2.32f,1.62f,0.32f));
            for (int l = 0; l < 6; l++)
                Parca("Lamba", Kup, Malzeme(Yelken,0.1f,0.65f), kule, V((l%3-1)*0.7f,7.21f+l/3*0.7f,0.21f), V(0.56f,0.55f,0.16f));
            Kutu("CezaSahasi", Yelken, ada, V(yon*3.25f,0.125f,-2.31f), V(0.09f,0.045f,2.96f));
        }
        Kutu("CezaCizgisi", Yelken, ada, V(0,0.125f,-0.83f), V(6.6f,0.045f,0.09f));
        Parca("BaslamaCemberi", Halka("MertOrta",1.22f,1.35f,24), Malzeme(Yelken), ada, V(0,0.14f,1.45f),Vector3.one);
        Kutu("OrtaCizgi", Yelken, ada, V(0,0.125f,1.45f), V(8.5f,0.045f,0.09f));
        for (int j = -4; j <= 4; j++)
            Kutu("File", Metal, saha, V(j*0.54f,1.36f,0.43f), V(0.044f,2.7f,0.055f));
        for (int j = 1; j < 5; j++)
            Kutu("File", Metal, saha, V(0,j*0.55f,0.43f), V(5.1f,0.044f,0.05f));
        Kutu("Ust direk", Color.white, saha, V(0, 2.8f, 0.6f), V(5.3f, 0.18f, 0.18f));
        for (int j = 0; j < 5; j++)
        {
            Kutu("Basamak", Lacivert, saha, V(0, 0.4f+j*0.4f, -j*0.84f), V(10, 0.8f+j*0.8f, 0.85f));
            for (int i = -6; i <= 6; i++)
                Kutu("Koltuk", (i+6)/3%2 == 0 ? Altin : Bordo, saha, V(i*0.76f, 1+j*0.8f, -j*0.84f), V(0.7f, 0.6f, 0.62f));
        }
        Kutu("Sundurma", Bordo, saha, V(0,4.65f,-2.67f), V(10.7f,0.29f,2.6f), V(-7,0,0));
        Kutu("Serit", Altin, saha, V(0,4.79f,-1.31f), V(10.72f,0.24f,0.13f));
        Kutu("Pano", Bordo, saha, V(0, 5.9f, -3.3f), V(9, 2.5f, 0.5f));
        Etiket(saha, "GALATASARAY", Altin, 6.35f, -3, 0.145f);
        Etiket(saha, "1 9 0 5", Color.white, 5.28f, -3, 0.12f);
        var top = Grup("MacTopu", saha, V(1.45f, 1, 4.7f));
        FutbolTopu(top);
        var hareket = top.gameObject.AddComponent<Donen>();
        hareket.hiz = V(0, 36, 0);
        hareket.salinim = 0;

        OyunIstasyonu(ada, out var kol);
        Bufe(ada, out var masa, out var kola);
        return new() { (saha.parent, saha), (kol.parent, kol), (masa.parent, masa), (kola.parent, kola) };
    }

    static void FutbolTopu(Transform top)
    {
        Parca("Top", Kure, Malzeme(Color.white), top, Vector3.zero, Vector3.one*1.8f);
        // İki kutup ve şaşırtmalı iki sıra beşgen, dönüş boyunca her açıdan görünür.
        var yama = Donel("MacTopuYama", 5, 0, new Vector2(0.3f,0), new Vector2(0.27f,0.12f));
        void Benek(Vector3 yon)
        {
            var g = Parca("Benek", yama, Malzeme(Koyu), top, yon*0.79f, Vector3.one);
            g.transform.localRotation = Quaternion.FromToRotation(Vector3.up, yon);
        }
        Benek(Vector3.up);
        Benek(Vector3.down);
        for (int i = 0; i < 10; i++)
        {
            float a = i*Mathf.PI/5;
            Benek(V(Mathf.Sin(a), i%2 == 0 ? 0.5f : -0.5f, Mathf.Cos(a)).normalized);
        }
    }

    static void OyunIstasyonu(Transform ada, out Transform kol)
    {
        kol = Kose(ada, "FIFA", 7.45f, -0.72f, V(5, 6, 3));
        kol.parent.localScale = Vector3.one*0.94f;
        Kutu("Konsol", Lacivert, kol, V(0,1.07f,0), V(4.6f,2.14f,2.5f));
        Kutu("Isik", Altin, kol, V(0,1.5f,1.26f), V(4.46f,0.12f,0.08f));
        Kutu("Monitor", Koyu, kol, V(0,4.26f,-0.46f), V(5.3f,4.64f,0.63f));
        Kutu("Ekran", Hex("24438A"), kol, V(0,4.26f,-0.12f), V(4.94f,4.24f,0.08f));
        for (int i = 0; i < 5; i++)
            Kutu("Desen", Hex("3764AB"), kol, V((i-2)*0.84f,4.09f,-0.045f), V(0.32f,2.67f,0.04f), V(0,0,-16));
        Etiket(kol, "FIFA", Yelken, 5.52f, 0.02f, 0.21f);
        var kumanda = Grup("Kumanda", kol, V(0,-0.61f,1.16f), V(-7,0,0));
        kumanda.localScale = Vector3.one*0.89f;
        Kutu("Kol", Yelken, kumanda, V(0, 4, 0), V(3.6f, 1.9f, 1));
        foreach (int yon in new[] { -1, 1 })
            Parca("Tutacak", Kure, Malzeme(Yelken), kumanda, V(yon*1.65f, 3.45f, 0), V(1.8f, 3.6f, 1.6f), V(0,0,yon*18));
        Kutu("Yon", Koyu, kumanda, V(1.42f, 4, 0.8f), V(1, 0.32f, 0.2f));
        Kutu("Yon", Koyu, kumanda, V(1.42f, 4, 0.8f), V(0.32f, 1, 0.2f));
        for (int i = 0; i < 4; i++)
            Parca("Tus", Kure, Malzeme(i%2 == 0 ? Bordo : Altin), kumanda, V(-1.42f+Mathf.Sin(i*1.57f)*0.42f, 4+Mathf.Cos(i*1.57f)*0.42f, 0.82f), Vector3.one*0.39f);
        foreach (int yon in new[] { -1, 1 })
            Parca("Analog", Kure, Malzeme(Lacivert), kumanda, V(yon*0.58f,3.57f,0.55f), Vector3.one*0.54f);
    }

    static void Bufe(Transform ada, out Transform masa, out Transform kola)
    {
        var bufe = Grup("StatBufesi", ada, V(-7.35f,0,-0.64f), V(0,12,0));
        Kutu("Tezgah", Bordo, bufe, V(0,1.04f,0), V(5.92f,2.08f,3));
        Kutu("Tabla", Yelken, bufe, V(0,2.19f,0), V(6.2f,0.24f,3.3f));
        Kutu("Kusak", Altin, bufe, V(0,0.46f,1.51f), V(5.93f,0.34f,0.05f));
        foreach (int yon in new[] { -1, 1 })
            Kutu("Direk", KoyuAhsap, bufe, V(yon*2.8f,4.57f,-1.18f), V(0.21f,4.82f,0.21f));
        for (int i = -4; i <= 4; i++)
        {
            var c = i%2 == 0 ? Bordo : Yelken;
            Kutu("Tente", c, bufe, V(i*0.73f,6.79f,0), V(0.73f,0.18f,3.61f), V(12,0,0));
            Kutu("Sacak", c, bufe, V(i*0.73f,6.24f,1.74f), V(0.73f,0.49f,0.12f));
        }
        masa = Kose(bufe, "Devre arası", 1.17f, 0, V(3.42f,2.8f,3));
        masa.parent.localRotation = Quaternion.identity;
        masa.parent.localScale = Vector3.one*0.9f;
        masa.parent.localPosition += Vector3.up*2.31f;
        // Büyüme merkezi tabağın altında kalır, hamburger tenteye girmez.
        var tabak = Grup("Servis", masa, V(0,-2.2f,0));
        Yuvarlak(tabak, "Tabak", Yelken, 2.2f, 3.7f, 0.2f);
        Yuvarlak(tabak, "Ekmek", Kum, 2.4f, 3.2f, 0.41f);
        Yuvarlak(tabak, "Kofte", KoyuAhsap, 2.81f, 3.45f, 0.54f);
        Kutu("Peynir", Altin, tabak, V(0, 3.43f, 0), V(2.8f, 0.17f, 2.8f), V(0,30,0));
        Yuvarlak(tabak, "Domates", Tehlike, 3.52f, 3.2f, 0.23f);
        Yuvarlak(tabak, "Marul", Yesil, 3.75f, 3.6f, 0.25f);
        Parca("Ekmek", Kure, Malzeme(Hex("EC9835")), tabak, V(0, 4, 0), V(3.45f, 2, 3.45f));
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI/3;
            Kutu("Susam", Yelken, tabak, V(0.92f*Mathf.Cos(a),4.81f,0.92f*Mathf.Sin(a)), V(0.23f,0.09f,0.12f), V(0,i*40,0));
        }
        kola = Kose(bufe, "Cola Zero", -1.68f, 0, V(2.35f,6,2.35f));
        kola.parent.localPosition += Vector3.up*2.31f;
        kola.parent.localScale = V(0.85f,0.51f,0.85f);
        Yuvarlak(kola, "Taban", Metal, 0, 2.42f, 0.16f);
        Yuvarlak(kola, "Kutu", Hex("211D29"), 0, 2.35f, 6);
        Yuvarlak(kola, "Kapak", Metal, 6, 2.22f, 0.17f);
        Yuvarlak(kola, "Kirmizi", Bordo, 3.3f, 2.39f, 1.5f);
        Etiket(kola, "COLA", Color.white, 4.05f, 1.22f, 0.1f);
        Etiket(kola, "ZERO", Color.white, 2.8f, 1.22f, 0.093f);
    }
}
