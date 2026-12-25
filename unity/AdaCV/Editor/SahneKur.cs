using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using static Atolye;

/// <summary>Kişi verilerinden bütün oyun sahnesini kurar.</summary>
public static class SahneKur
{
    public const string SahneYolu = Kok + "/Sahne/AdaCV.unity";
    const string VeriKlasoru = Kok + "/Veriler";
    const float AdaUzakligi = 100f;
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    public static List<KisiVerisi> Kisiler()
    {
        KlasorAc(VeriKlasoru);
        AssetDatabase.Refresh();
        var liste = Oku();
        if (liste.Count == 0) { OrnekVeriler(); liste = Oku(); }
        return liste;
    }

    static List<KisiVerisi> Oku() => AssetDatabase.FindAssets("t:KisiVerisi", new[] { VeriKlasoru })
        .Select(AssetDatabase.GUIDToAssetPath).OrderBy(y => y, System.StringComparer.Ordinal).Select(AssetDatabase.LoadAssetAtPath<KisiVerisi>).ToList();

    static void OrnekVeriler()
    {
        Kisi("1_Halis", "Halis", "Uludağ Üniversitesi BÖTE, 2. sınıf", AdaTemasi.Teknoloji, KoruyucuTuru.Robot, "7B5CE0");
        Kisi("2_Talha", "Talha", "[Bölümün ve sınıfın]", AdaTemasi.Sehir, KoruyucuTuru.KopekBaligi, "F2A541");
        Kisi("3_Berkant", "Berkant", "[Bölümün ve sınıfın]", AdaTemasi.Spor, KoruyucuTuru.Yengec, "E8583E");
        Kisi("4_Mert", "Mert", "[Bölümün ve sınıfın]", AdaTemasi.Doga, KoruyucuTuru.Ahtapot, "3FA9A0");
        Kisi("5_Tugce", "Tuğçe", "[Bölümün ve sınıfın]", AdaTemasi.Muzik, KoruyucuTuru.Denizanasi, "3D7DE0");
        AssetDatabase.SaveAssets();
    }

    static void Kisi(string dosya, string ad, string unvan, AdaTemasi tema, KoruyucuTuru koruyucu, string renk)
    {
        var k = ScriptableObject.CreateInstance<KisiVerisi>();
        k.ad = ad; k.unvan = unvan; k.tema = tema; k.koruyucu = koruyucu; k.renk = Hex(renk);
        void B(string baslik, string ozet, string metin) => k.bolumler.Add(new CvBolumu { baslik = baslik, ozet = ozet, metin = metin });
        B("Eğitim", "[Okulun ve bölümün, tek cümle]", "[Üniversite, bölüm, yıllar]\n\n[Lise, yıllar]\n\n[Öne çıkan dersler]");
        B("Deneyim", "[En önemli deneyimin, tek cümle]", "[İş, staj ya da gönüllülük: yer, tarih, ne yaptın]\n\n[Bir tane daha]");
        B("Projeler", "[En sevdiğin proje, tek cümle]", "[Proje adı: ne işe yarıyor, senin payın ne, hangi araçlar]\n\n[Bir tane daha]");
        B("Sertifikalar", "[Kaç sertifikan var, hangi alanda]", "[Sertifika adı, kurum, yıl]\n\n[Fotoğraflarını bu bölümün Fotograflar listesine ekle]");
        B("İletişim", "[E-posta ya da LinkedIn]", "[E-posta]\n[LinkedIn ya da GitHub]\n\n[Çıktı internete konacaksa telefon ve ev adresi yazma]");
        AssetDatabase.CreateAsset(k, VeriKlasoru + "/" + dosya + ".asset");
    }

    [MenuItem("Ada CV/Hizli Kur (sahneyi olustur)", priority = 1)]
    public static void HizliKur()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("Ada CV: önce Play modundan çık."); return; }
        if (!Application.isBatchMode)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadMainAssetAtPath(SahneYolu) != null && !EditorUtility.DisplayDialog("Ada CV",
                "AdaCV sahnesi baştan kurulacak. CV yazıların korunur, ama bu sahnede elle yaptığın değişiklikler silinir.", "Kur", "Vazgeç")) return;
        }
        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // Veriler yeni sahneden SONRA okunmalı: sahne değişirken Unity kullanılmayan asset'leri bellekten atar.
        var kisiler = Kisiler();
        foreach (var k in kisiler)
        {
            if (k.esyalar.Count > 4) Debug.LogWarning("Ada CV: " + k.ad + " için yalnız ilk 4 eşya kumsala konur.", k);
            if (k.bolumler.Count > 5) Debug.LogWarning("Ada CV: " + k.ad + " için yalnız ilk 5 bölüm tabela olur.", k);
        }
        Baslat();
        var kok = new GameObject("AdaCV").transform;
        var oyun = kok.gameObject.AddComponent<OyunYoneticisi>();

        Isik(kok);
        oyun.kamera = Kamera(kok);
        DenizKur(kok);
        oyun.gemi = GemiKur(kok);
        var adalar = Grup("Adalar", kok);
        oyun.adalar = new Ada[kisiler.Count];
        for (int i = 0; i < kisiler.Count; i++)
        {
            // Adalar eşit aralıkla dizilir; ilk ikisi geminin önünde başlar.
            float a = (-36f + i * 360f / kisiler.Count) * Mathf.Deg2Rad;
            oyun.adalar[i] = AdaKur.Kur(kisiler[i], V(Mathf.Sin(a) * AdaUzakligi, 0, Mathf.Cos(a) * AdaUzakligi), adalar);
        }
        Kaliplar(oyun, kok);
        var ses = Grup("Ses", kok).gameObject;
        ses.AddComponent<AudioSource>().playOnAwake = false;
        oyun.ses = ses.AddComponent<Ses>();
        oyun.arayuz = ArayuzKur.Kur(kok, kisiler);

        KlasorAc(Kok + "/Sahne");
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(sahne, SahneYolu);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SahneYolu, true) }
            .Concat(EditorBuildSettings.scenes.Where(s => s.path != SahneYolu)).ToArray();
        EditorSceneManager.OpenScene(SahneYolu);   // bellekteki hali diskteki ile aynı olsun
        Debug.Log("Ada CV: sahne kuruldu, Play'e basabilirsin.");
    }

    static void Isik(Transform kok)
    {
        var g = Grup("Gunes", kok, V(0, 40, 0), V(46, -32, 0));
        var l = g.gameObject.AddComponent<Light>();
        l.type = LightType.Directional;
        l.color = Hex("FFF0D2");
        l.intensity = 1.25f;
        l.shadows = LightShadows.Soft;
        l.shadowStrength = 0.6f;
        RenderSettings.sun = l;
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Hex("A9CFE0");
        RenderSettings.ambientEquatorColor = Hex("9FB2B8");
        RenderSettings.ambientGroundColor = Hex("6E6255");
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = Gok;
        RenderSettings.fogStartDistance = 75;
        RenderSettings.fogEndDistance = 250;
    }

    static KameraTakip Kamera(Transform kok)
    {
        var g = Grup("Kamera", kok, V(0, 9, -24)).gameObject;
        g.tag = "MainCamera";
        var c = g.AddComponent<Camera>();
        c.clearFlags = CameraClearFlags.SolidColor;
        c.backgroundColor = Gok;
        c.fieldOfView = 55;
        c.farClipPlane = 400;
        g.AddComponent<AudioListener>();
        return g.AddComponent<KameraTakip>();
    }

    static void DenizKur(Transform kok)
    {
        var d = Grup("Deniz", kok).gameObject;
        d.AddComponent<MeshFilter>();
        d.AddComponent<MeshRenderer>().sharedMaterial = Malzeme(Su, 0.25f);
        d.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        d.AddComponent<Deniz>();
        // Dalgalı alanın dışını ufka kadar dolduran düz su
        var u = Kutu("UzakSu", Su, kok, V(0, -1.6f, 0), V(900, 0.5f, 900));
        u.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
    }

    static Gemi GemiKur(Transform kok)
    {
        var g = Grup("Gemi", kok);
        var gemi = g.gameObject.AddComponent<Gemi>();
        var b = gemi.govde = Grup("Govde", g);
        Parca("Tekne", Tekne(), Malzeme(Ahsap), b, Vector3.zero, Vector3.one);
        Kutu("Guverte", Hex("D9A96C"), b, V(0, 1.02f, -0.4f), V(2.3f, 0.12f, 4.2f));
        foreach (float x in new[] { -1f, 1f }) Kutu("Kusak", Yelken, b, V(1.38f * x, 1.05f, -0.6f), V(0.14f, 0.3f, 3.4f));
        Kutu("Kamara", KoyuAhsap, b, V(0, 1.7f, -2f), V(1.9f, 1.3f, 1.4f));
        Kutu("KamaraCati", Vurgu, b, V(0, 2.42f, -2f), V(2.2f, 0.18f, 1.7f));
        foreach (float x in new[] { -0.5f, 0.5f }) Kutu("Pencere", Hex("FFE29A"), b, V(x, 1.8f, -2.72f), V(0.45f, 0.45f, 0.06f));
        Parca("Direk", Silindir, Malzeme(KoyuAhsap), b, V(0, 1f, 0.92f), V(0.24f, 6.2f, 0.24f));
        Parca("Yelken", Donel("Yelken", 4, 0, new Vector2(1.9f, 0), new Vector2(1.55f, 1.6f), new Vector2(1.1f, 3.1f)), Malzeme(Yelken), b, V(0, 2.4f, 0.45f), V(1.45f, 1.2f, 0.16f));
        Kutu("Seren", KoyuAhsap, b, V(0, 2.4f, 0.4f), V(5.7f, 0.16f, 0.16f));
        Kutu("SerenUst", KoyuAhsap, b, V(0, 6.1f, 0.4f), V(3.4f, 0.14f, 0.14f));
        Kutu("Flama", Tehlike, b, V(0, 6.95f, 0.35f), V(0.06f, 0.5f, 1.1f));
        Parca("Top", Silindir, Malzeme(Koyu), b, V(0, 1.45f, 1.5f), V(0.5f, 1.5f, 0.5f), V(82, 0, 0));
        gemi.yelkenYazisi = Yazi3D("", Lacivert, b, V(0, 4.1f, -0.1f), 0.1f);   // ziyaretçinin adı
        gemi.yelkenYazisi.richText = false;
        gemi.yelkenYazisi.lineSpacing = 0.85f;
        gemi.namlu = Grup("Namlu", g, V(0, 1.9f, 0));

        gemi.pusula = Grup("Pusula", g, V(0, 1.4f, 6.5f));
        Parca("Ok", Koni, Malzeme(Vurgu, 0.1f, 0.5f), gemi.pusula, Vector3.zero, V(1.1f, 1.9f, 0.4f), V(90, 0, 0));
        return gemi;
    }

    static void Kaliplar(OyunYoneticisi oyun, Transform kok)
    {
        var k = Grup("Kaliplar", kok);
        T Kalip<T>(string ad, Mesh mesh, Color renk, float isima, Vector3 boy) where T : Component
        {
            var g = Parca(ad, mesh, Malzeme(renk, 0.1f, isima), k, Vector3.zero, boy);
            g.SetActive(false);
            return g.AddComponent<T>();
        }
        oyun.gulleKalibi = Kalip<Gulle>("Gulle", Kure, Koyu, 0, Vector3.one * 1.3f);
        oyun.dusmanGulleKalibi = Kalip<Gulle>("DusmanGullesi", Kure, Tehlike, 0.8f, Vector3.one * 2f);
        oyun.parcaKalibi = Kalip<Parca>("Parca", Kup, Vurgu, 0.3f, Vector3.one * 0.42f);
        oyun.kopukKalibi = Kalip<Parca>("Kopuk", Silindir, Yelken, 0, V(1.3f, 0.1f, 1.3f));
    }
}
