using UnityEngine;

public class FallTeleporter : MonoBehaviour
{
    [SerializeField] Transform teleportLocation;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        other.transform.position = teleportLocation.position;
    }
}
