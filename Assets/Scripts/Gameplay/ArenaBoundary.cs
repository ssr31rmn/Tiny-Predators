using UnityEngine;

public class ArenaBoundary : MonoBehaviour
{
    public void IgnoreFishCollider(Collider2D fishCollider)
    {
        if (fishCollider == null)
        {
            return;
        }

        Collider2D[] boundaryColliders = GetComponentsInChildren<Collider2D>(true);
        foreach (Collider2D boundaryCollider in boundaryColliders)
        {
            if (boundaryCollider != null && boundaryCollider != fishCollider)
            {
                Physics2D.IgnoreCollision(fishCollider, boundaryCollider);
            }
        }
    }

    public static bool IsBoundaryCollider(Collider2D collider)
    {
        return collider != null && collider.GetComponentInParent<ArenaBoundary>() != null;
    }
}
