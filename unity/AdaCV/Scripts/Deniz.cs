using UnityEngine;

/// <summary>Low-poly dalgalı deniz. Gemi ve koruyucular aynı dalga fonksiyonuyla yüzer.</summary>
[RequireComponent(typeof(MeshFilter))]
public class Deniz : MonoBehaviour
{
    const int N = 64;
    const float Hucre = 5f;
    Mesh mesh;
    readonly float[] yuk = new float[(N + 1) * (N + 1)];
    readonly Vector3[] kose = new Vector3[N * N * 6];
    readonly Vector3[] normal = new Vector3[N * N * 6];

    static Vector3 kabarYeri;
    static float kabarBoyu, kabarYaricapi = 1;

    /// <summary>Denizi bir noktada kubbe gibi kabartır (dev çıkarken, ada yükselirken). boy = 0 düzleştirir.</summary>
    public static void Kabar(Vector3 yer, float boy, float yaricap) { kabarYeri = yer; kabarBoyu = boy; kabarYaricapi = yaricap; }

    public static float Yukseklik(float x, float z)
    {
        float t = Time.time, kabar = 0;
        if (kabarBoyu > 0.01f)
        {
            float a = (x - kabarYeri.x) / kabarYaricapi, b = (z - kabarYeri.z) / kabarYaricapi;
            kabar = kabarBoyu * Mathf.Exp(-a * a - b * b);
        }
        return kabar + 0.28f * Mathf.Sin(x * 0.11f + t * 0.9f) + 0.22f * Mathf.Sin(z * 0.14f + t * 1.1f) + 0.12f * Mathf.Sin((x + z) * 0.23f + t * 1.6f);
    }

    void Awake()
    {
        Kabar(Vector3.zero, 0, 1);   // sahne yeniden yüklenince önceki kabarma kalmasın
        mesh = new Mesh { name = "Deniz" };
        mesh.MarkDynamic();
        var ucgen = new int[kose.Length];
        for (int i = 0; i < ucgen.Length; i++) ucgen[i] = i;
        Hesapla();
        mesh.vertices = kose;
        mesh.normals = normal;
        mesh.triangles = ucgen;
        mesh.bounds = new Bounds(Vector3.zero, new Vector3(N * Hucre, 16, N * Hucre));
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void OnDestroy() { if (mesh) Destroy(mesh); }

    void Update()
    {
        Hesapla();
        mesh.SetVertices(kose);
        mesh.SetNormals(normal);
    }

    Vector3 Nokta(int i, int j) => new Vector3((i - N / 2) * Hucre, yuk[j * (N + 1) + i], (j - N / 2) * Hucre);

    void Hesapla()
    {
        for (int j = 0; j <= N; j++)
            for (int i = 0; i <= N; i++)
                yuk[j * (N + 1) + i] = Yukseklik((i - N / 2) * Hucre, (j - N / 2) * Hucre);
        int k = 0;
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                Vector3 a = Nokta(i, j), b = Nokta(i, j + 1), c = Nokta(i + 1, j + 1), d = Nokta(i + 1, j);
                Ucgen(ref k, a, b, c);
                Ucgen(ref k, a, c, d);
            }
    }

    void Ucgen(ref int k, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 n = Vector3.Cross(b - a, c - a).normalized;
        kose[k] = a; normal[k++] = n;
        kose[k] = b; normal[k++] = n;
        kose[k] = c; normal[k++] = n;
    }
}
