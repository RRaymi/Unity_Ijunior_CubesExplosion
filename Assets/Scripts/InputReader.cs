using UnityEngine;
using UnityEngine.Events;

public class InputReader : MonoBehaviour
{
    private int _primaryButton = 0;

    public event UnityAction<Vector3> PrimaryButtonClicked;

    private void Update()
    {
        if (Input.GetMouseButtonDown(_primaryButton))
            PrimaryButtonClicked?.Invoke(Input.mousePosition);
    }
}
