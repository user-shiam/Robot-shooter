using UnityEngine;
[DefaultExecutionOrder(100)]
public class EnemyVisualAnchor : MonoBehaviour
{
    public Transform offset;
    public SpriteRenderer art;
    void LateUpdate()
    {
        if(!offset || !art)return;
        var bounds=art.bounds;var origin=transform.position;
        offset.position+=new Vector3(origin.x-bounds.center.x,origin.y-bounds.min.y,0);
    }
}
