using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Kişi bilgilerini doldurup sahneyi kuran pencere.</summary>
public class KurucuPenceresi : EditorWindow
{
    List<KisiVerisi> kisiler = new List<KisiVerisi>();
    int secili;
    Editor editor;
    Vector2 kaydirma;

    [MenuItem("Ada CV/Kurucu Penceresi", priority = 0)]
    static void Ac()
    {
        var p = GetWindow<KurucuPenceresi>("Ada CV Kurucu");
        p.minSize = new Vector2(460, 560);
    }

    void OnEnable() { kisiler = SahneKur.Kisiler(); }
    void OnDisable() { if (editor) DestroyImmediate(editor); }

    void OnGUI()
    {
        if (kisiler.Any(k => k == null)) kisiler = SahneKur.Kisiler();
        EditorGUILayout.HelpBox("1) Kişini seç, köşeli parantezli yazıları kendi bilginle değiştir.\n2) Sahneyi kur, Play'e bas.\n3) Adını, temanı, rengini ya da bölüm başlıklarını değiştirirsen sahneyi yeniden kur. Diğer yazılar kendiliğinden güncellenir.", MessageType.Info);
        secili = Mathf.Clamp(GUILayout.Toolbar(secili, kisiler.Select(k => k.ad).ToArray(), GUILayout.Height(28)), 0, kisiler.Count - 1);
        var kisi = kisiler[secili];

        kaydirma = EditorGUILayout.BeginScrollView(kaydirma);
        Editor.CreateCachedEditor(kisi, null, ref editor);
        editor.OnInspectorGUI();
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space();
        if (GUILayout.Button("Sahneyi Kur / Güncelle", GUILayout.Height(38))) EditorApplication.delayCall += SahneKur.HizliKur;
        if (GUILayout.Button("WebGL ayarlarını uygula", GUILayout.Height(26))) WebAyarlari();
        EditorGUILayout.Space();
    }

    [MenuItem("Ada CV/WebGL ayarlarini uygula", priority = 20)]
    public static void WebAyarlari()
    {
        PlayerSettings.runInBackground = true;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;   // sunucu ayarı gerekmeden açılır
        AssetDatabase.SaveAssets();
        Debug.Log("Ada CV: WebGL ayarları uygulandı. File > Build Profiles > Web > Build And Run.");
    }
}
