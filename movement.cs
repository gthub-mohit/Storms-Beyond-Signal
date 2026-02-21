using UnityEngine;
public class movement : MonoBehaviour
{
    public float speed = 3.5f;
    public float jump = 5f;
    private float playerinput;
    private Rigidbody2D rb;
    public Transform groundcheck;
    public LayerMask groundLayer;
    public float rangecheck = 0.2f;
    // private bool wasGrounded;

    private bool isgrounded;
    private Animator anim;
    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        originalScale = transform.localScale;
    }
    void Update()
    {
        //temporary for testing 
        // if (anim.GetBool("isDead"))
        // {
        //     return;
        // }
        playerinput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space) && isgrounded)
        {
            Debug.Log("Jump pressed");
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jump);
            anim.SetTrigger("Jump");
        }
        //temporary for testing 
        // if (Input.GetKeyDown(KeyCode.H))
        // {
        //     anim.SetTrigger("Hurt");
        // }
        //temporary for testing
        // if (Input.GetKeyDown(KeyCode.M))
        // {
        //     anim.SetTrigger("Die");
        //     anim.SetBool("isDead", true);
        // }

        if (playerinput > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }
        else if (playerinput < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }

        if (anim != null)
        {
            anim.SetBool("isRunning", playerinput != 0);

        }
    }
    void FixedUpdate()
    {
        isgrounded = Physics2D.OverlapCircle(groundcheck.position, rangecheck, groundLayer);
        rb.linearVelocity = new Vector2(playerinput * speed, rb.linearVelocity.y);

    }
    void OnDrawGizmosSelected()
    {
        if (groundcheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundcheck.position, rangecheck);
        }
    }

}