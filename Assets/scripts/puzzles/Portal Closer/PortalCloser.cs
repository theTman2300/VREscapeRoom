using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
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
    [Header("Ending")]
    [SerializeField] UnityEvent OnActivateSPC = new();
    [SerializeField] AudioSource[] spcClosingSounds;
    [SerializeField] GameObject[] portals;
    [SerializeField] float endingDelaySeconds;
    [SerializeField] string lodgeEndingScene;
    [SerializeField] string spaceEndingScene;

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
            StartPortalClosing();
        }
    }

    void StartPortalClosing()
    {
        OnActivateSPC.Invoke();
        foreach (AudioSource source in spcClosingSounds)
        {
            source.Play();
        }
        StartCoroutine(DoTransitionScene());
    }

    IEnumerator DoTransitionScene()
    {
        yield return new WaitForSeconds(spcClosingSounds[1].clip.length);

        foreach (GameObject portalObject in portals)
        {
            portalObject.SetActive(false);
        }

        yield return new WaitForSeconds(endingDelaySeconds);

        if (dimensionChecker.IsColliderInLodgeDimension(GameObject.FindWithTag("Player").GetComponent<Collider>()))
        {
            //lodge ending
            Debug.Log("Lodge ending now");
            SceneManager.LoadScene(lodgeEndingScene);
        }
        else
        {
            //space ending
            Debug.Log("Space ending now");
            SceneManager.LoadScene(spaceEndingScene);
        }
    }
}
