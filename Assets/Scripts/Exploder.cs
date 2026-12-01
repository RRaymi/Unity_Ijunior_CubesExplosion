using UnityEngine;
using UnityEngine.Events;

public class Exploder : MonoBehaviour
{
    [SerializeField] private int _explosionRadius = 10;
    [SerializeField] private int _explosionForce = 100;
    [SerializeField] private Spawner _spawner;

    private void OnEnable()
    {
        _spawner.ObjectSpawned += Explode;
        _spawner.ObjectDestoyedWithoutSpawn += MakeExsplosion;
    }

    private void OnDisable()
    {
        _spawner.ObjectSpawned -= Explode;
        _spawner.ObjectDestoyedWithoutSpawn -= MakeExsplosion;
    }

    public void Explode(GameObject obj, Vector3 parentPosition)
    {
        if (obj.TryGetComponent(out Rigidbody rb))
            rb.AddExplosionForce(_explosionForce, parentPosition, _explosionRadius);
    }

    private void MakeExsplosion(Vector3 position)
    {
        Collider[] hitColliders = Physics.OverlapSphere(position, _explosionRadius);

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.TryGetComponent(out Rigidbody rb))
            {
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

                rb.AddExplosionForce(_explosionForce, position, _explosionRadius);
            }
        }
    }
}
