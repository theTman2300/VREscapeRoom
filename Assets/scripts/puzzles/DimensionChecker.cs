using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class DimensionChecker : MonoBehaviour
{
    BoxCollider boxCollider;

    private void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    /// <summary>
    /// Check whether a certain collider is inside the lodge dimension
    /// </summary>
    /// <param name="colliderToCheck">The collider that will be checked whther it is in the lodge dimension or not</param>
    /// <returns>Returns true when collider is in lodge dimension</returns>
    public bool IsColliderInLodgeDimension(Collider colliderToCheck)
    {
        Collider[] colliders = Physics.OverlapBox(boxCollider.center, boxCollider.bounds.extents);
        foreach (Collider collider in colliders) 
        { 
            if (colliderToCheck == collider) 
                return true;
        }
        return false;
    }
}
