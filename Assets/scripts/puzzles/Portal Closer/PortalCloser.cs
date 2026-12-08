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
    [Header("Lights")]
    [SerializeField] Material activeLightMaterial;
    [SerializeField] Material inactiveLightMaterial;
    [SerializeField] MeshRenderer handLight;
    [SerializeField] MeshRenderer keyLight;
    [SerializeField] MeshRenderer diamondLight;
    [SerializeField] MeshRenderer dimensionLight;

    DimensionChecker dimensionChecker;

    bool hasDiamond = false;
    bool sameDimensionAsKey = true;
    bool handHovered = false;
    bool isInLodgeDimension = false;
    bool spcHasBeenActivated = false;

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
        hasDiamond = true;
        diamondLight.material = activeLightMaterial;

        yield return new WaitForSeconds(diamondSocket.recycleDelayTime);

        GameObject diamondGraphics = new();
        diamondGraphics = Instantiate(diamond.GetComponent<PortalTraveller>().graphics, diamond.transform.position, diamond.transform.rotation, diamondGraphicsParent);
        diamond.gameObject.SetActive(false);
        diamondSocket.gameObject.SetActive(false);
    }

    public void OnTeleport()
    {
        if (spcHasBeenActivated) return;
        StartCoroutine(DoKeyDimensionCHeck());
    }

    IEnumerator DoKeyDimensionCHeck()
    {
        yield return null; //wait ywo frames to make sure the teleport has happened to get correct result
        yield return null;
        isInLodgeDimension = dimensionChecker.IsColliderInLodgeDimension(GetComponent<Collider>());
        sameDimensionAsKey = dimensionChecker.IsColliderInLodgeDimension(universalKey) == isInLodgeDimension;

        dimensionLight.material = isInLodgeDimension ? activeLightMaterial : inactiveLightMaterial;
        keyLight.material = sameDimensionAsKey ? activeLightMaterial : inactiveLightMaterial;
    }

    public void OnEnterHand()
    {
        handHovered = true;
        handLight.material = activeLightMaterial;
        CheckSPCComplete();
    }

    public void OnExitHand()
    {
        if (spcHasBeenActivated) return;
        handHovered = false;
        handLight.material = inactiveLightMaterial;
    }

    void CheckSPCComplete()
    {
        if (handHovered && hasDiamond && sameDimensionAsKey && isInLodgeDimension && !spcHasBeenActivated)
        {
            spcHasBeenActivated = true;
            Debug.Log("You did it");
        }
    }
}
