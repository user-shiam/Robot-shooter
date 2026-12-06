using UnityEngine;
using UnityEngine.EventSystems;
public class RunButtonFeedback : MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerEnterHandler,IPointerExitHandler
{
    bool pressed,hover;
    public void OnPointerDown(PointerEventData e){pressed=true;}
    public void OnPointerUp(PointerEventData e){pressed=false;}
    public void OnPointerEnter(PointerEventData e){hover=true;}
    public void OnPointerExit(PointerEventData e){hover=false;}
    void Update(){float target=pressed?0.96f:hover?1.015f:1;transform.localScale=Vector3.Lerp(transform.localScale,Vector3.one*target,1-Mathf.Exp(-24*Time.unscaledDeltaTime));}
    void OnDisable(){pressed=hover=false;transform.localScale=Vector3.one;}
}
