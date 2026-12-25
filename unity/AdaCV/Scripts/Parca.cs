using UnityEngine;

/// <summary>Patlama parçası ya da köpük: uçar, küçülür, yok olur.</summary>
public class Parca : MonoBehaviour
{
    [HideInInspector] public Vector3 surat;
    [HideInInspector] public float yercekimi = 14f;
    [HideInInspector] public float omur = 0.8f;
    float t;
    Vector3 boy;

    void Start() { boy = transform.localScale; }

    void Update()
    {
        t += Time.deltaTime;
        if (t >= omur) { Destroy(gameObject); return; }
        surat.y -= yercekimi * Time.deltaTime;
        transform.position += surat * Time.deltaTime;
        if (yercekimi > 0) transform.Rotate(260 * Time.deltaTime, 190 * Time.deltaTime, 0);
        transform.localScale = boy * (1 - t / omur);
    }
}
