using UnityEngine;
public class EnemySpawnAnimation : MonoBehaviour
{
    Transform visual;
    Vector3 size;
    float age;
    public void Begin(SpriteRenderer renderer){visual=renderer.transform;size=visual.localScale;visual.localScale=size*0.25f;}
    void LateUpdate()
    {
        if(!visual){Destroy(this);return;}
        age+=Time.deltaTime;float t=Mathf.Clamp01(age/0.16f);
        visual.localScale=size*Mathf.Lerp(0.25f,1,1-Mathf.Pow(1-t,3));
        if(t>=1)Destroy(this);
    }
}
