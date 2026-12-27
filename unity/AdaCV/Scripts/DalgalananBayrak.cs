using UnityEngine;

/// <summary>Uç uca bağlı dilimleri sırayla döndürerek bayrağı rüzgârda dalgalandırır.</summary>
public class DalgalananBayrak : MonoBehaviour
{
    [Tooltip("Direkten uca doğru; her dilim bir öncekinin altındadır")]
    public Transform[] dilimler;
    public float genlik = 17f;
    public float hiz = 4.5f;

    void Update()
    {
        for (int i = 0; i < dilimler.Length; i++)
            dilimler[i].localEulerAngles = new Vector3(0, Mathf.Cos(Time.time * hiz - i * 0.95f) * genlik * (i == 0 ? 0.6f : 1), 0);
    }
}
