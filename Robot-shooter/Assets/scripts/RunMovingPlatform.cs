using UnityEngine;
[DefaultExecutionOrder(-50)]
public class RunMovingPlatform : MonoBehaviour
{
    Rigidbody2D body;
    Vector3 home;
    Vector2 travel;
    float clock,period;
    public Vector2 Velocity { get; private set; }
    public void Configure(Vector2 motion,float duration,float phase)
    {
        home=transform.localPosition;travel=motion;period=duration;clock=phase;
        body=gameObject.AddComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;
        body.constraints=RigidbodyConstraints2D.FreezeRotation;
        Vector3 position=transform.parent.TransformPoint(home+(Vector3)(travel*Mathf.Sin(clock*2*Mathf.PI/period)));
        body.position=position;transform.position=position;body.interpolation=RigidbodyInterpolation2D.Interpolate;
    }
    void FixedUpdate()
    {
        clock+=Time.fixedDeltaTime;
        Vector3 local=home+(Vector3)(travel*Mathf.Sin(clock*2*Mathf.PI/period));
        Vector2 target=transform.parent.TransformPoint(local);
        Velocity=(target-body.position)/Time.fixedDeltaTime;body.MovePosition(target);
    }
    public void ShiftOrigin()
    {
        var position=transform.position;var interpolation=body.interpolation;body.interpolation=RigidbodyInterpolation2D.None;
        body.position=position;transform.position=position;body.interpolation=interpolation;Velocity=Vector2.zero;
    }
}
