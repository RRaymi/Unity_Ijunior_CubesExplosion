using UnityEngine;

public class Cloner : MonoBehaviour
{
    [SerializeField] private int _chance = 100;
    [SerializeField] private int _minRandomChilds = 2;
    [SerializeField] private int _maxRandomChilds = 6;
    [SerializeField] private int _chanceReduction = 2;
    [SerializeField] private float _childSize = 1.5f;
    [SerializeField] private float _spawnSpread = 1f;
    [SerializeField] private int _explosionRadius = 6;
    [SerializeField] private int _explosionForce = 6;


    private int _minChance = 0;
    private int _maxChance = 100;

    public void Clone()
    {
        if (_chance > Random.Range(_minChance, _maxChance))
        {
            int maxRandomChilds = _maxRandomChilds + 1;
            int randomChilds = Random.Range(_minRandomChilds, maxRandomChilds);

            Vector3 originPosition = transform.position;

            for (int i = 0; i < randomChilds; i++)
            {
                var clone = Instantiate(gameObject);

                Vector2 flat = Random.insideUnitCircle * _spawnSpread;
                Vector3 offset = new Vector3(flat.x, _spawnSpread, flat.y);
                clone.transform.position = originPosition + offset * _spawnSpread;

                clone.transform.localScale = transform.localScale / _childSize;
                clone.GetComponent<Renderer>().material.color = Random.ColorHSV();

                if (clone.TryGetComponent<Cloner>(out var child))
                    child.SetChance(_chance / _chanceReduction);

                if (clone.TryGetComponent<Rigidbody>(out var rb))
                    rb.AddExplosionForce(_explosionForce, originPosition, _explosionRadius);
            }
        }
    }

    public void SetChance(int chance)
    {
        _chance = chance;
    }
}
