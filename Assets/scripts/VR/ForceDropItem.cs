using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class ForceDropItem : MonoBehaviour
{
    XRGrabInteractable grabber;

    private void Start()
    {
        grabber = GetComponent<XRGrabInteractable>();
    }

    public void ForceDrop()
    {
        if (!gameObject.activeSelf) return;
        StartCoroutine(DoDrop());
    }

    IEnumerator DoDrop()
    {
        grabber.enabled = false;
        yield return null;
        grabber.enabled = true;
    }
}
