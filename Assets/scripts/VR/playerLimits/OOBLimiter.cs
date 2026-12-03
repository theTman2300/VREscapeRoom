using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class OOBLimiter : MonoBehaviour
{
    [SerializeField] GameObject OOBCanvas;
    [SerializeField] SnapTurnProvider snapTurn;
    [SerializeField] ContinuousMoveProvider movement;

    int oobTriggerCount = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("OOBTrigger")) return;

        oobTriggerCount++;
        OOBCanvas.SetActive(true);
        snapTurn.enabled = false;
        movement.enabled = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("OOBTrigger")) return;

        oobTriggerCount--;
        if (oobTriggerCount == 0)
        {
            OOBCanvas.SetActive(false);
            snapTurn.enabled = true;
            movement.enabled = true;
        }
    }
}
