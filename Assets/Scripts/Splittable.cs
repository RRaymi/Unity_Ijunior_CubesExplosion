using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Splittable : MonoBehaviour
{
    [SerializeField] private int _chance = 100;

    private int _minChance = 0;
    private int _maxChance = 100;

    public int Chance => _chance;
    public bool CanSplit => Random.Range(_minChance, _maxChance) < _chance;

    public void SetChance(int chance)
    {
        _chance = chance;
    }
}
