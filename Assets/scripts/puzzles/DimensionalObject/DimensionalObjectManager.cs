using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DimensionalObjectManager : MonoBehaviour
{

    [SerializeField] Vector3 spaceToLodgeOffset;
    [SerializeField] GameObject spaceObject;
    [SerializeField] GameObject lodgeObject;

    bool objectActive = false;
    bool latestGrabWasSpaceObject = true;

    public void ActivateObject()
    {
        objectActive = true;
        lodgeObject.transform.position = spaceObject.transform.position + spaceToLodgeOffset;
        lodgeObject.SetActive(true);
        spaceObject.GetComponent<XRGrabInteractable>().enabled = true;
        spaceObject.GetComponent<Rigidbody>().isKinematic = false;
    }

    public void GrabObject(bool isSpaceObject)
    {
        if (!objectActive) return;

        latestGrabWasSpaceObject = isSpaceObject;

        lodgeObject.GetComponent<Rigidbody>().isKinematic = isSpaceObject;
        spaceObject.GetComponent<Rigidbody>().isKinematic = !isSpaceObject;
        lodgeObject.GetComponent<XRGrabInteractable>().enabled = !isSpaceObject;
        spaceObject.GetComponent<XRGrabInteractable>().enabled = isSpaceObject;

    }

    public void ReleaseObject(bool isSpaceObject)
    {
        if (!objectActive) return;

        lodgeObject.GetComponent<XRGrabInteractable>().enabled = true;
        spaceObject.GetComponent<XRGrabInteractable>().enabled = true;

        //set kinematic modes again because the xrgrabinteractable recreates the rigidbody on release with the values it got before grabbing
        lodgeObject.GetComponent<Rigidbody>().isKinematic = isSpaceObject;
        spaceObject.GetComponent<Rigidbody>().isKinematic = !isSpaceObject;
    }

    private void Update()
    {
        if (!objectActive) return;

        if (latestGrabWasSpaceObject)
        {
            lodgeObject.transform.position = spaceObject.transform.position + spaceToLodgeOffset;
            lodgeObject.transform.rotation = spaceObject.transform.rotation;
        }
        else
        {
            spaceObject.transform.position = lodgeObject.transform.position - spaceToLodgeOffset;
            spaceObject.transform.rotation = lodgeObject.transform.rotation;
        }
    }
}
