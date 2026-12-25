using UnityEngine;

/// <summary>Süs: kendi ekseninde döner ve hafifçe yükselip alçalır.</summary>
public class Donen : MonoBehaviour
{
    public Vector3 hiz = new Vector3(0, 40, 0);
    public float salinim = 0.25f;
    Vector3 ilk;
    void Awake() { ilk = transform.localPosition; }
    void Update()
    {
        transform.Rotate(hiz * Time.deltaTime, Space.Self);
        transform.localPosition = ilk + Vector3.up * Mathf.Sin(Time.time * 1.6f) * salinim;
    }
}
