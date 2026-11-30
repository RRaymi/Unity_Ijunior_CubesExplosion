using UnityEngine;
using UnityEngine.Events;

public class RaycastDrawer : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _maxDistance = 100f;
    [SerializeField] private float _duration = 1f;
    [SerializeField] private LayerMask _layerMask;

    private Ray _ray;

    private void OnEnable()
    {
        _inputReader.LeftMouseButtonClicked += OnClick;
    }

    private void OnDisable()
    {
        _inputReader.LeftMouseButtonClicked -= OnClick;
    }

    private void OnClick()
    {
        _ray = _camera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        Debug.DrawRay(_ray.origin, _ray.direction * _maxDistance, Color.magenta, _duration);

        if (Physics.Raycast(_ray, out hit, Mathf.Infinity, _layerMask) == false)
            return;

        if (hit.collider.TryGetComponent<Exploder>(out var exploder))
            exploder.Explode(hit.point);
    }
}
