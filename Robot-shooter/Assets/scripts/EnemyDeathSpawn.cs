using UnityEngine;
[DefaultExecutionOrder(160)]
public class EnemyDeathSpawn : MonoBehaviour
{
    EndlessRun run;
    Transform section, marker;
    GameObject prefab;
    SpriteRenderer actor;
    EndlessProgression.Difficulty difficulty;
    bool released;
    public bool WillSplit { get; private set; }
    public void Configure(EndlessRun owner,Transform terrain,GameObject source,long level,bool split)
    {
        run=owner;section=terrain;prefab=source;difficulty=new EndlessProgression.Difficulty(level);WillSplit=split;
        if(!split || !RobotCombatFX.Solid)return;
        actor=GetComponentInChildren<SpriteRenderer>();
        marker=new GameObject("Splitter marker").transform;marker.SetParent(transform,false);
        for(int i=0;i<2;i++)
        {
            var r=new GameObject("Split signal").AddComponent<SpriteRenderer>();r.transform.SetParent(marker,false);r.sprite=RobotCombatFX.Solid;
            r.transform.localPosition=new Vector3(i*0.13f-0.065f,0,0);r.transform.localRotation=Quaternion.Euler(0,0,45);r.transform.localScale=Vector3.one*0.065f;
            r.color=new Color(0.45f,0.95f,1);r.sortingLayerID=actor.sortingLayerID;r.sortingOrder=actor.sortingOrder+24;
        }
    }
    void LateUpdate(){if(marker && actor)marker.position=new Vector3(actor.bounds.center.x,actor.bounds.max.y+0.32f,actor.transform.position.z);}
    public void Release()
    {
        if(released || !WillSplit || !run || !section)return;
        released=true;run.SpawnSplitChildren(prefab,section,transform.position,difficulty);
    }
}
