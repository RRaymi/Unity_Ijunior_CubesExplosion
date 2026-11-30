using Unity.VisualScripting;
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

    public event UnityAction<GameObject> ObjectHit;

    private void OnEnable()
    {
        _inputReader.PrimaryButtonClicked += OnClick;
    }

    private void OnDisable()
    {
        _inputReader.PrimaryButtonClicked -= OnClick;
    }

    private void OnClick(Vector3 screenPosition)
    {
        _ray = _camera.ScreenPointToRay(screenPosition);

        Debug.DrawRay(_ray.origin, _ray.direction * _maxDistance, Color.magenta, _duration);

        if (Physics.Raycast(_ray, out RaycastHit hit, Mathf.Infinity, _layerMask) == false)
            return;

        GameObject obj = hit.collider.gameObject;

        if (obj != null)
            ObjectHit?.Invoke(obj);
    }
}
