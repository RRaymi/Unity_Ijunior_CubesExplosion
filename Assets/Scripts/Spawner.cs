using UnityEngine;
using UnityEngine.Events;

public class Spawner : MonoBehaviour
{

    [SerializeField] private int _minRandomChilds = 2;
    [SerializeField] private int _maxRandomChilds = 6;
    [SerializeField] private int _chanceReduction = 2;
    [SerializeField] private float _childSize = 0.5f;
    [SerializeField] private float _spawnSpread = 0.5f;
    [SerializeField] private RaycastDrawer _raycastDrawer;

    public event UnityAction<GameObject, Vector3> ObjectSpawned;
    public event UnityAction<Vector3> ObjectDestoyedWithoutSpawn;

    private void OnEnable()
    {
        _raycastDrawer.ObjectHit += Spawn;
    }

    private void OnDisable()
    {
        _raycastDrawer.ObjectHit -= Spawn;
    }

    public void Spawn(GameObject parent)
    {
        parent.TryGetComponent(out Splittable splittableParent);

        if (splittableParent.CanSplit)
        {
            int maxRandomChilds = _maxRandomChilds + 1;
            int randomChilds = Random.Range(_minRandomChilds, maxRandomChilds);

            Vector3 originPosition = parent.transform.position;

            for (int i = 0; i < randomChilds; i++)
            {
                var clone = Instantiate(parent);

                Vector2 flat = Random.insideUnitCircle * _spawnSpread;
                Vector3 offset = new Vector3(flat.x, _spawnSpread, flat.y);
                clone.transform.position = originPosition + offset * _spawnSpread;

                clone.transform.localScale = parent.transform.localScale * _childSize;
                clone.GetComponent<Renderer>().material.color = Random.ColorHSV();

                if (clone.TryGetComponent(out Splittable splittable))
                    splittable.SetChance(splittableParent.Chance / _chanceReduction);

                ObjectSpawned?.Invoke(clone, parent.transform.position);
            }
        }
        else
        {
            ObjectDestoyedWithoutSpawn?.Invoke(parent.transform.position);
        }

        Destroy(parent);
    }
}
