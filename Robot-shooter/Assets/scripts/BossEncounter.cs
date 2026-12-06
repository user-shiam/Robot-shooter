using UnityEngine;
public class BossEncounter : MonoBehaviour
{
    EndlessRun run;
    ememyhealth health;
    Rigidbody2D body,hero;
    playerhealth heroHealth;
    Animator animator;
    Transform visual;
    SpriteRenderer warning;
    long level;
    enum Stage{Approach,Windup,Dash,Recover}
    Stage stage;
    float until,direction=-1,facing=-1;
    bool animationParameter;
    public float Health => health?Mathf.Max(0,health.CurrentHealth):0;
    public float MaximumHealth => health?health.enemymaxhealth:1;
    public long Level => level;
    public bool Enraged => Health<MaximumHealth*0.5f;
    public bool Warning => stage==Stage.Windup;
    public void Configure(EndlessRun owner,long number)
    {
        run=owner;level=number;health=GetComponent<ememyhealth>();body=GetComponent<Rigidbody2D>();
        hero=run.player.GetComponent<Rigidbody2D>();heroHealth=run.player.GetComponent<playerhealth>();
        var old=GetComponent<enemyMovement>();old.enabled=false;visual=old.EnemyG.transform;animator=GetComponentInChildren<Animator>();
        if(animator)foreach(var parameter in animator.parameters)if(parameter.name=="ischarge")animationParameter=true;
        warning=new GameObject("Boss charge warning").AddComponent<SpriteRenderer>();warning.transform.SetParent(transform.parent,false);warning.sprite=RobotCombatFX.Solid;
        var art=GetComponentInChildren<SpriteRenderer>();warning.sortingLayerID=art.sortingLayerID;warning.sortingOrder=art.sortingOrder+3;warning.enabled=false;
    }
    void FixedUpdate()
    {
        if(!run || !body || !health || health.IsDead)return;
        float delta=hero.position.x-body.position.x;
        bool active=run.State==EndlessRun.Phase.Playing && !heroHealth.IsDead && Mathf.Abs(delta)<20;
        if(!active){body.linearVelocity=new Vector2(0,body.linearVelocity.y);warning.enabled=false;if(animationParameter)animator.SetBool("ischarge",false);run.HideBoss(this);return;}
        run.ShowBoss(this);
        float speed=0;
        if(stage==Stage.Approach)
        {
            if(Mathf.Abs(delta)>8)speed=Mathf.Sign(delta)*1.3f;
            else{direction=delta>=0?1:-1;stage=Stage.Windup;until=Time.time+(Enraged?0.45f:0.7f);}
        }
        else if(stage==Stage.Windup && Time.time>=until){stage=Stage.Dash;until=Time.time+0.75f;}
        else if(stage==Stage.Dash){speed=direction*(Enraged?5.7f:4.7f);if(Time.time>=until){stage=Stage.Recover;until=Time.time+(Enraged?0.65f:1.0f);speed=0;}}
        else if(stage==Stage.Recover && Time.time>=until)stage=Stage.Approach;
        float local=transform.parent.InverseTransformPoint(body.position).x;
        if((local<6&&speed<0)||(local>22&&speed>0))speed=0;
        body.linearVelocity=new Vector2(speed,body.linearVelocity.y);
        if(animationParameter)animator.SetBool("ischarge",stage==Stage.Dash);
        float face=stage==Stage.Windup||stage==Stage.Dash?direction:delta>=0?1:-1;
        if(face!=facing){var scale=visual.localScale;scale.x*=-1;visual.localScale=scale;facing=face;}
        warning.enabled=stage==Stage.Windup;
        if(warning.enabled){warning.transform.position=new Vector3(body.position.x+direction*2,body.position.y+0.04f,0);warning.transform.localScale=new Vector3(4,0.055f,1);warning.color=new Color(1,0.65f,0.24f,0.4f+0.3f*Mathf.Sin(Time.time*18));}
    }
    public void Defeated(){if(run)run.BossDefeated(this);}
    void OnDestroy(){if(warning)Destroy(warning.gameObject);if(run)run.HideBoss(this);}
}
