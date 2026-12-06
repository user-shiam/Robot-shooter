using UnityEngine;
public class enemyDamage : MonoBehaviour
{
    public float damage, damagerate, pushBackForec;
    float nextdamage;
    public void ArmAfter(float seconds){nextdamage=Time.time+Mathf.Max(0,seconds);}
    void OnTriggerStay2D(Collider2D other)
    {
        var health = other.GetComponentInParent<playerhealth>();
        if (!health || health.IsDead || Time.time < nextdamage) return;
        if (Mathf.Abs(health.transform.position.x-transform.position.x)>1.3f || Mathf.Abs(health.transform.position.y-transform.position.y)>1.8f) return;
        nextdamage = Time.time + Mathf.Max(0.1f, damagerate);
        health.addDamage(damage);
        var body = other.attachedRigidbody;
        if (body && !health.IsDead)
            body.AddForce(new Vector2(Mathf.Sign(body.position.x - transform.position.x), 0.25f) * Mathf.Min(pushBackForec, 5), ForceMode2D.Impulse);
    }
}
