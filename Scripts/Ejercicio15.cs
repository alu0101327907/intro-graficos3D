using UnityEngine;

public class RotacionStart : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Matriz ANTES de rotar:\n" + transform.localToWorldMatrix);

        transform.Rotate(0f, 45f, 0f, Space.World);

        Debug.Log("Matriz DESPUÉS de rotar:\n" + transform.localToWorldMatrix);
    }
}