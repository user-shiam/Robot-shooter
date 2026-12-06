using UnityEngine;

[DefaultExecutionOrder(150)]
public class EnemyCombatFeedback : MonoBehaviour
{
    SpriteRenderer actor, back, fill;
    Color normal;
    Transform bar;
    float shownUntil, flashUntil, ratio;
    void Awake(){actor=GetComponentInChildren<SpriteRenderer>();if(actor)normal=actor.color;}
    public void Show(float current,float maximum)
    {
        shownUntil=Time.time+1.4f;flashUntil=Time.time+0.09f;ratio=Mathf.Clamp01(current/maximum);
        if(bar || !actor || !RobotCombatFX.Solid)return;
        bar=new GameObject("Enemy hull indicator").transform;bar.SetParent(transform,false);
        back=Part("Track",new Color(0.025f,0.07f,0.09f),new Vector3(1,0.085f,1),0);
        fill=Part("Remaining hull",new Color(0.4f,0.9f,0.92f),new Vector3(0.94f,0.035f,1),1);
    }
    SpriteRenderer Part(string name,Color color,Vector3 scale,int order)
    {
        var r=new GameObject(name).AddComponent<SpriteRenderer>();r.transform.SetParent(bar,false);r.sprite=RobotCombatFX.Solid;r.color=color;
        r.transform.localScale=scale;r.sortingLayerID=actor.sortingLayerID;r.sortingOrder=actor.sortingOrder+20+order;return r;
    }
    void LateUpdate()
    {
        if(!actor)return;
        actor.color=Time.time<flashUntil?new Color(0.55f,1,1,normal.a):normal;
        if(!bar)return;
        float alpha=Mathf.Clamp01((shownUntil-Time.time)/0.3f);
        bar.gameObject.SetActive(alpha>0);
        bar.position=new Vector3(actor.bounds.center.x,actor.bounds.max.y+0.15f,actor.transform.position.z);
        back.color=new Color(0.025f,0.07f,0.09f,alpha);
        fill.color=new Color(0.4f,0.9f,0.92f,alpha);
        fill.transform.localScale=new Vector3(0.94f*ratio,0.035f,1);fill.transform.localPosition=new Vector3(-0.47f*(1-ratio),0,0);
    }
}
