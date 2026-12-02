using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class DimensionalObjectButton : MonoBehaviour
{
    [SerializeField] UnityEvent OnButtonPress = new();
    [SerializeField] UnityEvent OnButtonRelease = new();
    [Space]
    [SerializeField] MeshRenderer[] wireRenderers;
    [SerializeField] Material wireActiveMaterial;
    [SerializeField] Material wireInactiveMaterial;

    bool buttonIsPressed = false;

    private void Start()
    {
        foreach (MeshRenderer renderer in wireRenderers)
        {
            renderer.material = wireInactiveMaterial;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("DimensionalObject")) return;
        buttonIsPressed = true;
        OnButtonPress.Invoke();

        foreach (MeshRenderer renderer in wireRenderers)
        {
            renderer.material = wireActiveMaterial;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("DimensionalObject")) return;
        buttonIsPressed = false;
        OnButtonRelease.Invoke();

        foreach (MeshRenderer renderer in wireRenderers)
        {
            renderer.material = wireInactiveMaterial;
        }
    }
}
