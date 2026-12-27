using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Ortak araçlar: renk paleti, malzeme, low-poly mesh ve parça ekleme.</summary>
public static class Atolye
{
    public const string Kok = "Assets/AdaCV";
    public const string Uretilen = Kok + "/Uretilen";

    // Palet: "Düz gölgeli low-poly takımada, sıcak ikindi güneşi"
    public static readonly Color Gok = Hex("BFE6F2"), Su = Hex("2C93B5"), Kum = Hex("F1D9A0"), Kaya = Hex("8D7462"), Cim = Hex("8CC265"),
        Ahsap = Hex("A8693D"), KoyuAhsap = Hex("70432A"), Yelken = Hex("FFF6E3"), Vurgu = Hex("FFB52E"), Lacivert = Hex("14324A"),
        Tehlike = Hex("E4473C"), Yesil = Hex("3F9A5B"), Koyu = Hex("20303C"), Metal = Hex("A9B8C2");

    static Dictionary<string, Material> malzemeler;
    static Dictionary<string, Mesh> meshler;
    static string meshDosyasi;

    public static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out Color c); return c; }

    public static void KlasorAc(string yol)
    {
        if (AssetDatabase.IsValidFolder(yol)) return;
        int k = yol.LastIndexOf('/');
        KlasorAc(yol.Substring(0, k));
        AssetDatabase.CreateFolder(yol.Substring(0, k), yol.Substring(k + 1));
    }

    public static void Baslat()
    {
        malzemeler = new Dictionary<string, Material>();
        meshler = new Dictionary<string, Mesh>();
        KlasorAc(Uretilen + "/Malzemeler");
        meshDosyasi = Uretilen + "/Meshler.asset";
        AssetDatabase.DeleteAsset(meshDosyasi);
    }

    public static Material Malzeme(Color renk, float parlak = 0.1f, float isima = 0)
    {
        string ad = ColorUtility.ToHtmlStringRGB(renk) + (parlak > 0.3f ? "_Parlak" : "") + (isima > 0 ? "_Isikli" : "");
        if (malzemeler.TryGetValue(ad, out Material m)) return m;
        string yol = Uretilen + "/Malzemeler/" + ad + ".mat";
        Shader shader = Shader.Find(GraphicsSettings.currentRenderPipeline != null ? "Universal Render Pipeline/Lit" : "Standard");
        m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, yol); }
        m.shader = shader;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", renk);
        if (m.HasProperty("_Color")) m.SetColor("_Color", renk);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", parlak);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", parlak);
        if (isima > 0)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            m.SetColor("_EmissionColor", renk * isima);
        }
        EditorUtility.SetDirty(m);
        malzemeler[ad] = m;
        return m;
    }

    /// <summary>Şeffaf plastik ya da cam malzeme üretir; içindeki katmanları gösterir.</summary>
    public static Material SaydamMalzeme(Color renk, float saydamlik = 0.32f, float parlak = 0.88f)
    {
        renk.a = saydamlik;
        string ad = ColorUtility.ToHtmlStringRGB(renk) + "_Saydam_" + Mathf.RoundToInt(saydamlik * 100);
        if (malzemeler.TryGetValue(ad, out Material m)) return m;
        string yol = Uretilen + "/Malzemeler/" + ad + ".mat";
        Shader shader = Shader.Find(GraphicsSettings.currentRenderPipeline != null ? "Universal Render Pipeline/Lit" : "Standard");
        m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, yol); }
        m.shader = shader;
        if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
        if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);
        if (m.HasProperty("_Mode")) m.SetFloat("_Mode", 3f);
        if (m.HasProperty("_SrcBlend")) m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        if (m.HasProperty("_DstBlend")) m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        if (m.HasProperty("_SrcBlendAlpha")) m.SetInt("_SrcBlendAlpha", (int)BlendMode.One);
        if (m.HasProperty("_DstBlendAlpha")) m.SetInt("_DstBlendAlpha", (int)BlendMode.OneMinusSrcAlpha);
        if (m.HasProperty("_ZWrite")) m.SetInt("_ZWrite", 0);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", renk);
        if (m.HasProperty("_Color")) m.SetColor("_Color", renk);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", parlak);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", parlak);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.SetOverrideTag("RenderType", "Transparent");
        m.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(m);
        malzemeler[ad] = m;
        return m;
    }

    // ---- Mesh ----
    static Mesh Kaydet(string anahtar, List<Vector3> kose)
    {
        var mesh = new Mesh { name = anahtar };
        var u = new int[kose.Count];
        for (int i = 0; i < u.Length; i++) u[i] = i;
        mesh.SetVertices(kose);
        mesh.triangles = u;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        if (AssetDatabase.LoadMainAssetAtPath(meshDosyasi) == null) AssetDatabase.CreateAsset(mesh, meshDosyasi);
        else AssetDatabase.AddObjectToAsset(mesh, meshDosyasi);
        meshler[anahtar] = mesh;
        return mesh;
    }

    /// <summary>Döndürme gövdesi. profil: aşağıdan yukarı (yarıçap, yükseklik). sapma yüzeyi taş gibi bozar.</summary>
    public static Mesh Donel(string ad, int kenar, float sapma, params Vector2[] profil)
    {
        if (meshler.TryGetValue(ad, out Mesh hazir)) return hazir;
        var r = new System.Random(ad.GetHashCodeSabit());
        int n = profil.Length;
        var p = new Vector3[n, kenar];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < kenar; i++)
            {
                float a = 2 * Mathf.PI * i / kenar;
                float k = profil[j].x * (1 + sapma * ((float)r.NextDouble() * 2 - 1));
                p[j, i] = new Vector3(Mathf.Cos(a) * k, profil[j].y, Mathf.Sin(a) * k);
            }
        var v = new List<Vector3>();
        Vector3 alt = new Vector3(0, profil[0].y, 0), ust = new Vector3(0, profil[n - 1].y, 0);
        for (int i = 0; i < kenar; i++)
        {
            int s = (i + 1) % kenar;
            for (int j = 0; j < n - 1; j++)
            {
                if (profil[j].x > 0) v.AddRange(new[] { p[j, i], p[j + 1, s], p[j, s] });
                if (profil[j + 1].x > 0) v.AddRange(new[] { p[j, i], p[j + 1, i], p[j + 1, s] });
            }
            if (profil[0].x > 0) v.AddRange(new[] { alt, p[0, i], p[0, s] });
            if (profil[n - 1].x > 0) v.AddRange(new[] { ust, p[n - 1, s], p[n - 1, i] });
        }
        return Kaydet(ad, v);
    }

    static int GetHashCodeSabit(this string s) { int h = 17; foreach (char c in s) h = h * 31 + c; return h; }

    public static Mesh Koni => Donel("Koni", 8, 0, new Vector2(0.5f, 0), new Vector2(0, 1));
    public static Mesh Silindir => Donel("Silindir", 10, 0, new Vector2(0.5f, 0), new Vector2(0.5f, 1));
    public static Mesh Kure => Donel("Kure", 10, 0, new Vector2(0, -0.5f), new Vector2(0.3f, -0.4f), new Vector2(0.48f, -0.15f), new Vector2(0.48f, 0.15f), new Vector2(0.3f, 0.4f), new Vector2(0, 0.5f));
    public static Mesh Tas => Donel("Tas", 7, 0.16f, new Vector2(0.45f, 0), new Vector2(0.5f, 0.3f), new Vector2(0.3f, 0.7f), new Vector2(0, 0.8f));
    public static Mesh Kristal => Donel("Kristal", 6, 0, new Vector2(0, -0.6f), new Vector2(0.45f, 0), new Vector2(0, 0.6f));

    /// <summary>Yere serili halka. adim ve faz ile dilimlerin yalnız bir kısmı çizilir (bordür gibi).</summary>
    public static Mesh Halka(string ad, float ic, float dis, int kenar, int adim = 1, int faz = 0)
    {
        if (meshler.TryGetValue(ad, out Mesh hazir)) return hazir;
        var v = new List<Vector3>();
        Vector3 N(float r, int i) { float a = 2 * Mathf.PI * i / kenar; return new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); }
        for (int i = faz; i < kenar; i += adim)
            v.AddRange(new[] { N(ic, i), N(dis, i + 1), N(dis, i), N(ic, i), N(ic, i + 1), N(dis, i + 1) });
        return Kaydet(ad, v);
    }

    /// <summary>Kalın levha: üst yüzü y = 0'da, yere paralel. Köşeler (x, z) saat yönünün tersine; her köşe ortadan görünmelidir.</summary>
    public static Mesh Levha(string ad, float kalinlik, Vector2[] kose)
    {
        if (meshler.TryGetValue(ad, out Mesh hazir)) return hazir;
        var v = new List<Vector3>();
        Vector3 N(int i, float y) { var k = kose[i % kose.Length]; return new Vector3(k.x, y, k.y); }
        for (int i = 0; i < kose.Length; i++)
        {
            Vector3 a = N(i, 0), b = N(i + 1, 0), c = N(i, -kalinlik), d = N(i + 1, -kalinlik);
            v.AddRange(new[] { Vector3.zero, b, a, c, b, d, c, a, b, Vector3.down * kalinlik, c, d });
        }
        return Kaydet(ad, v);
    }

    /// <summary>Döndürme gövdesinin yalnız bir dilimi (kask vizörü gibi). Açılar derece; 90 öne (+Z) bakar.</summary>
    public static Mesh Dilim(string ad, float bas, float son, int kenar, params Vector2[] profil)
    {
        if (meshler.TryGetValue(ad, out Mesh hazir)) return hazir;
        var v = new List<Vector3>();
        Vector3 N(int j, int i) { float a = Mathf.Lerp(bas, son, (float)i / kenar) * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(a) * profil[j].x, profil[j].y, Mathf.Sin(a) * profil[j].x); }
        for (int j = 0; j < profil.Length - 1; j++)
            for (int i = 0; i < kenar; i++)
                v.AddRange(new[] { N(j, i), N(j + 1, i + 1), N(j, i + 1), N(j, i), N(j + 1, i), N(j + 1, i + 1) });
        return Kaydet(ad, v);
    }

    /// <summary>Satırlardaki bir harfin karelerinden, +Z'ye bakan düz resim. Bir kare 1 birimdir, resim ortalanır.</summary>
    public static Mesh Piksel(string ad, string[] satirlar, char harf)
    {
        if (meshler.TryGetValue(ad, out Mesh hazir)) return hazir;
        var v = new List<Vector3>();
        float en = satirlar[0].Length / 2f, boy = satirlar.Length / 2f;
        for (int j = 0; j < satirlar.Length; j++)
            for (int i = 0; i < satirlar[j].Length; i++)
            {
                if (satirlar[j][i] != harf) continue;
                int son = i;
                while (son + 1 < satirlar[j].Length && satirlar[j][son + 1] == harf) son++;
                // Önden bakınca +X soldadır
                float sol = en - i, sag = en - son - 1, ust = boy - j, alt = ust - 1;
                Vector3 a = new Vector3(sag, alt, 0), b = new Vector3(sol, alt, 0), c = new Vector3(sol, ust, 0), d = new Vector3(sag, ust, 0);
                v.AddRange(new[] { a, b, c, a, c, d });
                i = son;
            }
        return Kaydet(ad, v);
    }

    // Her harf 7 satır: üstte nokta, altta çengel için birer satır pay var. TextMesh'ten farkı, önündeki nesnenin arkasında kalabilmesi.
    static readonly Dictionary<char, string> harfler = new Dictionary<char, string>
    {
        { 'A', "...,###,#.#,###,#.#,#.#,..." }, { 'B', "...,##.,#.#,##.,#.#,##.,..." }, { 'C', "...,###,#..,#..,#..,###,..." }, { 'Ç', "...,###,#..,#..,#..,###,.#." },
        { 'D', "...,##.,#.#,#.#,#.#,##.,..." }, { 'E', "...,###,#..,##.,#..,###,..." }, { 'F', "...,###,#..,##.,#..,#..,..." }, { 'G', "....,.###,#...,#.##,#..#,.###,...." },
        { 'Ğ', ".##.,....,####,#...,#..#,####,...." }, { 'H', "...,#.#,#.#,###,#.#,#.#,..." }, { 'I', ".,#,#,#,#,#,." }, { 'İ', "#,.,#,#,#,#,." },
        { 'J', "...,..#,..#,..#,#.#,###,..." }, { 'K', "...,#.#,#.#,##.,#.#,#.#,..." }, { 'L', "...,#..,#..,#..,#..,###,..." }, { 'M', ".....,#...#,##.##,#.#.#,#...#,#...#,....." },
        { 'N', "....,#..#,##.#,#.##,#..#,#..#,...." }, { 'O', "...,###,#.#,#.#,#.#,###,..." }, { 'Ö', "#.#,###,#.#,#.#,#.#,###,..." }, { 'P', "...,##.,#.#,##.,#..,#..,..." },
        { 'R', "...,##.,#.#,##.,#.#,#.#,..." }, { 'S', "...,###,#..,###,..#,###,..." }, { 'Ş', "...,###,#..,###,..#,###,.#." }, { 'T', "...,###,.#.,.#.,.#.,.#.,..." },
        { 'U', "...,#.#,#.#,#.#,#.#,###,..." }, { 'Ü', "#.#,#.#,#.#,#.#,#.#,###,..." }, { 'V', "...,#.#,#.#,#.#,#.#,.#.,..." }, { 'W', ".....,#...#,#...#,#.#.#,##.##,#...#,....." },
        { 'Y', "...,#.#,#.#,.#.,.#.,.#.,..." }, { 'Z', "...,###,..#,.#.,#..,###,..." }, { ' ', "..,..,..,..,..,..,.." },
        { '0', "...,###,#.#,#.#,#.#,###,..." }, { '1', "..,.#,##,.#,.#,.#,.." }, { '2', "...,###,..#,###,#..,###,..." }, { '3', "...,###,..#,.##,..#,###,..." },
        { '4', "...,#.#,#.#,###,..#,..#,..." }, { '5', "...,###,#..,###,..#,###,..." }, { '6', "...,###,#..,###,#.#,###,..." }, { '7', "...,###,..#,..#,.#.,.#.,..." },
        { '8', "...,###,#.#,###,#.#,###,..." }, { '9', "...,###,#.#,###,..#,###,..." },
    };

    public static Mesh PikselYazi(string yazi)
    {
        var satirlar = new string[7];
        for (int i = 0; i < yazi.Length; i++)
        {
            var h = harfler[yazi[i]].Split(',');
            for (int j = 0; j < 7; j++) satirlar[j] += (i > 0 ? "." : "") + h[j];
        }
        return Piksel("Yazi_" + yazi, satirlar, '#');
    }

    /// <summary>Tekne gövdesi: kıçtan (-z) buruna (+z) kesitler.</summary>
    public static Mesh Tekne()
    {
        if (meshler.TryGetValue("Tekne", out Mesh hazir)) return hazir;
        // z, yarım genişlik, güverte yüksekliği, omurga derinliği
        float[,] k = { { -3f, 1.05f, 1.5f, -0.35f }, { -1.6f, 1.4f, 1.15f, -0.6f }, { 0.4f, 1.45f, 1.05f, -0.65f }, { 2.1f, 0.95f, 1.25f, -0.5f }, { 3.5f, 0.05f, 1.7f, 0.2f } };
        var v = new List<Vector3>();
        int n = k.GetLength(0);
        Vector3[] Kesit(int i) => new[]
        {
            new Vector3(-k[i, 1], k[i, 2], k[i, 0]), new Vector3(-k[i, 1] * 0.75f, 0.1f, k[i, 0]), new Vector3(0, k[i, 3], k[i, 0]),
            new Vector3(k[i, 1] * 0.75f, 0.1f, k[i, 0]), new Vector3(k[i, 1], k[i, 2], k[i, 0])
        };
        void Ucgen(Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 orta = (a + b + c) / 3, ic = new Vector3(0, 0.5f, Mathf.Clamp(orta.z, -2.4f, 2f));
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), orta - ic) < 0) (b, c) = (c, b);
            v.Add(a); v.Add(b); v.Add(c);
        }
        for (int i = 0; i < n - 1; i++)
        {
            var a = Kesit(i); var b = Kesit(i + 1);
            for (int j = 0; j < 5; j++) { int s = (j + 1) % 5; Ucgen(a[j], b[j], b[s]); Ucgen(a[j], b[s], a[s]); }
        }
        var kic = Kesit(0);
        for (int j = 1; j < 4; j++) Ucgen(kic[0], kic[j], kic[j + 1]);
        return Kaydet("Tekne", v);
    }

    // ---- Nesne ----
    public static Transform Grup(string ad, Transform ebeveyn, Vector3 konum = default, Vector3 aci = default)
    {
        var g = new GameObject(ad).transform;
        g.SetParent(ebeveyn, false);
        g.localPosition = konum;
        g.localEulerAngles = aci;
        return g;
    }

    public static GameObject Parca(string ad, Mesh mesh, Material m, Transform ebeveyn, Vector3 konum, Vector3 boy, Vector3 aci = default)
    {
        var t = Grup(ad, ebeveyn, konum, aci);
        t.localScale = boy;
        t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = m;
        return t.gameObject;
    }

    static Mesh kup;
    public static Mesh Kup
    {
        get
        {
            if (kup != null) return kup;
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            kup = g.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(g);
            return kup;
        }
    }

    public static GameObject Kutu(string ad, Color renk, Transform ebeveyn, Vector3 konum, Vector3 boy, Vector3 aci = default)
        => Parca(ad, Kup, Malzeme(renk), ebeveyn, konum, boy, aci);

    /// <summary>Farenin eşyayı seçebildiği alan.</summary>
    public static void Carpisma(Transform t, Vector3 orta, Vector3 boy)
    {
        var c = t.gameObject.AddComponent<BoxCollider>();
        c.center = orta;
        c.size = boy;
    }

    public static void Yazi(string yazi, Color renk, Transform t, Vector3 konum, float piksel, Vector3 aci = default)
        => Parca("Yazi_" + yazi, PikselYazi(yazi), Malzeme(renk), t, konum, Vector3.one * piksel, aci);

    public static Font YaziTipi => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    public static TextMesh Yazi3D(string yazi, Color renk, Transform ebeveyn, Vector3 konum, float boy, Vector3 aci = default)
    {
        var t = Grup("Yazi", ebeveyn, konum, aci);
        var y = t.gameObject.AddComponent<TextMesh>();
        y.font = YaziTipi;
        y.fontSize = 72;
        y.characterSize = boy;
        y.fontStyle = FontStyle.Bold;
        y.anchor = TextAnchor.MiddleCenter;
        y.alignment = TextAlignment.Center;
        y.color = PlayerSettings.colorSpace == ColorSpace.Linear ? renk.linear : renk;   // 3D yazı rengi dönüştürülmez, yoksa soluk görünür
        y.text = yazi;
        t.GetComponent<MeshRenderer>().sharedMaterial = YaziTipi.material;
        return y;
    }
}
