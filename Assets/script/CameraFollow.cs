using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;              // Drag objek "mobil" ke sini

    [Header("Pengaturan Posisi")]
    public float jarak = 6f;             // Jarak kamera dari mobil
    public float tinggi = 2.5f;          // Tinggi kamera di atas mobil
    public float kehalusan = 5f;         // Kelembutan mengikuti (makin besar makin responsif)

    [Header("Pengaturan Rotasi")]
    public float kehalusanRotasi = 3f;   // Kelembutan rotasi kamera

    private Vector3 posisiTarget;
    private Quaternion rotasiTarget;

    void LateUpdate()
    {
        if (target == null) return;

        // Hitung posisi yang diinginkan kamera
        posisiTarget = target.position
                     - target.forward * jarak
                     + Vector3.up * tinggi;

        // Smooth follow posisi
        transform.position = Vector3.Lerp(
            transform.position,
            posisiTarget,
            kehalusan * Time.deltaTime
        );

        // Smooth rotasi kamera menghadap mobil
        rotasiTarget = Quaternion.LookRotation(
            target.position - transform.position
        );
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotasiTarget,
            kehalusanRotasi * Time.deltaTime
        );
    }
}