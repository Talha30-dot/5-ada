using System;
using System.Collections.Generic;
using UnityEngine;

public enum AdaTemasi { Teknoloji, Sehir, Spor, Doga, Muzik, Halis, Berkant, Tugce }
public enum KoruyucuTuru { Ahtapot, KopekBaligi, Yengec, Robot, Denizanasi }

[Serializable]
public class CvBolumu
{
    public string baslik = "Eğitim";
    [Tooltip("Tabelanın üzerine gelince çıkan kısa yazı")]
    [TextArea(2, 3)] public string ozet = "";
    [Tooltip("Tabelaya tıklayınca açılan uzun yazı")]
    [TextArea(5, 14)] public string metin = "";
    public List<Sprite> fotograflar = new List<Sprite>();
}

/// <summary>Adanın kumsalında duran, sahibini anlatan eşya. Üzerine gelince cümlesi çıkar.</summary>
[Serializable]
public class KisiselEsya
{
    public string ad = "Eşyanın adı";
    [Tooltip("Eşyanın sahibini anlatan tek cümle")]
    [TextArea(2, 3)] public string cumle = "";
    [Tooltip("Boş kalırsa yerine sandık konur")]
    public GameObject model;
}

/// <summary>Bir kişinin CV'si ve adasının görünüşü. Kod bilmeden Inspector'dan doldurulur.</summary>
[CreateAssetMenu(menuName = "Ada CV/Kisi Verisi", fileName = "YeniKisi")]
public class KisiVerisi : ScriptableObject
{
    public string ad = "Ad Soyad";
    public string unvan = "";
    [Header("Ada")]
    public AdaTemasi tema = AdaTemasi.Teknoloji;
    public KoruyucuTuru koruyucu = KoruyucuTuru.Ahtapot;
    public Color renk = Color.white;
    [Header("Kişiselleştirme (hepsi isteğe bağlı)")]
    [Tooltip("Kapalıysa zeminin rengini tema seçer")]
    public bool ozelZemin;
    public Color zeminRengi = new Color(0.55f, 0.76f, 0.4f);
    [Tooltip("Dev uyanınca söylediği tek cümle. Boşsa genel duyuru çıkar.")]
    public string devinSozu = "";
    [Tooltip("En çok 4 eşya, iskelenin iki yanına dizilir")]
    public List<KisiselEsya> esyalar = new List<KisiselEsya>();
    [Header("İsteğe bağlı: adanın ortasında duracak 3D model")]
    public GameObject karakterModeli;
    public RuntimeAnimatorController karakterAnimasyonu;
    [Header("CV bölümleri (en çok 5 tabela)")]
    public List<CvBolumu> bolumler = new List<CvBolumu>();
}
