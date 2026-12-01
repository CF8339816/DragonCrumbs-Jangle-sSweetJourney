using UnityEngine;
using UnityEngine.InputSystem;

public class MazeJangleController : MonoBehaviour
{
    public float moveSpeed = 1;
    public Rigidbody2D rb;
    public Vector2 moveInput;
    private bool isFacingRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        moveInput = Vector2.zero;
    }
    public void OnMove(InputAction.CallbackContext context)
    {

        moveInput = context.ReadValue<Vector2>();
    }
    private void FlipCharacter()
    {
        //fully reused from jangleController
        isFacingRight = !isFacingRight;//---- checks facing ----CF
        Vector3 currentScale = transform.localScale; // ----selects the parent's scale value asvariable to adjust----CF
        currentScale.x *= -1; // ---- flips sprite packet parrnt through neg x to turn it over / flip direction---- CF
        transform.localScale = currentScale; // ---- sets new scale transform as currnet value---- CF
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        HandleMove();
        
    }

    public void HandleMove()
    {
        
        
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.deltaTime);
        if (moveInput.x > 0 && !isFacingRight) // ---- checks the direction of motion and ensures player sprite parent is facing the direction of motion----CF
        {
            FlipCharacter();
        }
        else if (moveInput.x < 0 && isFacingRight)// -----else flips it the other way if moving the other direction ---- CF
        {
            FlipCharacter();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("MazeEnd"))
        {
            Debug.Log("finished maze");
            //do stuff here
        }
    }

}
