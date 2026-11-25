using System.Collections;
using UnityEngine;

public class PlayerClimb : MonoBehaviour
{
    [SerializeField] private float climbSpeed = 3f;

    private Rigidbody2D rb;
    private Collider2D col;
    private float normalGravity;
    private ClimbZone zone;   // trunchiul în care se află acum (sau null)
    private bool climbing;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        normalGravity = rb.gravityScale;
    }

    void Update()
    {
        float v = Input.GetAxisRaw("Vertical"); // W/S sau săgeți

        if (zone != null && !climbing && Mathf.Abs(v) > 0.1f)
            StartClimb(v);

        if (climbing && Input.GetButtonDown("Jump"))
            StopClimb(); // se desprinde de trunchi
    }

    void FixedUpdate()
    {
        if (!climbing) return;
        float v = Input.GetAxisRaw("Vertical");
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, v * climbSpeed); // fără tastă = stă pe loc
    }

    private void StartClimb(float v)
    {
        climbing = true;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        // coboară de pe coroană: o "deschidem" scurt, ca să treacă prin ea
        if (v < 0f && zone.canopy != null)
            StartCoroutine(DropThrough(zone.canopy));
    }

    private IEnumerator DropThrough(Collider2D canopy)
    {
        Physics2D.IgnoreCollision(col, canopy, true);
        yield return new WaitForSeconds(0.5f);
        Physics2D.IgnoreCollision(col, canopy, false);
    }

    private void StopClimb()
    {
        climbing = false;
        rb.gravityScale = normalGravity;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        ClimbZone z = other.GetComponent<ClimbZone>();
        if (z != null) zone = z;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (zone != null && other.GetComponent<ClimbZone>() == zone)
        {
            zone = null;
            if (climbing) StopClimb(); // a ieșit de pe trunchi (sus, jos sau în lateral)
        }
    }

    void OnDisable()
    {
        if (climbing) StopClimb();
    }
}
