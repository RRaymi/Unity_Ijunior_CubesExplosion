using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private int _explosionRadius = 10;
    [SerializeField] private int _explosionForce = 100;
    [SerializeField] private Spawner _spawner;

    private void OnEnable()
    {
        _spawner.ObjectSpawned += Explode;
    }

    private void OnDisable()
    {
        _spawner.ObjectSpawned -= Explode;
    }

    public void Explode(GameObject obj, Vector3 parentPosition)
    {
        if (obj.TryGetComponent(out Rigidbody rb))
            rb.AddExplosionForce(_explosionForce, parentPosition, _explosionRadius);
    }
}
