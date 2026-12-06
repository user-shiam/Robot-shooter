using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class RunTouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum Action { Left, Right, Jump, Fire }
    public Action action;
    static readonly HashSet<RunTouchButton> held = new HashSet<RunTouchButton>();
    static bool jump;
    int pointer = int.MinValue;
    public static float Horizontal { get { float x=0; foreach(var b in held) { if(b.action==Action.Left)x--; if(b.action==Action.Right)x++; } return Mathf.Clamp(x,-1,1); } }
    public static bool FireHeld { get { foreach(var b in held) if(b.action==Action.Fire)return true; return false; } }
    public static bool ConsumeJump() { bool value=jump; jump=false; return value; }
    public static void Clear() { foreach(var b in held) b.pointer=int.MinValue; held.Clear(); jump=false; }
    public void OnPointerDown(PointerEventData e)
    {
        if(pointer!=int.MinValue)return;
        pointer=e.pointerId; held.Add(this); if(action==Action.Jump)jump=true;
    }
    public void OnPointerUp(PointerEventData e) { if(e.pointerId==pointer){held.Remove(this);pointer=int.MinValue;} }
    void OnDisable() { held.Remove(this);pointer=int.MinValue; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Clear(); }
}
