using System;
using UnityEngine;
using UnityEngine.UI;
public class playerhealth : MonoBehaviour
{
    public float fullhealth;
    public GameObject deathFX;
    public AudioClip p_hurt, pDeath;
    public restart theGamemanager;
    public Text gameover, win;
    public Slider healthslider;
    public Image DamageScreen;
    public event Action Died;
    public bool IsDead { get; private set; }
    public float CurrentHealth { get; private set; }
    AudioSource audioSource; float nextDamage;
    SpriteRenderer sprite;
    Color normalColor;
    float flashUntil;
    void Awake()
    {
        CurrentHealth=fullhealth;audioSource=GetComponent<AudioSource>();
        sprite=GetComponent<SpriteRenderer>();if(sprite)normalColor=sprite.color;
    }
    void Start() { UpdateHealth(); }
    void Update()
    {
        if(DamageScreen)DamageScreen.color=Color.Lerp(DamageScreen.color,Color.clear,6*Time.deltaTime);
        if(sprite)sprite.color=Time.time<flashUntil?new Color(1,0.5f,0.35f,normalColor.a):normalColor;
    }
    void UpdateHealth() { if (healthslider) { healthslider.maxValue = fullhealth; healthslider.value = CurrentHealth; } }
    public void addDamage(float damage)
    {
        if (IsDead || damage <= 0 || Time.time < nextDamage) return;
        nextDamage = Time.time + 0.45f;
        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        flashUntil=Time.time+0.12f;
        if (audioSource && p_hurt) audioSource.PlayOneShot(p_hurt);
        if (DamageScreen) DamageScreen.color = new Color(0.8f, 0.1f, 0.05f, 0.2f);
        UpdateHealth(); if (CurrentHealth <= 0) makeDaed();
    }
    public void addHealth(float amount)
    {
        if (IsDead) return;
        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0, fullhealth); UpdateHealth();
    }
    public void makeDaed()
    {
        if (IsDead) return;
        IsDead = true; CurrentHealth = 0; UpdateHealth();
        var control = GetComponent<Playercontoller>();
        if (control) { control.ControlsEnabled = false; control.ClearInput(); control.PlayDeath(); }
        var body = GetComponent<Rigidbody2D>(); if (body) body.linearVelocity = Vector2.zero;
        if (audioSource && pDeath) audioSource.PlayOneShot(pDeath);
        if (deathFX && !(control && control.HasDeathAnimation))
        { var effect = Instantiate(deathFX, transform.position, Quaternion.identity); Destroy(effect, 0.4f); }
        if (Died != null) Died.Invoke();
        else
        {
            if (gameover && gameover.GetComponent<Animator>()) gameover.GetComponent<Animator>().SetTrigger("g-chack");
            if (theGamemanager) theGamemanager.restartGame();
        }
    }
    public void completeGame()
    {
        if (Died != null) return;
        if (win && win.GetComponent<Animator>()) win.GetComponent<Animator>().SetTrigger("win-chack");
        GetComponent<Playercontoller>().ControlsEnabled = false;
    }
}
