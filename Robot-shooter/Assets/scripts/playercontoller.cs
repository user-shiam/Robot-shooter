using UnityEngine;
using UnityEngine.EventSystems;

public class Playercontoller : MonoBehaviour
{
    public float maxspeed;
    public LayerMask groundlayer;
    public Transform groundchack;
    public float jumph;
    public Transform gunt;
    public GameObject bullte;
    public SpriteRenderer shotFlash;
    Rigidbody2D body;
    Animator animator;
    bool facingRight = true, jumpQueued;
    float horizontal, nextShot, lastGrounded = -1;
    float landingUntil, flashUntil, firePoseUntil;
    bool refinedAnimations, firing;
    Collider2D support;
    RunMovingPlatform riding;
    public bool ControlsEnabled { get; set; } = true;
    public bool Grounded { get; private set; }
    public bool HasDeathAnimation => refinedAnimations;
    public float JumpVelocity => jumph * Time.fixedDeltaTime / GetComponent<Rigidbody2D>().mass;
    void Awake()
    {
        body = GetComponent<Rigidbody2D>(); animator = GetComponent<Animator>();
        foreach(var parameter in animator.parameters)if(parameter.name=="landing")refinedAnimations=true;
        animator.SetBool("isground",true);
        if(shotFlash)shotFlash.enabled=false;
    }
    void Update()
    {
        if (!ControlsEnabled || Time.timeScale == 0) { ClearInput(); return; }
        horizontal = Mathf.Clamp(Input.GetAxisRaw("Horizontal") + RunTouchButton.Horizontal, -1, 1);
        if (Input.GetButtonDown("Jump") || RunTouchButton.ConsumeJump()) jumpQueued = true;
        bool uiPointer = EventSystem.current && EventSystem.current.IsPointerOverGameObject();
        // The original project's Fire1 axis is X, not mouse 0. Keep that
        // binding while explicitly supporting the advertised mouse control.
        bool fireRequested = RunTouchButton.FireHeld ||
            (Input.touchCount == 0 && !uiPointer && (Input.GetMouseButton(0) || Input.GetButton("Fire1")));
        if (fireRequested && Time.time >= nextShot && bullte && gunt)
        {
            nextShot = Time.time + 0.25f;
            Instantiate(bullte, gunt.position, Quaternion.Euler(0, 0, facingRight ? 0 : 180));
            flashUntil=Time.time+0.055f;
            firePoseUntil=Time.time+0.25f;
        }
        // A short tap must still show the complete four-frame firing action.
        firing = fireRequested || Time.time < firePoseUntil;
        animator.SetBool("fire", firing);
    }
    void FixedUpdate()
    {
        if (!ControlsEnabled) return;
        bool wasGrounded=Grounded;
        var contact=groundchack?Physics2D.OverlapCircle(groundchack.position,0.14f,groundlayer):null;
        if(contact!=support){support=contact;riding=support?support.GetComponent<RunMovingPlatform>():null;}
        Vector2 carry=riding?riding.Velocity:Vector2.zero;
        Grounded = body.linearVelocity.y-carry.y<=0.1f && contact;
        if(Grounded && !wasGrounded && body.linearVelocity.y<=0)landingUntil=Time.time+0.12f;
        if (Grounded) lastGrounded = Time.time;
        body.linearVelocity = new Vector2(horizontal * maxspeed+(Grounded?carry.x:0), Grounded?carry.y:body.linearVelocity.y);
        if (jumpQueued)
        {
            if (Time.time - lastGrounded <= 0.1f)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, 0);
                body.AddForce(Vector2.up * jumph * Time.fixedDeltaTime, ForceMode2D.Impulse);
                Grounded = false; lastGrounded = -1;
            }
            jumpQueued = false;
        }
        animator.SetBool("isground", Grounded);
        animator.SetFloat("vspeed", body.linearVelocity.y);
        animator.SetFloat("speed", Mathf.Abs(horizontal));
        if(refinedAnimations)animator.SetBool("landing",Grounded && Time.time<landingUntil && Mathf.Abs(horizontal)<0.1f && !firing);
        if ((horizontal > 0 && !facingRight) || (horizontal < 0 && facingRight))
        {
            facingRight = !facingRight;
            var scale = transform.localScale; scale.x *= -1; transform.localScale = scale;
        }
    }
    void LateUpdate() { if(shotFlash)shotFlash.enabled=ControlsEnabled && Time.timeScale>0 && Time.time<flashUntil; }
    public void PlayDeath() { if(refinedAnimations)animator.SetBool("dead",true); }
    public void ClearInput()
    {
        horizontal=0;jumpQueued=false;firing=false;flashUntil=0;firePoseUntil=0;
        if(animator)animator.SetBool("fire",false);
        if(shotFlash)shotFlash.enabled=false;
    }
    void OnDisable() { ClearInput(); RunTouchButton.Clear(); }
    void OnApplicationFocus(bool focus) { if (!focus) { ClearInput(); RunTouchButton.Clear(); } }
}
