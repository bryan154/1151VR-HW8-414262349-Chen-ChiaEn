using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    Rigidbody2D body;
    Animator animator;
    float direction;
    bool jump;
    bool leaving;
    readonly ContactPoint2D[] contacts = new ContactPoint2D[12];

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        direction = (Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        jump |= Input.GetKeyDown(KeyCode.Space);
        if (direction != 0) transform.localScale = new Vector3(direction, 1, 1);
        if (transform.position.y < -3 && !leaving)
        {
            leaving = true;
            SceneManager.LoadScene("GameScene");
        }
    }

    void FixedUpdate()
    {
        bool grounded = false;
        int count = body.GetContacts(contacts);
        for (int i = 0; i < count; i++)
            grounded |= contacts[i].normal.y > 0.65f;
        body.linearVelocity = new Vector2(direction * 4.4f, body.linearVelocity.y);
        if (jump && grounded)
        {
            body.AddForce(Vector2.up * 10.8f, ForceMode2D.Impulse);
            grounded = false;
        }
        animator.SetBool("Walking", grounded && direction != 0);
        jump = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (leaving || !other.CompareTag("Finish")) return;
        leaving = true;
        SceneManager.LoadScene("ClearScene");
    }
}
