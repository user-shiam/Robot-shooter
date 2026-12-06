using UnityEngine;
// Marks the visible creature's damage area, distinct from its large AI sensor.
[DefaultExecutionOrder(130)]
public class EnemyHitbox : MonoBehaviour
{
    public SpriteRenderer art;
    BoxCollider2D box;
    Vector2 previousSize;
    void Awake(){box=GetComponent<BoxCollider2D>();}
    void LateUpdate()
    {
        if(!art || !box)return;
        var scale=transform.lossyScale;var bounds=art.bounds;
        Vector2 size=new Vector2(bounds.size.x/Mathf.Abs(scale.x),bounds.size.y/Mathf.Abs(scale.y))*0.9f;
        if((size-previousSize).sqrMagnitude<0.000001f)return;
        box.size=size;box.offset=transform.InverseTransformPoint(bounds.center);previousSize=size;
    }
}
