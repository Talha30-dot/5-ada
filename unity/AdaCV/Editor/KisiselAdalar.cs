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
        var cami = Kose(ada, "Cami", 0, -4, V(8, 8, 5));
        var forma = Kose(ada, "Messi", 6.9f, -0.6f, V(5, 6, 2));
        var ekran = Kose(ada, "Atolye", -6.9f, -0.6f, V(5, 6, 2));
        Cami(cami);
        Forma(forma);
        AtolyeKur(ekran);
        for (int i = 0; i < 8; i++)
            Kutu("Avlu tasi", i % 2 == 0 ? Kum : Yelken, ada, V(0, 0.06f, -1+i), V(2.6f, 0.12f, 0.91f));
        foreach (int yon in new[] { -1, 1 })
        {
            for (int i = 0; i < 3; i++)
            {
                var agac = Grup("Servi", ada, V(yon * (5+i*1.35f), 0, -6+i*0.55f));
                Yuvarlak(agac, "Gövde", KoyuAhsap, 0, 0.32f, 1);
                Parca("Tac", Kure, Malzeme(i == 1 ? Yesil : Hex("216955")), agac, V(0, 2.4f, 0), V(1.6f, 4+i%2, 1.6f));
            }
            Kutu("Ciceklik", Yelken, ada, V(yon*2.2f, 0.23f, 2), V(1, 0.46f, 5));
            for (int i = 0; i < 7; i++)
                Parca("Gul", Kure, Malzeme(i%2 == 0 ? Tehlike : Altin), ada, V(yon*2.2f, 0.55f, i*0.7f), V(0.7f, 0.62f, 0.7f));
        }
        return new() { (cami.parent, cami), (forma.parent, forma), (ekran.parent, ekran) };
    }

    static void Cami(Transform t)
    {
        Kutu("Temel", Kum, t, V(0, 0.23f, 0), V(6.6f, 0.46f, 5.6f));
        Kutu("Harim", Yelken, t, V(0, 2.2f, 0), V(5.8f, 3.6f, 4.6f));
        Kutu("Silme", Altin, t, V(0, 4, 0), V(6.1f, 0.2f, 4.9f));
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
        Yuvarlak(t, "Kursu", Lacivert, 0, 4, 0.65f);
        Yuvarlak(t, "Serit", Altin, 0.65f, 4, 0.16f);
        Yuvarlak(t, "Ayak", Metal, 0.8f, 0.3f, 2);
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
        Yuvarlak(t, "Taban", Lacivert, 0, 4.7f, 0.55f);
        Kutu("Ayak", Koyu, t, V(0, 1.55f, 0), V(1.1f, 2.2f, 0.55f));
        Kutu("Monitor", Lacivert, t, V(0, 4.35f, 0), V(5.6f, 3.9f, 0.65f));
        Kutu("Panel", Hex("111631"), t, V(0, 4.35f, 0.34f), V(5.22f, 3.5f, 0.1f));
        Etiket(t, "< AI />", neon, 5.12f, 0.43f, 0.15f);
        for (int i = -1; i <= 1; i++)
        {
            if (i != 0) for (int j = -1; j <= 1; j++)
                Kutu("Bag", Turkuaz, t, V(i*0.66f, 3.57f+j*0.25f, 0.42f), V(1.42f, 0.06f, 0.03f), V(0,0,-i*j*21));
            Parca("Dugum", Kure, Malzeme(neon), t, V(0, 3.57f+i*0.52f, 0.48f), V(0.3f,0.3f,0.2f));
            if (i != 0) Parca("Dugum", Kure, Malzeme(Altin), t, V(i*1.32f, 3.57f, 0.48f), V(0.42f,0.42f,0.2f));
        }
    }

    public static void Mert(Transform ada, Ada sahibi)
    {
        // CV dosyası gelmeden de temanın açıklamaları çalışır.
        Transform Durak(string ad, string cumle, float x, float z, Vector3 boy)
        {
            var t = Kose(ada, ad, x, z, boy);
            var e = t.parent.gameObject.AddComponent<Esya>();
            e.ada = sahibi;
            e.govde = t;
            e.sira = -1;
            e.temaEsyasi = new KisiselEsya { ad = ad, cumle = cumle };
            return t;
        }

        var saha = Durak("Galatasaray", "Maçı burada izliyoruz. Sarı deyince kırmızı diye bağırmayı unutma!", 0, -4, V(10, 7, 5));
        for (int i = -4; i <= 4; i++)
            Kutu("Cim", i%2 == 0 ? Yesil : Hex("268C58"), ada, V(i, 0.05f, 0), V(1, 0.1f, 8));
        foreach (int yon in new[] { -1, 1 })
        {
            Kutu("Tac", Color.white, ada, V(yon*4.3f, 0.12f, 0), V(0.1f, 0.06f, 7.6f));
            Kutu("Cizgi", Color.white, ada, V(0, 0.12f, yon*3.8f), V(8.6f, 0.06f, 0.1f));
            Kutu("Direk", Color.white, saha, V(yon*2.55f, 1.4f, 0.6f), V(0.18f, 2.8f, 0.18f));
            for (int j = 0; j < 3; j++)
            {
                var bayrak = Grup("Flama", saha, V(yon*(4.6f+j*0.85f), 0, -2+j*0.55f));
                Yuvarlak(bayrak, "Sopa", Metal, 0, 0.13f, 7-j);
                Kutu("Kumas", j%2 == 0 ? Bordo : Altin, bayrak, V(yon*0.73f, 6.45f-j, 0), V(1.48f, 1.1f, 0.1f));
            }
        }
        Kutu("Ust direk", Color.white, saha, V(0, 2.8f, 0.6f), V(5.3f, 0.18f, 0.18f));
        for (int j = 0; j < 5; j++)
        {
            Kutu("Basamak", Lacivert, saha, V(0, 0.4f+j*0.4f, -j*0.84f), V(10, 0.8f+j*0.8f, 0.85f));
            for (int i = -6; i <= 6; i++)
                Kutu("Koltuk", (i+j)%2 == 0 ? Altin : Bordo, saha, V(i*0.76f, 1+j*0.8f, -j*0.84f), V(0.7f, 0.6f, 0.62f));
        }
        Kutu("Pano", Bordo, saha, V(0, 5.9f, -3.3f), V(9, 2.5f, 0.5f));
        Etiket(saha, "GALATASARAY", Altin, 6.35f, -3, 0.145f);
        Etiket(saha, "1 9 0 5", Color.white, 5.28f, -3, 0.12f);
        Parca("Top", Kure, Malzeme(Color.white), saha, V(0, 1, 3.6f), Vector3.one*1.8f);
        for (int i = 0; i < 5; i++)
        {
            float a = i*Mathf.PI*0.4f;
            Parca("Yama", Kure, Malzeme(Koyu), saha, V(0.68f*Mathf.Sin(a), 1+0.68f*Mathf.Cos(a), 4), Vector3.one*0.46f);
        }
        Parca("Yama", Kure, Malzeme(Koyu), saha, V(0, 1, 4.38f), Vector3.one*0.6f);

        var kol = Durak("FIFA", "Son bir maç diyeli üç saat oldu. Rövanş?", 7.2f, 0, V(5, 6, 2));
        Yuvarlak(kol, "Kursu", Bordo, 0, 4.2f, 1);
        Yuvarlak(kol, "Serit", Altin, 1, 4.2f, 0.24f);
        Yuvarlak(kol, "Ayak", Koyu, 1.2f, 0.6f, 3);
        Kutu("Kol", Yelken, kol, V(0, 4, 0), V(3.6f, 1.9f, 1));
        foreach (int yon in new[] { -1, 1 })
            Parca("Tutacak", Kure, Malzeme(Yelken), kol, V(yon*1.65f, 3.45f, 0), V(1.8f, 3.6f, 1.6f), V(0,0,yon*18));
        Kutu("Yon", Koyu, kol, V(1.42f, 4, 0.8f), V(1, 0.32f, 0.2f));
        Kutu("Yon", Koyu, kol, V(1.42f, 4, 0.8f), V(0.32f, 1, 0.2f));
        for (int i = 0; i < 4; i++)
            Parca("Tus", Kure, Malzeme(i%2 == 0 ? Bordo : Altin), kol, V(-1.42f+Mathf.Sin(i*1.57f)*0.42f, 4+Mathf.Cos(i*1.57f)*0.42f, 0.82f), Vector3.one*0.39f);
        Kutu("Tabela", Bordo, kol, V(0, 5.8f, 0), V(4, 1.55f, 0.4f));
        Etiket(kol, "FIFA", Altin, 5.8f, 0.24f, 0.19f);

        var masa = Durak("Devre arası", "Hamburgeri paylaşırım ama son patates benim!", -6.2f, 0, V(3.5f, 5, 3));
        Yuvarlak(masa, "Tezgah", Bordo, 0, 3.5f, 2.2f);
        Yuvarlak(masa, "Tabak", Yelken, 2.2f, 3.7f, 0.2f);
        Yuvarlak(masa, "Ekmek", Kum, 2.4f, 3.2f, 0.41f);
        Yuvarlak(masa, "Kofte", KoyuAhsap, 2.81f, 3.45f, 0.54f);
        Kutu("Peynir", Altin, masa, V(0, 3.43f, 0), V(2.8f, 0.17f, 2.8f), V(0,30,0));
        Yuvarlak(masa, "Domates", Tehlike, 3.52f, 3.2f, 0.23f);
        Yuvarlak(masa, "Marul", Yesil, 3.75f, 3.6f, 0.25f);
        Parca("Ekmek", Kure, Malzeme(Hex("EC9835")), masa, V(0, 4, 0), V(3.45f, 2, 3.45f));
        var kola = Durak("Cola Zero", "Buz gibi bir Cola Zero varsa uzatmalara hazırım!", -9.2f, -1.5f, V(2.35f, 6, 2.35f));
        Yuvarlak(kola, "Kutu", Hex("211D29"), 0, 2.35f, 6);
        Yuvarlak(kola, "Kapak", Metal, 6, 2.22f, 0.17f);
        Yuvarlak(kola, "Kirmizi", Bordo, 3.3f, 2.39f, 1.5f);
        Etiket(kola, "COLA", Color.white, 4.05f, 1.22f, 0.095f);
        Etiket(kola, "ZERO", Color.white, 2.8f, 1.22f, 0.093f);
    }
}
