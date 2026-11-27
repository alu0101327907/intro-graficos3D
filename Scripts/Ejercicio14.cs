using UnityEngine;

public class MVPDebug : MonoBehaviour
{
    public Transform objeto;   // el cubo
    public Camera cam;         // si se deja vacío, usa la cámara principal

    void Start()
    {
        if (cam == null) cam = Camera.main;

        Matrix4x4 M = objeto.localToWorldMatrix;   // Modelo: local → mundo
        Matrix4x4 V = cam.worldToCameraMatrix;     // Vista: mundo → cámara
        Matrix4x4 P = cam.projectionMatrix;        // Proyección: cámara → clip

        Matrix4x4 MVP = P * V * M;   // se aplica primero M, luego V y al final P

        Debug.Log("M (modelo):\n" + M);
        Debug.Log("V (vista):\n" + V);
        Debug.Log("P (proyección):\n" + P);
        Debug.Log("MVP = P * V * M:\n" + MVP);
    }
}