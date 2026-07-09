using UnityEngine;

public class AutoCollider : MonoBehaviour
{
    void Start()
    {
        MeshFilter[] semuaMesh = FindObjectsByType<MeshFilter>(FindObjectsSortMode.None);
        int jumlah = 0;

        foreach (MeshFilter mf in semuaMesh)
        {
            // Skip bagian mobil
            Transform t = mf.transform;
            bool adaMobil = false;
            while (t != null)
            {
                if (t.name == "mobil") { adaMobil = true; break; }
                t = t.parent;
            }
            if (adaMobil) continue;

            // Skip kalau sudah ada collider
            if (mf.GetComponent<Collider>() != null) continue;

            // Tambah collider
            MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
            jumlah++;
        }

        Debug.Log("AutoCollider: " + jumlah + " collider ditambahkan!");
    }
}