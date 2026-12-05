using UnityEngine;

public class DestroyObject : MonoBehaviour
{
    public float lifetime = 3f;

    void Start()
    {
        lifetime = Mathf.Abs(lifetime);
        Destroy(gameObject, lifetime);
    }
}