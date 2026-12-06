using UnityEngine;
public class projecttilecontroller : MonoBehaviour
{
    public float bulltespeed;
    Rigidbody2D body;
    void Awake()
    {
        body = GetComponent<Rigidbody2D>(); body.gravityScale = 0;
        body.linearVelocity = (Vector2)transform.right * Mathf.Clamp(bulltespeed, 14, 30);
        Destroy(gameObject, 2.5f);
    }
    public void removeforec() { if (body) body.linearVelocity = Vector2.zero; }
}
