using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Atolye;

/// <summary>Bütün ekranları kurar ve Arayuz bileşenine bağlar.</summary>
public static class ArayuzKur
{
    static readonly Vector2 Orta = new Vector2(0.5f, 0.5f);
    static Color Saydam(Color c, float a) { c.a = a; return c; }

    // Ada sayısı değişince ekran yazıları da değişsin diye sayılar yazıyla buradan gelir.
    static string sayi, sayiBuyuk;
    static void SayiyiAyarla(int n)
    {
        string[] s = { "Sıfır", "Bir", "İki", "Üç", "Dört", "Beş", "Altı", "Yedi", "Sekiz", "Dokuz" };
        sayi = n < s.Length ? s[n] : n.ToString();
        sayiBuyuk = sayi.ToUpper(new System.Globalization.CultureInfo("tr-TR"));
    }

    static RectTransform Alan(string ad, Transform ust, Vector2 capa, Vector2 konum, Vector2 boy)
    {
        var g = new GameObject(ad, typeof(RectTransform));
        g.layer = 5;
        var r = (RectTransform)g.transform;
        r.SetParent(ust, false);
        r.anchorMin = r.anchorMax = r.pivot = capa;
        r.anchoredPosition = konum;
        r.sizeDelta = boy;
        return r;
    }

    static RectTransform Tam(string ad, Transform ust)
    {
        var r = Alan(ad, ust, Orta, Vector2.zero, Vector2.zero);
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        return r;
    }

    static Image Boya(RectTransform r, Color c, bool tiklanir = false)
    {
        var i = r.gameObject.AddComponent<Image>();
        i.color = c;
        i.raycastTarget = tiklanir;
        return i;
    }

    static Text Yazi(string ad, Transform ust, string metin, int boy, Color c, Vector2 capa, Vector2 konum, Vector2 alan, TextAnchor hiza = TextAnchor.MiddleCenter, bool kalin = false)
    {
        var t = Alan(ad, ust, capa, konum, alan).gameObject.AddComponent<Text>();
        t.font = YaziTipi;
        t.fontSize = boy;
        t.fontStyle = kalin ? FontStyle.Bold : FontStyle.Normal;
        t.color = c;
        t.alignment = hiza;
        t.text = metin;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    static Button Dugme(string ad, Transform ust, string metin, Color zemin, Color yazi, Vector2 capa, Vector2 konum, Vector2 boy, int punto = 30)
    {
        var r = Alan(ad, ust, capa, konum, boy);
        var i = Boya(r, Color.white, true);
        var b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = i;
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        b.colors = new ColorBlock
        {
            normalColor = zemin, selectedColor = zemin, highlightedColor = Color.Lerp(zemin, Color.white, 0.25f),
            pressedColor = Color.Lerp(zemin, Color.black, 0.2f), disabledColor = Saydam(zemin, 0.4f), colorMultiplier = 1, fadeDuration = 0.08f
        };
        var t = Yazi("Yazi", r, metin, punto, yazi, Orta, Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
        t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one;
        t.rectTransform.offsetMin = t.rectTransform.offsetMax = Vector2.zero;
        return b;
    }

    public static Arayuz Kur(Transform kok, List<KisiVerisi> kisiler)
    {
        SayiyiAyarla(kisiler.Count);
        var tuval = new GameObject("Arayuz", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        tuval.layer = 5;
        tuval.transform.SetParent(kok, false);
        tuval.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var olcek = tuval.GetComponent<CanvasScaler>();
        olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        olcek.referenceResolution = new Vector2(1920, 1080);
        olcek.matchWidthOrHeight = 0.5f;
        var a = tuval.AddComponent<Arayuz>();

        Baslangic(a, Tam("BaslangicEkrani", tuval.transform));
        DenizEkrani(a, Tam("DenizEkrani", tuval.transform), kisiler);
        AdaEkrani(a, Tam("AdaEkrani", tuval.transform));
        Liste(a, Tam("ListeEkrani", tuval.transform), kisiler);
        Bitis(a, Tam("BitisEkrani", tuval.transform), kisiler);
        Ayrinti(a, Tam("AyrintiEkrani", tuval.transform));
        Duyurular(a, tuval.transform);
        a.denizEkrani.SetActive(false); a.adaEkrani.SetActive(false); a.listeEkrani.SetActive(false);
        a.bitisEkrani.SetActive(false); a.ayrintiEkrani.SetActive(false);

        var olay = new GameObject("EventSystem", typeof(EventSystem));
        olay.transform.SetParent(kok, false);
#if ENABLE_INPUT_SYSTEM
        olay.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>().AssignDefaultActions();
#else
        olay.AddComponent<StandaloneInputModule>();
#endif
        return a;
    }

    static void Baslangic(Arayuz a, RectTransform e)
    {
        a.baslangicEkrani = e.gameObject;
        var sol = new Vector2(0, 0.5f);
        var p = Alan("Panel", e, sol, new Vector2(110, 0), new Vector2(720, 780));
        Boya(p, Saydam(Lacivert, 0.94f));
        Boya(Alan("Serit", p, sol, Vector2.zero, new Vector2(14, 780)), Vurgu);
        var su = new Vector2(0, 1);
        Yazi("Baslik", p, sayiBuyuk + " ADA", 96, Yelken, su, new Vector2(64, -52), new Vector2(620, 110), TextAnchor.MiddleLeft, true);
        Yazi("Alt", p, sayi + " arkadaş, " + sayi.ToLower(new System.Globalization.CultureInfo("tr-TR")) + " ada, tek deniz.\nDevleri yen, adaları denizden çıkar.", 30, Saydam(Yelken, 0.9f), su, new Vector2(64, -178), new Vector2(620, 90), TextAnchor.UpperLeft);
        Yazi("Tuslar", p, "W A S D ya da ok tuşları: gemiyi sür.\nGemi yaklaşınca kendisi ateş eder.", 26, Hex("A9CBD8"), su, new Vector2(64, -442), new Vector2(620, 80), TextAnchor.UpperLeft);
        Yazi("AdSorusu", p, "Adın ne, kaptan? Yelkenine yazalım.", 26, Yelken, su, new Vector2(64, -290), new Vector2(620, 36), TextAnchor.MiddleLeft, true);
        var kutu = Alan("AdGirisi", p, su, new Vector2(64, -336), new Vector2(592, 76));
        var giris = a.adGirisi = kutu.gameObject.AddComponent<InputField>();
        giris.targetGraphic = Boya(kutu, Yelken, true);
        giris.navigation = new Navigation { mode = Navigation.Mode.None };
        giris.textComponent = Yazi("Metin", kutu, "", 32, Lacivert, Orta, Vector2.zero, new Vector2(544, 60), TextAnchor.MiddleLeft, true);
        giris.textComponent.supportRichText = false;
        giris.placeholder = Yazi("Bos", kutu, "Adını yaz", 32, Saydam(Lacivert, 0.45f), Orta, Vector2.zero, new Vector2(544, 60), TextAnchor.MiddleLeft);
        giris.characterLimit = 28;
        giris.customCaretColor = true;
        giris.caretColor = Lacivert;
        giris.caretWidth = 3;
        a.denizeAcilDugmesi = Dugme("DenizeAcil", p, "Denize açıl", Vurgu, Lacivert, su, new Vector2(64, -540), new Vector2(592, 88), 36);
        a.atlaDugmesi = Dugme("Atla", p, "Oyunu geç, CV'leri gör", Hex("2A5470"), Yelken, su, new Vector2(64, -648), new Vector2(592, 74), 28);
    }

    static void DenizEkrani(Arayuz a, RectTransform e, List<KisiVerisi> kisiler)
    {
        a.denizEkrani = e.gameObject;
        var su = new Vector2(0, 1);
        var sag = Vector2.one;
        var l = Alan("Adalar", e, sag, new Vector2(-36, -36), new Vector2(410, 28 + kisiler.Count * 46));
        Boya(l, Saydam(Yelken, 0.92f));
        a.adaSatirlari = new Text[kisiler.Count];
        a.adaNoktalari = new Image[kisiler.Count];
        for (int i = 0; i < kisiler.Count; i++)
        {
            a.adaNoktalari[i] = Boya(Alan("Renk", l, su, new Vector2(20, -26 - i * 46), new Vector2(22, 22)), kisiler[i].renk);
            a.adaSatirlari[i] = Yazi("Ada", l, kisiler[i].ad, 25, Lacivert, su, new Vector2(58, -18 - i * 46), new Vector2(340, 38), TextAnchor.MiddleLeft, true);
        }
        a.denizListeDugmesi = Dugme("CvListesi", e, "CV'leri gör", Lacivert, Yelken, new Vector2(1, 0), new Vector2(-36, 36), new Vector2(220, 62), 26);
    }

    static void AdaEkrani(Arayuz a, RectTransform e)
    {
        a.adaEkrani = e.gameObject;
        var su = new Vector2(0, 1);
        var b = Alan("Baslik", e, su, new Vector2(36, -36), new Vector2(720, 128));
        Boya(b, Saydam(Yelken, 0.95f));
        a.adaSerit = Boya(Alan("Serit", b, su, Vector2.zero, new Vector2(14, 128)), Vurgu);
        a.adaBaslik = Yazi("Ad", b, "", 48, Lacivert, su, new Vector2(40, -14), new Vector2(660, 58), TextAnchor.MiddleLeft, true);
        a.adaUnvan = Yazi("Unvan", b, "", 26, Hex("44606F"), su, new Vector2(40, -76), new Vector2(660, 38), TextAnchor.MiddleLeft);
        a.ayrilDugmesi = Dugme("Ayril", e, "Denize dön", Vurgu, Lacivert, Vector2.one, new Vector2(-36, -36), new Vector2(250, 72), 28);
        a.ayrilYazi = a.ayrilDugmesi.GetComponentInChildren<Text>();

        var alt = new Vector2(0.5f, 0);
        var ip = Alan("Yardim", e, alt, new Vector2(0, 36), new Vector2(620, 54));
        Boya(ip, Saydam(Lacivert, 0.85f));
        Yazi("Yazi", ip, "Okumak için bir tabelaya tıkla", 25, Yelken, Orta, Vector2.zero, new Vector2(600, 50));
        var o = Alan("Ozet", e, alt, new Vector2(0, 36), new Vector2(900, 178));
        Boya(o, Yelken);
        Boya(Alan("Serit", o, su, Vector2.zero, new Vector2(900, 8)), Vurgu);
        a.ozetKutusu = o.gameObject;
        a.ozetBaslik = Yazi("Baslik", o, "", 34, Lacivert, su, new Vector2(36, -24), new Vector2(830, 44), TextAnchor.MiddleLeft, true);
        a.ozetYazi = Yazi("Yazi", o, "", 26, Hex("33505F"), su, new Vector2(36, -74), new Vector2(830, 90), TextAnchor.UpperLeft);
    }

    static void Ayrinti(Arayuz a, RectTransform e)
    {
        a.ayrintiEkrani = e.gameObject;
        Boya(e, Saydam(Lacivert, 0.72f), true);
        var p = Alan("Panel", e, Orta, Vector2.zero, new Vector2(1360, 800));
        Boya(p, Yelken, true);
        var su = new Vector2(0, 1);
        Boya(Alan("Serit", p, su, Vector2.zero, new Vector2(1360, 10)), Vurgu);
        a.ayrintiBaslik = Yazi("Baslik", p, "", 50, Lacivert, su, new Vector2(60, -40), new Vector2(1000, 70), TextAnchor.MiddleLeft, true);
        a.ayrintiKapat = Dugme("Kapat", p, "Kapat", Lacivert, Yelken, Vector2.one, new Vector2(-40, -44), new Vector2(150, 62), 26);

        var f = Alan("Fotograf", p, su, new Vector2(60, -140), new Vector2(520, 600));
        a.fotografAlani = f.gameObject;
        var cerceve = Alan("Cerceve", f, su, Vector2.zero, new Vector2(520, 510));
        Boya(cerceve, Hex("E6DAC0"));
        a.fotograf = Boya(Alan("Resim", cerceve, Orta, Vector2.zero, new Vector2(500, 490)), Color.white);
        a.fotograf.preserveAspect = true;
        a.oncekiFoto = Dugme("Onceki", f, "Önceki", Hex("2A5470"), Yelken, Vector2.zero, Vector2.zero, new Vector2(170, 64), 24);
        a.sonrakiFoto = Dugme("Sonraki", f, "Sonraki", Hex("2A5470"), Yelken, new Vector2(1, 0), Vector2.zero, new Vector2(170, 64), 24);
        a.fotografSayac = Yazi("Sayac", f, "", 26, Lacivert, new Vector2(0.5f, 0), new Vector2(0, 12), new Vector2(150, 40));

        // Kaydırılabilir metin
        var k = Tam("Kaydirma", p);
        k.offsetMin = new Vector2(60, 60); k.offsetMax = new Vector2(-60, -140);
        var kaydir = k.gameObject.AddComponent<ScrollRect>();
        var g = Tam("Gorunen", k);
        g.offsetMax = new Vector2(-26, 0);
        Boya(g, new Color(1, 1, 1, 0), true);
        g.gameObject.AddComponent<RectMask2D>();
        var m = Yazi("Metin", g, "", 29, Hex("22394A"), su, Vector2.zero, Vector2.zero, TextAnchor.UpperLeft);
        m.lineSpacing = 1.15f;
        m.rectTransform.anchorMin = new Vector2(0, 1); m.rectTransform.anchorMax = Vector2.one;
        m.rectTransform.sizeDelta = Vector2.zero;
        m.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var c = Alan("Cubuk", k, Vector2.one, Vector2.zero, new Vector2(12, 0));
        c.anchorMin = new Vector2(1, 0); c.anchorMax = Vector2.one;
        c.offsetMin = new Vector2(-12, 0); c.offsetMax = Vector2.zero;
        Boya(c, Hex("E6DAC0"), true);
        var tutamac = Tam("Tutamac", c);
        var cubuk = c.gameObject.AddComponent<Scrollbar>();
        cubuk.targetGraphic = Boya(tutamac, Hex("2A5470"), true);
        cubuk.handleRect = tutamac;
        cubuk.direction = Scrollbar.Direction.BottomToTop;
        cubuk.navigation = new Navigation { mode = Navigation.Mode.None };
        kaydir.content = m.rectTransform;
        kaydir.viewport = g;
        kaydir.horizontal = false;
        kaydir.movementType = ScrollRect.MovementType.Clamped;
        kaydir.scrollSensitivity = 40;
        kaydir.verticalScrollbar = cubuk;
        kaydir.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        a.ayrintiKaydirma = kaydir;
        a.ayrintiMetin = m;
    }

    static void Liste(Arayuz a, RectTransform e, List<KisiVerisi> kisiler)
    {
        a.listeEkrani = e.gameObject;
        Boya(e, Saydam(Lacivert, 0.72f), true);
        var p = Alan("Panel", e, Orta, Vector2.zero, new Vector2(900, 326 + kisiler.Count * 104));
        Boya(p, Yelken, true);
        var ust = new Vector2(0.5f, 1);
        Yazi("Baslik", p, "Kimin CV'sini görmek istersin?", 42, Lacivert, ust, new Vector2(0, -38), new Vector2(820, 60), TextAnchor.MiddleCenter, true);
        a.listeSayac = Yazi("Sayac", p, "", 25, Hex("44606F"), ust, new Vector2(0, -100), new Vector2(820, 36));
        a.listeDugmeleri = new Button[kisiler.Count];
        for (int i = 0; i < kisiler.Count; i++)
        {
            var d = Dugme("Kisi_" + kisiler[i].ad, p, kisiler[i].ad, Lacivert, Yelken, ust, new Vector2(0, -156 - i * 104), new Vector2(780, 88), 34);
            Boya(Alan("Renk", d.transform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(20, 88)), kisiler[i].renk);
            a.listeDugmeleri[i] = d;
        }
        a.listeKapat = Dugme("Kapat", p, "Geri", Hex("D8CDB4"), Lacivert, new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(260, 68), 28);
    }

    /// <summary>Bitiş ekranı: ziyaretçinin adına, bütün ada sahiplerinin imzaladığı belge.</summary>
    static void Bitis(Arayuz a, RectTransform e, List<KisiVerisi> kisiler)
    {
        a.bitisEkrani = e.gameObject;
        Boya(e, Saydam(Lacivert, 0.6f), true);
        var ust = new Vector2(0.5f, 1);
        var alt = new Vector2(0.5f, 0);
        var p = a.belge = Alan("Belge", e, Orta, new Vector2(0, 48), new Vector2(1300, 840));
        Boya(p, Yelken, true);
        Boya(Alan("DisCerceve", p, Orta, Vector2.zero, new Vector2(1256, 796)), Lacivert);
        Boya(Alan("Kagit", p, Orta, Vector2.zero, new Vector2(1246, 786)), Yelken);
        Boya(Alan("IcCerceve", p, Orta, Vector2.zero, new Vector2(1226, 766)), Vurgu);
        Boya(Alan("Ic", p, Orta, Vector2.zero, new Vector2(1220, 760)), Yelken);

        Yazi("Ust", p, sayiBuyuk + " ADA DENİZCİLİK", 24, Hex("44606F"), ust, new Vector2(0, -62), new Vector2(900, 34), TextAnchor.MiddleCenter, true);
        Yazi("Baslik", p, "KAPTANLIK BELGESİ", 68, Lacivert, ust, new Vector2(0, -102), new Vector2(1160, 84), TextAnchor.MiddleCenter, true);
        Yazi("Sayin", p, "Bu belge", 28, Hex("44606F"), ust, new Vector2(0, -212), new Vector2(900, 38));
        a.belgeAd = Yazi("Ad", p, "", 72, Tehlike, ust, new Vector2(0, -254), new Vector2(1120, 92), TextAnchor.MiddleCenter, true);
        a.belgeAd.supportRichText = false;
        a.belgeAd.resizeTextForBestFit = true;
        a.belgeAd.resizeTextMinSize = 30;
        a.belgeAd.resizeTextMaxSize = 72;
        a.belgeAd.verticalOverflow = VerticalWrapMode.Truncate;
        Boya(Alan("AdCizgisi", p, ust, new Vector2(0, -352), new Vector2(760, 3)), Vurgu);
        Yazi("Metin", p, "adlı kaptana, " + sayi.ToLower(new System.Globalization.CultureInfo("tr-TR")) + " adayı da gezip\nekibimizle tanıştığı için teşekkürlerimizle verilmiştir.", 29, Hex("22394A"), ust, new Vector2(0, -372), new Vector2(1100, 90));

        // Mühür: üst üste döndürülmüş kareler
        var muhur = Alan("Muhur", p, ust, new Vector2(0, -486), new Vector2(120, 120));
        for (int i = 0; i < 4; i++)
        {
            var k = Alan("Kose", muhur, Orta, Vector2.zero, new Vector2(88, 88));
            k.localEulerAngles = new Vector3(0, 0, i * 22.5f);
            Boya(k, Tehlike);
        }
        Yazi("Sayi", muhur, kisiler.Count.ToString(), 46, Yelken, Orta, new Vector2(0, 9), new Vector2(90, 54), TextAnchor.MiddleCenter, true);
        Yazi("Ada", muhur, "ADA", 17, Yelken, Orta, new Vector2(0, -24), new Vector2(90, 24), TextAnchor.MiddleCenter, true);
        a.belgeTarih = Yazi("Tarih", p, "", 24, Hex("44606F"), new Vector2(1, 1), new Vector2(-70, -62), new Vector2(200, 34), TextAnchor.MiddleRight);

        float en = 1120f / kisiler.Count;
        for (int i = 0; i < kisiler.Count; i++)
        {
            var k = Alan("Imza_" + kisiler[i].ad, p, alt, new Vector2((i - (kisiler.Count - 1) * 0.5f) * en, 54), new Vector2(en - 30, 150));
            var ad = Yazi("Ad", k, kisiler[i].ad, 42, Lacivert, ust, new Vector2(0, -4), new Vector2(en - 30, 56), TextAnchor.MiddleCenter);
            ad.fontStyle = FontStyle.BoldAndItalic;
            ad.rectTransform.localEulerAngles = new Vector3(0, 0, 4);
            Boya(Alan("Cizgi", k, ust, new Vector2(0, -68), new Vector2(en - 50, 5)), kisiler[i].renk);
            Yazi("Unvan", k, kisiler[i].unvan, 20, Hex("44606F"), ust, new Vector2(0, -82), new Vector2(en - 40, 60), TextAnchor.UpperCenter);
        }
        a.gezmeyeDevam = Dugme("Devam", e, "Denizde gez", Vurgu, Lacivert, alt, new Vector2(-210, 30), new Vector2(390, 76), 30);
        a.bastanOyna = Dugme("Bastan", e, "Baştan oyna", Hex("2A5470"), Yelken, alt, new Vector2(210, 30), new Vector2(390, 76), 30);
    }

    static void Duyurular(Arayuz a, Transform kok)
    {
        var d = Alan("Duyuru", kok, new Vector2(0.5f, 1), new Vector2(-40, -30), new Vector2(860, 140));
        Boya(d, Saydam(Lacivert, 0.92f));
        a.duyuru = d.gameObject.AddComponent<CanvasGroup>();
        a.duyuru.blocksRaycasts = false;
        var ust = new Vector2(0.5f, 1);
        a.duyuruBaslik = Yazi("Baslik", d, "", 42, Vurgu, ust, new Vector2(0, -20), new Vector2(820, 54), TextAnchor.MiddleCenter, true);
        a.duyuruAlt = Yazi("Alt", d, "", 27, Yelken, ust, new Vector2(0, -80), new Vector2(820, 40));
        var i = Alan("Ipucu", kok, new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(820, 60));
        Boya(i, Saydam(Lacivert, 0.85f));
        a.ipucuKutusu = i.gameObject.AddComponent<CanvasGroup>();
        a.ipucuKutusu.blocksRaycasts = false;
        a.ipucuYazi = Yazi("Yazi", i, "", 27, Yelken, Orta, Vector2.zero, new Vector2(800, 56));
    }
}
