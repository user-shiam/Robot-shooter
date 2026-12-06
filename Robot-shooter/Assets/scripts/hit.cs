using UnityEngine;
public class hit : MonoBehaviour
{
    public float wdamage;
    public GameObject explationeffect;
    projecttilecontroller projectile; bool hitAlready;
    void Awake() { projectile = GetComponentInParent<projecttilecontroller>(); }
    void OnTriggerEnter2D(Collider2D other) { Hit(other); }
    void OnTriggerStay2D(Collider2D other) { Hit(other); }
    void Hit(Collider2D other)
    {
        if (hitAlready || (other.isTrigger && !other.GetComponent<EnemyHitbox>())) return;
        var enemy = other.GetComponentInParent<ememyhealth>();
        if (!enemy && other.gameObject.layer != 8) return;
        hitAlready = true;
        var owner=enemy?enemy.transform.parent:other.transform.parent;
        if (enemy) enemy.adddamage(wdamage);
        if(RobotCombatFX.Available)
        {
            var visual=GetComponent<SpriteRenderer>();
            RobotCombatFX.Impact(transform.position,owner,enemy,visual?visual.sortingLayerID:0,5);
        }
        else if (explationeffect) { var effect = Instantiate(explationeffect, transform.position, transform.rotation); Destroy(effect, 1); }
        Destroy(projectile ? projectile.gameObject : gameObject);
    }
}
