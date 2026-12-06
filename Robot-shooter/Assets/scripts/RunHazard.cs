using UnityEngine;
public class RunHazard : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D other)
    {
        var p = other.GetComponentInParent<playerhealth>();
        if (p) p.addDamage(15);
    }
}
