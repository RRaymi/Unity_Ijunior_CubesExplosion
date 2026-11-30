using UnityEngine;

public class Exploder : MonoBehaviour
{
    public void Explode(Vector3 hitPoint)
    {
        if (TryGetComponent<Cloner>(out var cloner))
            cloner.Clone();
        
        Destroy(gameObject);
    }
}
