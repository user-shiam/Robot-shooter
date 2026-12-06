using UnityEngine;
public class enemyMovement : MonoBehaviour
{
    public float Espeed;
    public GameObject EnemyG;
    public float chrgeTime;
    Rigidbody2D body; Animator animator; Transform target;
    float chargeAt, home, facing = -1;
    bool returningHome;
    Collider2D sensor;
    void Awake()
    {
        body = GetComponent<Rigidbody2D>(); animator = GetComponentInChildren<Animator>();
        if(body)body.interpolation=RigidbodyInterpolation2D.Interpolate;
        foreach(var c in GetComponents<Collider2D>())if(c.isTrigger){sensor=c;break;}
    }
    void Start() { home = transform.position.x; }
    public void ShiftOrigin(float amount)
    {
        home -= amount;
        if(!body)return;
        // The parent section has already shifted. Reset interpolation history
        // too, so no frame interpolates across the entire origin offset.
        var shifted=transform.position;var interpolation=body.interpolation;
        body.interpolation=RigidbodyInterpolation2D.None;
        body.position=shifted;transform.position=shifted;body.interpolation=interpolation;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponentInParent<playerhealth>();
        if (p && !p.IsDead && (!sensor || sensor.bounds.Intersects(other.bounds)))
        {
            if(target!=p.transform){target = p.transform; chargeAt = Time.time + chrgeTime;}
            // Contact damage uses the separate detection trigger. Solid body
            // contacts must not turn combat into two motors pushing each other.
            foreach(var solid in GetComponents<Collider2D>())
                if(!solid.isTrigger && !other.isTrigger)Physics2D.IgnoreCollision(solid,other,true);
        }
    }
    void OnTriggerExit2D(Collider2D other) { if (target && other.transform == target && (!sensor || !sensor.bounds.Intersects(other.bounds))) target = null; }
    void FixedUpdate()
    {
        if (!body) return;
        bool charging = target && !target.GetComponent<playerhealth>().IsDead && Time.time >= chargeAt;
        float delta=charging ? target.position.x-body.position.x : 0;
        // A contact range prevents overshooting the target and flipping the
        // sprite every physics tick. Damage still applies within 1.3 units.
        float direction = charging && Mathf.Abs(delta)>0.8f ? Mathf.Sign(delta) : 0;
        if(Mathf.Abs(body.position.x-home)>9)returningHome=true;
        if(returningHome && Mathf.Abs(body.position.x-home)<0.3f)returningHome=false;
        if(returningHome)direction=Mathf.Sign(home-body.position.x);
        var floor = Physics2D.Raycast(body.position + new Vector2(direction * 1.5f, 0.4f), Vector2.down, 5, 1 << 8);
        if (!floor) direction = 0;
        body.linearVelocity = new Vector2(direction * Mathf.Clamp(Espeed, 1, 4), body.linearVelocity.y);
        if (animator) animator.SetBool("ischarge", charging || direction != 0);
        if (direction != 0 && direction != facing && EnemyG)
        {
            var s = EnemyG.transform.localScale; s.x *= -1; EnemyG.transform.localScale = s; facing = direction;
        }
    }
}
