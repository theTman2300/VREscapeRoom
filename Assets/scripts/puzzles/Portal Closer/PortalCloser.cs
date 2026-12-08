using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class PortalCloser : MonoBehaviour
{
    [Header("Diamond")]
    [SerializeField] Transform diamond;
    [SerializeField] XRSocketInteractor diamondSocket;
    [SerializeField] Transform diamondGraphicsParent;
    [Header("Universal Key")]
    [SerializeField] Collider universalKey;

    DimensionChecker dimensionChecker;

    bool hasDiamond = false;
    bool sameDimensionAsKey = true;

    private void Start()
    {
        dimensionChecker = GameObject.FindWithTag("DimensionChecker").GetComponent<DimensionChecker>();
    }

    public void OnSocketDiamond()
    {
        StartCoroutine(DoDiamondSocket());
    }

    IEnumerator DoDiamondSocket()
    {
        Physics.IgnoreCollision(GetComponent<Collider>(), diamond.gameObject.GetComponent<Collider>(), true);
        yield return new WaitForSeconds(diamondSocket.recycleDelayTime);
        GameObject diamondGraphics = new();
        diamondGraphics = Instantiate(diamond.GetComponent<PortalTraveller>().graphics, diamond.transform.position, diamond.transform.rotation, diamondGraphicsParent);
        diamond.gameObject.SetActive(false);
        diamondSocket.gameObject.SetActive(false);

        hasDiamond = true;

        //start spc if possible
        Debug.Log("Diamond successful;");
    }

    public void OnTeleport()
    {
        StartCoroutine(DoKeyDimensionCHeck());
    }

    IEnumerator DoKeyDimensionCHeck()
    {
        yield return null; //wait one frame to make sure the teleport has happened to get correct result
        sameDimensionAsKey = dimensionChecker.IsColliderInLodgeDimension(universalKey) == dimensionChecker.IsColliderInLodgeDimension(GetComponent<Collider>());
        Debug.Log("sameDImensionAsKey: " + sameDimensionAsKey);
    }
}
