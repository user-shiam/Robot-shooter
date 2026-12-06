using UnityEngine;
using UnityEngine.UI;
public class ememyhealth : MonoBehaviour
{
    public float enemymaxhealth;
    public AudioClip deathsound;
    public GameObject enemydeathFX;
    public Slider enemyslider;
    public bool drop;
    public GameObject theDrop;
    float currenthealth; bool dead;
    public float CurrentHealth => currenthealth;
    public bool IsDead => dead;
    void OnEnable() { SetMaximumHealth(enemymaxhealth); }
    public void SetMaximumHealth(float value)
    {
        enemymaxhealth=Mathf.Max(1,value);currenthealth=enemymaxhealth;dead=false;
        if(enemyslider){enemyslider.maxValue=enemymaxhealth;enemyslider.value=currenthealth;}
    }
    void Start() { if (enemyslider) { enemyslider.maxValue = enemymaxhealth; enemyslider.value = currenthealth; } }
    public void adddamage(float damage)
    {
        if (dead || damage <= 0) return;
        currenthealth -= damage;
        if(RobotCombatFX.Available)
        {
            var feedback=GetComponent<EnemyCombatFeedback>();if(!feedback)feedback=gameObject.AddComponent<EnemyCombatFeedback>();
            feedback.Show(currenthealth,enemymaxhealth);
        }
        if (enemyslider) { enemyslider.gameObject.SetActive(true); enemyslider.value = currenthealth; }
        if (currenthealth > 0) return;
        dead = true;
        var boss=GetComponent<BossEncounter>();if(boss)boss.Defeated();
        var split=GetComponent<EnemyDeathSpawn>();if(split)split.Release();
        var movement = GetComponentInParent<enemyMovement>();
        GameObject root = movement ? movement.gameObject : gameObject;
        Transform owner = root.transform.parent;
        if (deathsound) AudioSource.PlayClipAtPoint(deathsound, transform.position, 0.4f);
        if(RobotCombatFX.Available)
        {
            var visual=root.GetComponentInChildren<SpriteRenderer>();
            RobotCombatFX.Defeat(visual,visual?visual.bounds.center:root.transform.position,owner);
        }
        else if (enemydeathFX) { var fx = Instantiate(enemydeathFX, transform.position, Quaternion.identity, owner); Destroy(fx, 1.5f); }
        if (drop && theDrop) Instantiate(theDrop, transform.position, Quaternion.identity, owner);
        Destroy(root);
    }
}
