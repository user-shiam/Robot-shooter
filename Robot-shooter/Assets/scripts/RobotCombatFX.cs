using UnityEngine;

// Small, bounded effects using existing art: cyan impact sparks and brief
// enemy blood bursts. No persistent emitters or physics debris.
public class RobotCombatFX : MonoBehaviour
{
    static Sprite spark;
    static Material blood;
    static int active;
    public static Sprite Solid { get; private set; }
    public static bool Available => spark;
    struct Shard { public Transform pose; public SpriteRenderer renderer; public Vector2 velocity; public Vector3 size; }
    Shard[] shards;
    SpriteRenderer ghost;
    Vector3 ghostSize;
    float age, lifetime;
    public static void Configure(Sprite art,Material bloodMaterial)
    {
        ResetArt();spark=art;blood=bloodMaterial;active=0;
        Solid=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,1,1),new Vector2(0.5f,0.5f),1);
        Solid.name="Combat UI white pixel";
    }
    public static void ResetArt(){spark=null;blood=null;if(Solid)Destroy(Solid);Solid=null;}
    static RobotCombatFX Create(Vector3 position,Transform owner,int count,float duration,int layer,int order)
    {
        if(!spark || active>=24)return null;
        var root=new GameObject("Robot energy sparks");root.transform.SetParent(owner,true);root.transform.position=position;
        var fx=root.AddComponent<RobotCombatFX>();active++;fx.lifetime=duration;fx.shards=new Shard[count];
        for(int i=0;i<count;i++)
        {
            var r=new GameObject("Spark").AddComponent<SpriteRenderer>();r.transform.SetParent(root.transform,false);r.sprite=spark;r.sortingLayerID=layer;r.sortingOrder=order;
            float angle=(i*360f/count+Random.Range(-18f,18f))*Mathf.Deg2Rad;
            var direction=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
            r.transform.localRotation=Quaternion.Euler(0,0,angle*Mathf.Rad2Deg-90);
            var size=new Vector3(0.035f/spark.bounds.size.x,Random.Range(0.10f,0.18f)/spark.bounds.size.y,1);
            r.transform.localScale=size;
            fx.shards[i]=new Shard{pose=r.transform,renderer=r,velocity=direction*Random.Range(0.7f,1.8f),size=size};
        }
        return fx;
    }
    public static void Impact(Vector3 position,Transform owner,bool enemy,int layer,int order)
    {var fx=Create(position,owner,enemy?5:3,enemy?0.22f:0.16f,layer,order);if(fx && enemy)fx.AddBlood(3);}
    public static void Defeat(SpriteRenderer source,Vector3 position,Transform owner)
    {
        var fx=Create(position,owner,9,0.38f,source?source.sortingLayerID:0,source?source.sortingOrder+2:5);
        if(!fx || !source)return;
        fx.AddBlood(10);
        var r=new GameObject("Enemy shutdown silhouette").AddComponent<SpriteRenderer>();r.transform.SetParent(fx.transform,true);
        r.sprite=source.sprite;r.flipX=source.flipX;r.flipY=source.flipY;r.sortingLayerID=source.sortingLayerID;r.sortingOrder=source.sortingOrder+1;
        r.transform.SetPositionAndRotation(source.transform.position,source.transform.rotation);r.transform.localScale=source.transform.lossyScale;
        fx.ghost=r;fx.ghostSize=r.transform.localScale;
    }
    void AddBlood(int count)
    {
        if(!blood)return;
        var root=new GameObject("Enemy blood burst");root.transform.SetParent(transform,false);
        var system=root.AddComponent<ParticleSystem>();system.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=system.main;main.loop=false;main.playOnAwake=false;main.duration=0.01f;
        main.startLifetime=new ParticleSystem.MinMaxCurve(lifetime*0.35f,lifetime*0.75f);
        main.startSize=new ParticleSystem.MinMaxCurve(0.035f,0.075f);main.startSpeed=0;
        main.startColor=new ParticleSystem.MinMaxGradient(new Color(0.4f,0.03f,0.04f,0.9f),new Color(0.85f,0.1f,0.1f,0.95f));
        main.gravityModifier=0.45f;main.maxParticles=count;main.simulationSpace=ParticleSystemSimulationSpace.Local;
        var emission=system.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)count)});
        var shape=system.shape;shape.enabled=false;
        var velocity=system.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.Local;
        velocity.x=new ParticleSystem.MinMaxCurve(-1.6f,1.6f);velocity.y=new ParticleSystem.MinMaxCurve(0.3f,1.7f);
        velocity.z=new ParticleSystem.MinMaxCurve(0f,0f);
        var fade=system.colorOverLifetime;fade.enabled=true;var gradient=new Gradient();
        gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});fade.color=gradient;
        var size=system.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0.2f));
        var renderer=system.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=blood;
        renderer.sortingLayerID=shards[0].renderer.sortingLayerID;renderer.sortingOrder=shards[0].renderer.sortingOrder+1;
        system.Play();
    }
    void Update()
    {
        age+=Time.deltaTime;float t=Mathf.Clamp01(age/lifetime);
        foreach(var shard in shards)
        {
            shard.pose.localPosition+=(Vector3)(shard.velocity*(Time.deltaTime*Mathf.Exp(-age*5)));
            shard.pose.localScale=shard.size*Mathf.Lerp(1,0.25f,t);
            shard.renderer.color=new Color(0.75f,1,1,(1-t)*(1-t));
        }
        if(ghost){float fade=Mathf.Clamp01(1-age/0.24f);ghost.transform.localScale=ghostSize*Mathf.Lerp(1,0.75f,t);ghost.color=new Color(0.7f,1,1,fade*fade);}
        if(age>=lifetime)Destroy(gameObject);
    }
    void OnDestroy(){active=Mathf.Max(0,active-1);}
}
