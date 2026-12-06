using UnityEngine;

public class RepairHover : MonoBehaviour
{
    Vector3 restingPosition;
    void OnEnable() { restingPosition=transform.localPosition; }
    void Start() { restingPosition=transform.localPosition; }
    void Update()
    {
        transform.localPosition=restingPosition+Vector3.up*(Mathf.Sin(Time.time*2.5f+restingPosition.x)*0.08f);
    }
}
