using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static UnityEngine.UIElements.UxmlAttributeDescription;



#region coder & project
/// <summary>
<<<<<<< HEAD
/// NSCC GAME2065/4087/Game Development III(B)/Cameron,Jordan
/// Jam 3 :DragonCrumbs: Jangle's Sweet Journey
/// team: Chris French, Percy Hebb, Kevin Card, Myranda Roy
/// Coder current script: Chris French Second Year NSCC Game Programming 
/// Additions / annotations:
/// code review: 
/// </summary>
#endregion

=======
/// GAME2065/4087/Game Development III(B)/Cameron,Jordan
/// Dragon Crumbs: Jangle's SweetJourney GameJam3 Percy Hebb, Chris French, Kevin Card, Myranda Roy
/// Coder current script: Chris French Second Year NSCC Game Programming
/// Additions / annotations: Fixed floating jump bugs, established clear gravity transitions, integrated Blend Tree parameters.
/// </summary>
#endregion
>>>>>>> FlightBlends-CF

[RequireComponent(typeof(Rigidbody2D))]
public class JangleController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpSpeed = 12f;
    [SerializeField] private float glideSpeed = -1.5f; // ----Gentle downward speed cap for glide---- CF
    [SerializeField] private GameObject interactPromptUI; //----setting up  interacxt popup----CF

<<<<<<< HEAD
    [Header("References")]
    [SerializeField] private GameObject jangleFlame; // ----set firebreath object----CF
    [SerializeField] private GameObject interactPromptUI; //----setting up  interacxt popup----CF
    private AddAudio addAudio;
=======
    private AddAudio addAudio;

>>>>>>> FlightBlends-CF
    private PlayerControls inputActions;
    private Vector2 moveInput;
    private Rigidbody2D rb2d;

<<<<<<< HEAD
    private bool isGliding = false;
    public bool flameOn = false;
    private bool isFacingRight = false;
    public bool isBaking = false;
    void Awake()
=======
    public Animator JangleAniControllerFireAnis;
    public GameObject Fire;
    public GameObject BakeFire;

    [Header("References")]
    [SerializeField] private GameObject jangleFlame; // ----set firebreath object----CF
    [SerializeField] private GameObject jangleBake; // ----set fireBake object----CF



    public bool isGliding = false;
    public bool flameOn = false;
    public bool isBaking = false;
    public bool isFacingRight = false; // Set to true if Jangle's default sprite faces right
    public bool isGrounded = false;

    private void Awake()
>>>>>>> FlightBlends-CF
    {
        BootStrappin bootStrappin = FindFirstObjectByType<BootStrappin>();
        if (bootStrappin != null)
        {
            bootStrappin.FindManagers();
        }
<<<<<<< HEAD
        //Changed cause the code below throws a couple of random errors depending on load orders ensures first load 
        //BootStrappin bootStrappin = FindFirstObjectByType<BootStrappin>();
        //bootStrappin.FindManagers();
        addAudio = FindFirstObjectByType<AddAudio>();
        inputActions = new PlayerControls();
        rb2d = GetComponent<Rigidbody2D>();
        if (interactPromptUI != null) interactPromptUI.SetActive(false);
        if (rb2d.gravityScale == 0)// ----maks sure rigid body handles gravity---- CF
=======

        inputActions = new PlayerControls();
        rb2d = GetComponent<Rigidbody2D>();
        addAudio = FindFirstObjectByType<AddAudio>();
        if (interactPromptUI != null) interactPromptUI.SetActive(false);
        if (rb2d.gravityScale == 0) // ----makes sure rigid body handles gravity---- CF
>>>>>>> FlightBlends-CF
        {
            rb2d.gravityScale = 1.5f; // ----tweaking gravity value for feel of game play---- CF
        }
    }

    void Start()
    {
        isGrounded = true;
        if (JangleAniControllerFireAnis == null)
        {
            JangleAniControllerFireAnis = GetComponent<Animator>();
        }
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();

        inputActions.Player.Move.performed += OnMoveInput; // ---- WASD Movement ---- CF
        inputActions.Player.Move.canceled += OnMoveStopped;

        inputActions.Player.JumpGlide.performed += OnJumpGlideInput; // ---- Spacebar Jump & Glide ---- CF
        inputActions.Player.JumpGlide.canceled += OnJumpGlideStopped;

<<<<<<< HEAD
        inputActions.Player.FireBreath.performed += OnFireBreathInput;   // ----Ctrl either left or right  Fire Breath  changed from shift to avoid sticky keys if player spams breath---- CF
=======
        inputActions.Player.FireBreath.performed += OnFireBreathInput; // ----Ctrl either left or right Fire Breath changed from shift to avoid sticky keys if player spams breath---- CF
>>>>>>> FlightBlends-CF
        inputActions.Player.FireBreath.canceled += OnFireBreathStopped;

        inputActions.Player.Interact.performed += OnInteract;
    }

    private void OnDisable()
    {
        inputActions.Player.Move.performed -= OnMoveInput;
        inputActions.Player.Move.canceled -= OnMoveStopped;

        inputActions.Player.JumpGlide.performed -= OnJumpGlideInput;
        inputActions.Player.JumpGlide.canceled -= OnJumpGlideStopped;

        inputActions.Player.FireBreath.performed -= OnFireBreathInput;
        inputActions.Player.FireBreath.canceled -= OnFireBreathStopped;

        inputActions.Player.Interact.performed -= OnInteract;

        inputActions.Player.Disable();
    }

    //  direct E-key fallback in case PlayerControls.Player.Interact isn't bound to Keyboard E
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame && currentInteractable != null)
        {
            TriggerCurrentInteractable();
        }
    }

<<<<<<< HEAD
    private void FixedUpdate()
    {
        if (DialogManager.dialogManager != null && DialogManager.dialogManager.talking|| isBaking)
=======


    private void FixedUpdate()
    {
        if (DialogManager.dialogManager != null && DialogManager.dialogManager.talking || isBaking)
>>>>>>> FlightBlends-CF
        {
            moveInput = Vector2.zero;
            rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);
            return;
        }

        MovePlayer();
        HandleGlide();
        UpdateBlendTree();
    }

    private void OnMoveInput(InputAction.CallbackContext context)
    {
<<<<<<< HEAD
=======

>>>>>>> FlightBlends-CF
        if (DialogManager.dialogManager != null && DialogManager.dialogManager.talking)
        {
            moveInput = Vector2.zero;
            return;
        }

<<<<<<< HEAD
        moveInput = context.ReadValue<Vector2>();
        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null) addAudio.OnWalkSound();
=======

        moveInput = context.ReadValue<Vector2>();
        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null) addAudio.OnWalkSound();
        
        
        bool isMoving = Mathf.Abs(moveInput.x) > 0.01f;

        if (isGrounded)
        {
            JangleAniControllerFireAnis.SetBool("iswalking", isMoving);
            JangleAniControllerFireAnis.SetBool("IsIdle", !isMoving);
            JangleAniControllerFireAnis.SetBool("IsGrounded", true);
        }
        else
        {
            JangleAniControllerFireAnis.SetBool("iswalking", false);
        }

        JangleAniControllerFireAnis.SetBool("IsFlame", flameOn);
>>>>>>> FlightBlends-CF
    }

    private void OnMoveStopped(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
<<<<<<< HEAD
        if (addAudio != null) addAudio.StopWalk();
=======

        if (addAudio != null) addAudio.StopWalk();


        JangleAniControllerFireAnis.SetBool("iswalking", false);
        JangleAniControllerFireAnis.SetBool("IsIdle", isGrounded);
        JangleAniControllerFireAnis.SetBool("IsGrounded", isGrounded);
        JangleAniControllerFireAnis.SetBool("IsFlame", flameOn);
>>>>>>> FlightBlends-CF
    }

    private void OnJumpGlideInput(InputAction.CallbackContext context)
    {
<<<<<<< HEAD
        if (DialogManager.dialogManager != null && DialogManager.dialogManager.talking) return; //blocks jumping while reading dialogue

        rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, jumpSpeed);//---- applies upward force for jump when spacebar is pressed---- CF
        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null) addAudio.OnWingFlap();
=======
        // ---- Each press triggers an upward wing flap (including mid-air) ---- CF
        if (DialogManager.dialogManager != null && DialogManager.dialogManager.talking) return; //blocks jumping while reading dialogue

>>>>>>> FlightBlends-CF

        isGrounded = false;
        isGliding = true; // ---- marks gliding state true as long as spacebar is held down ---- CF

        rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, jumpSpeed); // ---- applies upward force for jump when spacebar is pressed ---- CF
        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null) addAudio.OnWingFlap();


        JangleAniControllerFireAnis.SetBool("iswalking", false);
        JangleAniControllerFireAnis.SetBool("isjumpFlapping", true);
        JangleAniControllerFireAnis.SetBool("isGliding", false);
        JangleAniControllerFireAnis.SetBool("IsFlame", flameOn);
        JangleAniControllerFireAnis.SetBool("IsIdle", false);
        JangleAniControllerFireAnis.SetBool("IsGrounded", false);
        JangleAniControllerFireAnis.SetTrigger("Jump");
    }

    private void OnJumpGlideStopped(InputAction.CallbackContext context)
    {
        isGliding = false; // ---- reverts to standard gravity force when space bar released ---- CF
        isGrounded = true;
        if (addAudio != null) addAudio.StopWingFlap();

<<<<<<< HEAD
        isGliding = false;// ----  reverts to standard gravity force when space bar released ---- CF
        if (addAudio != null) addAudio.StopWingFlap();

=======
        bool isMoving = Mathf.Abs(moveInput.x) > 0.01f;

        JangleAniControllerFireAnis.SetBool("iswalking", isMoving);
        JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
        JangleAniControllerFireAnis.SetBool("isGliding", false);
        JangleAniControllerFireAnis.SetBool("IsFlame", flameOn);
        JangleAniControllerFireAnis.SetBool("IsIdle", !isMoving);
        JangleAniControllerFireAnis.SetBool("IsGrounded", true);
>>>>>>> FlightBlends-CF
    }

    private void OnFireBreathInput(InputAction.CallbackContext context)
    {
        flameOn = true;
        JangleAniControllerFireAnis.SetBool("IsFlame", true);
        ToggleFireBreath();
        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null) addAudio.OnFireBreath();

<<<<<<< HEAD
=======

>>>>>>> FlightBlends-CF
    }

    private void OnFireBreathStopped(InputAction.CallbackContext context)
    {
        flameOn = false;
        JangleAniControllerFireAnis.SetBool("IsFlame", false);
        ToggleFireBreath();
        if (addAudio != null) addAudio.StopFireBreath();
<<<<<<< HEAD
=======

>>>>>>> FlightBlends-CF
    }

    private void MovePlayer()
    {
        rb2d.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb2d.linearVelocity.y); // ---- adds gravity to movement to apply it naturally and ensure ground contact ---- CF

        if (moveInput.x > 0 && !isFacingRight) // ---- checks the direction of motion and ensures player sprite parent is facing the direction of motion ---- CF
        {
            FlipCharacter();
        }
        else if (moveInput.x < 0 && isFacingRight) // ---- else flips it the other way if moving the other direction ---- CF
        {
            FlipCharacter();
        }
    }

    private void HandleGlide()
    {
        bool currentlyGliding = (!isGrounded && isGliding && rb2d.linearVelocity.y < 0);

        if (currentlyGliding) // ---- checks for glide and then applies the glide slow if falling ---- CF
        {
            JangleAniControllerFireAnis.SetBool("isjumpFlapping", false); // ---- switches from flap to glide once descending ---- CF
            JangleAniControllerFireAnis.SetBool("isGliding", true);
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, glideSpeed);
        }
    }

    private void UpdateBlendTree()
    {
        JangleAniControllerFireAnis.SetFloat("x input", moveInput.x);
        JangleAniControllerFireAnis.SetFloat("walkX", Mathf.Abs(moveInput.x));
    }

    private void ToggleFireBreath()
    {
        if (jangleFlame != null) // ---- verifies the flame object exists ---- CF
        {
            jangleFlame.SetActive(flameOn); // ---- Brings the Fwoooooshhhhhhhhhhh ---- CF
            littleFwoosh();
        }
        else
        {
            Debug.LogWarning("jangleFlame reference is missing in Inspector!");
        }
    }
    public void SetFireBreath(bool active)
    {
        flameOn = active;
        ToggleFireBreath();
    }

    private void FlipCharacter()
    {
        isFacingRight = !isFacingRight; // ---- checks facing ---- CF
        Vector3 currentScale = transform.localScale; // ---- selects the parent's scale value as variable to adjust ---- CF
        currentScale.x *= -1; // ---- flips sprite packet parent through neg x to turn it over / flip direction ---- CF
        transform.localScale = currentScale; // ---- sets new scale transform as current value ---- CF
    }
<<<<<<< HEAD
=======
    public void SetFireBreath(bool active)
    {
        flameOn = active;

        if (isBaking ==true)
        { 
            BakingFwoosh();
        }
        else
        {
            littleFwoosh();
        }
    }


    public void BakingFwoosh()
    {
        if (BakeFire != null)
        {
            BakeFire.SetActive(isBaking);
        }
    }

    public void littleFwoosh()
    {
        if (Fire != null && flameOn)
        {
            Fire.SetActive(true);
            JangleAniControllerFireAnis.SetBool("IsFlame", true);
            if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
            if (addAudio != null) addAudio.OnFireBreath();

        }
        else if (Fire != null)
        {
            Fire.SetActive(false);
            JangleAniControllerFireAnis.SetBool("IsFlame", false);
            if (addAudio != null) addAudio.StopFireBreath();
        }
    }

>>>>>>> FlightBlends-CF

    private IInteractable currentInteractable;
    private float lastInteractTime = -1f;

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed && currentInteractable != null)
        {
            TriggerCurrentInteractable();
        }
    }

<<<<<<< HEAD
    
=======

>>>>>>> FlightBlends-CF
    private void TriggerCurrentInteractable()
    {
        if (Time.unscaledTime - lastInteractTime < 0.1f) return;
        lastInteractTime = Time.unscaledTime;
<<<<<<< HEAD
=======

        if (interactPromptUI != null) interactPromptUI.SetActive(false); // hide prompt once dialogue opens
        currentInteractable.Interact();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interactable"))
        {

            currentInteractable = collision.GetComponent<IInteractable>()
                ?? collision.GetComponentInParent<IInteractable>()
                ?? collision.GetComponentInChildren<IInteractable>();

            if (currentInteractable != null && interactPromptUI != null)
            {
                interactPromptUI.SetActive(true); //  popup when Jangle enters NPC range
            }
        }
        if (collision.gameObject.CompareTag("PassiveInteractable"))
        {
            IInteractable passive = collision.GetComponent<IInteractable>()
                ?? collision.GetComponentInParent<IInteractable>()
                ?? collision.GetComponentInChildren<IInteractable>();
            passive?.Interact();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interactable"))
        {
            IInteractable exiting = collision.GetComponent<IInteractable>()
                ?? collision.GetComponentInParent<IInteractable>()
                ?? collision.GetComponentInChildren<IInteractable>();

            if (currentInteractable == exiting)
            {
                currentInteractable = null;
                if (interactPromptUI != null)
                {
                    interactPromptUI.SetActive(false); // hides the popup when Jangle walks away
                }
            }
        }
    }






}
>>>>>>> FlightBlends-CF

        if (interactPromptUI != null) interactPromptUI.SetActive(false); // hide prompt once dialogue opens
        currentInteractable.Interact();
    }

<<<<<<< HEAD
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interactable"))
        {
          
            currentInteractable = collision.GetComponent<IInteractable>()
                ?? collision.GetComponentInParent<IInteractable>()
                ?? collision.GetComponentInChildren<IInteractable>();

            if (currentInteractable != null && interactPromptUI != null)
            {
                interactPromptUI.SetActive(true); //  popup when Jangle enters NPC range
            }
        }
        if (collision.gameObject.CompareTag("PassiveInteractable"))
        {
            IInteractable passive = collision.GetComponent<IInteractable>()
                ?? collision.GetComponentInParent<IInteractable>()
                ?? collision.GetComponentInChildren<IInteractable>();
            passive?.Interact();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interactable"))
        {
            IInteractable exiting = collision.GetComponent<IInteractable>()
                ?? collision.GetComponentInParent<IInteractable>()
                ?? collision.GetComponentInChildren<IInteractable>();

            if (currentInteractable == exiting)
            {
                currentInteractable = null;
                if (interactPromptUI != null)
                {
                    interactPromptUI.SetActive(false); // hides the popup when Jangle walks away
                }
            }
        }
    }

}
=======

#region mid code before refineent for blends
//using UnityEngine;
//using UnityEngine.InputSystem;
//using UnityEngine.SceneManagement;

//#region coder & project
///// <summary>
///// GAME2065/4087/Game Development III(B)/Cameron,Jordan
///// Dragon Crumbs: Jangle's SweetJourney GameJam3 Percy Hebb, Chris French, Kevin Card, Myranda Roy
///// Coder current script: Chris French Second Year NSCC Game Programming
///// Additions / annotations: Fixed floating jump bugs, established clear gravity transitions, integrated Blend Tree parameters.
///// </summary>
//#endregion

//[RequireComponent(typeof(Rigidbody2D))]
//public class JangleController : MonoBehaviour
//{
//    [Header("Movement")]
//    [SerializeField] private float moveSpeed = 8f;
//    [SerializeField] private float jumpSpeed = 12f;
//    [SerializeField] private float glideSpeed = -1.5f; // ----Gentle downward speed cap for glide---- CF

//    public Animator JangleAniControllerFireAnis;
//    public GameObject Fire;
//    public GameObject BakeFire;


//    [Header("References")]
//    [SerializeField] private GameObject jangleFlame; // ----set firebreath object----CF

//    private PlayerControls inputActions;
//    private Vector2 moveInput;
//    private Rigidbody2D rb2d;

//    private bool isGliding = false;
//    private bool flameOn = false;
//    public bool isBakingPie = false;  
//    private bool isFacingRight = false; // Set to true if Jangle's default sprite faces right
//    private bool isGrounded = false;
//    private bool IsIdle = false;


//    private void Awake()
//    {
//        inputActions = new PlayerControls();
//        rb2d = GetComponent<Rigidbody2D>(); 

//        if (rb2d.gravityScale == 0) // ----maks sure rigid body handles gravity---- CF
//        {
//            rb2d.gravityScale = 1.5f; //----tweaking gravity value for feel of game play---- CF
//        }
//    }

//    void Start()
//    {
//        isGrounded = true;  
//        if (JangleAniControllerFireAnis == null)
//        {
//            JangleAniControllerFireAnis = GetComponent<Animator>();
//        }
//    }

//    private void OnEnable()
//    {
//        inputActions.Player.Enable();

//        inputActions.Player.Move.performed += OnMoveInput; // ---- WASD Movement ---- CF
//        inputActions.Player.Move.canceled += OnMoveStopped;

//        inputActions.Player.JumpGlide.performed += OnJumpGlideInput; // ---- Spacebar Jump & Glide ---- CF
//        inputActions.Player.JumpGlide.canceled += OnJumpGlideStopped;

//        inputActions.Player.FireBreath.performed += OnFireBreathInput; // ----Ctrl either left or right Fire Breath changed from shift to avoid sticky keys if player spams breath---- CF
//        inputActions.Player.FireBreath.canceled += OnFireBreathStopped;
//    }

//    private void OnDisable()
//    {
//        inputActions.Player.Move.performed -= OnMoveInput;
//        inputActions.Player.Move.canceled -= OnMoveStopped;

//        inputActions.Player.JumpGlide.performed -= OnJumpGlideInput;
//        inputActions.Player.JumpGlide.canceled -= OnJumpGlideStopped;

//        inputActions.Player.FireBreath.performed -= OnFireBreathInput;
//        inputActions.Player.FireBreath.canceled -= OnFireBreathStopped;

//        inputActions.Player.Disable();
//    }

//    private void FixedUpdate()
//    {
//        MovePlayer();
//        HandleGlide();
//        UpdateBlendTree();
//    }

//    private void OnMoveInput(InputAction.CallbackContext context)
//    {
//        if (isGrounded == true && flameOn == false)
//        {
//           // JangleAniControllerFireAnis.SetBool("iswalking", true);
//            JangleAniControllerFireAnis.SetBool("iswalking", true);
//            JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//            JangleAniControllerFireAnis.SetBool("isGliding", false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", false);
//            JangleAniControllerFireAnis.SetBool("IsIdle", false);
//            JangleAniControllerFireAnis.SetBool("IsGrounded", true);
//        }
//        else
//        {
//            JangleAniControllerFireAnis.SetBool("iswalking", false);
//            JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//            JangleAniControllerFireAnis.SetBool("isGliding", false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", false);
//            JangleAniControllerFireAnis.SetBool("IsIdle", true);
//            JangleAniControllerFireAnis.SetBool("IsGrounded", true);
//           // JangleAniControllerFireAnis.SetBool("iswalking", false);
//        }

//        if (isGrounded == true && flameOn == true)
//        {
//            // JangleAniControllerFireAnis.SetBool("iswalking", true);
//            JangleAniControllerFireAnis.SetBool("iswalking", true);
//            JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//            JangleAniControllerFireAnis.SetBool("isGliding", false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", true);
//            JangleAniControllerFireAnis.SetBool("IsIdle", false);
//            JangleAniControllerFireAnis.SetBool("IsGrounded", true);
//        }
//        else
//        {
//            JangleAniControllerFireAnis.SetBool("iswalking", false);
//            JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//            JangleAniControllerFireAnis.SetBool("isGliding", false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", true);
//            JangleAniControllerFireAnis.SetBool("IsIdle", true);
//            JangleAniControllerFireAnis.SetBool("IsGrounded", true);
//            // JangleAniControllerFireAnis.SetBool("iswalking", false);
//        }

//        moveInput = context.ReadValue<Vector2>();
//    }

//    private void OnMoveStopped(InputAction.CallbackContext context)
//    {
//        if (isGrounded == true && flameOn == false)
//        {
//            JangleAniControllerFireAnis.SetBool("iswalking", false);
//            JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//            JangleAniControllerFireAnis.SetBool("isGliding", false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", false);
//            JangleAniControllerFireAnis.SetBool("IsIdle", true);
//            JangleAniControllerFireAnis.SetBool("IsGrounded", true);
//           // JangleAniControllerFireAnis.SetBool("iswalking", false);
//        }
//        else
//        {
//            JangleAniControllerFireAnis.SetBool("iswalking", false);
//            JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//            JangleAniControllerFireAnis.SetBool("isGliding", false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", false);
//            JangleAniControllerFireAnis.SetBool("IsIdle", true);
//            JangleAniControllerFireAnis.SetBool("IsGrounded", true);
//            //JangleAniControllerFireAnis.SetBool("iswalking", false);
//        }

//        if (isGrounded == true && flameOn == true)
//        {
//            JangleAniControllerFireAnis.SetBool("iswalking", false);
//            JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//            JangleAniControllerFireAnis.SetBool("isGliding", false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", true);
//            JangleAniControllerFireAnis.SetBool("IsIdle", true);
//            JangleAniControllerFireAnis.SetBool("IsGrounded", true);
//            // JangleAniControllerFireAnis.SetBool("iswalking", false);
//        }
//        else
//        {
//            JangleAniControllerFireAnis.SetBool("iswalking", false);
//            JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//            JangleAniControllerFireAnis.SetBool("isGliding", false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", true);
//            JangleAniControllerFireAnis.SetBool("IsIdle", true);
//            JangleAniControllerFireAnis.SetBool("IsGrounded", true);
//            //JangleAniControllerFireAnis.SetBool("iswalking", false);
//        }
//        moveInput = Vector2.zero;
//    }

//    private void OnJumpGlideInput(InputAction.CallbackContext context)
//    {       
//        isGrounded = false;
//        if (isGrounded == false && flameOn == false)
//        {
//            JangleAniControllerFireAnis.SetBool("iswalking", false);
//            JangleAniControllerFireAnis.SetBool("isjumpFlapping", true);
//            JangleAniControllerFireAnis.SetBool("isGliding", false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", false);
//            JangleAniControllerFireAnis.SetBool("IsIdle", false);
//            JangleAniControllerFireAnis.SetBool("IsGrounded", false);

//           // JangleAniControllerFireAnis.SetBool("isjumpFlapping", true);
//            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, jumpSpeed); //---- applies upward force for jump when spacebar is pressed---- CF
//            isGliding = true; // ----marks gliding state true as long as spacebar is held down---- CF
//            JangleAniControllerFireAnis.SetTrigger("Jump");
//        }

//        if (isGrounded == false && flameOn == true)
//        {
//            JangleAniControllerFireAnis.SetBool("iswalking", false);
//            JangleAniControllerFireAnis.SetBool("isjumpFlapping", true);
//            JangleAniControllerFireAnis.SetBool("isGliding", false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", true);
//            JangleAniControllerFireAnis.SetBool("IsIdle", false);
//            JangleAniControllerFireAnis.SetBool("IsGrounded", false);

//            // JangleAniControllerFireAnis.SetBool("isjumpFlapping", true);
//            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, jumpSpeed); //---- applies upward force for jump when spacebar is pressed---- CF
//            isGliding = true; // ----marks gliding state true as long as spacebar is held down---- CF
//            JangleAniControllerFireAnis.SetTrigger("Jump");
//        }

//    }

//    private void OnJumpGlideStopped(InputAction.CallbackContext context)
//    {
//        isGliding = false;
//        isGrounded = true;

//        bool stillMoving = Mathf.Abs(moveInput.x) > 0.01f;

//        JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//        JangleAniControllerFireAnis.SetBool("isGliding", false);
//        JangleAniControllerFireAnis.SetBool("IsGrounded", true);
//        JangleAniControllerFireAnis.SetBool("iswalking", stillMoving);
//        JangleAniControllerFireAnis.SetBool("IsIdle", !stillMoving);
//        JangleAniControllerFireAnis.SetBool("IsFlame", flameOn);


//        //if (isGrounded == false && flameOn == false)
//        //{ 
//        //    isGliding = false; // ---- reverts to standard gravity force when space bar released ---- CF

//        //    JangleAniControllerFireAnis.SetBool("iswalking", false);
//        //    JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//        //    JangleAniControllerFireAnis.SetBool("isGliding", false);
//        //   JangleAniControllerFireAnis.SetBool("IsFlame", false);
//        //    JangleAniControllerFireAnis.SetBool("IsIdle", true);
//        //    JangleAniControllerFireAnis.SetBool("IsGrounded", true);

//        //   // JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//        //  //  JangleAniControllerFireAnis.SetBool("isGliding", false);
//        //}
//        //if (isGrounded == false && flameOn == true)
//        //{
//        //    isGliding = false; // ---- reverts to standard gravity force when space bar released ---- CF

//        //    JangleAniControllerFireAnis.SetBool("iswalking", false);
//        //    JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//        //    JangleAniControllerFireAnis.SetBool("isGliding", false);
//        //       JangleAniControllerFireAnis.SetBool("IsFlame", true);
//        //    JangleAniControllerFireAnis.SetBool("IsIdle", true);
//        //    JangleAniControllerFireAnis.SetBool("IsGrounded", true);

//        //    // JangleAniControllerFireAnis.SetBool("isjumpFlapping", false);
//        //    //  JangleAniControllerFireAnis.SetBool("isGliding", false);
//        //}
//        isGrounded = true;

//    }

//    private void OnFireBreathInput(InputAction.CallbackContext context)
//    {



//        JangleAniControllerFireAnis.SetBool("IsFlame", true);
//        flameOn = true;
//        ToggleFireBreath();
//    }

//    private void OnFireBreathStopped(InputAction.CallbackContext context)
//    {
//        JangleAniControllerFireAnis.SetBool("IsFlame", false);
//        flameOn = false;
//        ToggleFireBreath();
//    }

//    private void MovePlayer()
//    {
//        rb2d.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb2d.linearVelocity.y); // ---- adds gravity to movement to apply it naturally and ensure ground contact---- CF

//        if (moveInput.x > 0 && !isFacingRight) // ---- checks the direction of motion and ensures player sprite parent is facing the direction of motion----CF
//        {
//            FlipCharacter();
//        }
//        else if (moveInput.x < 0 && isFacingRight) // -----else flips it the other way if moving the other direction ---- CF
//        {
//            FlipCharacter();
//        }
//    }

//    private void HandleGlide()
//    {
//        bool currentlyGliding = (isGliding && rb2d.linearVelocity.y < 0); 

//        if (currentlyGliding) // ----checks for glide and then applies the glide slow if falling ---- CF
//        {
//            JangleAniControllerFireAnis.SetBool("isGliding", true);
//            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, glideSpeed);
//        }


//        ///JangleAniControllerFireAnis.SetBool("iswalking", true);
//        ///JangleAniControllerFireAnis.SetBool("isjumpFlapping", true);
//        ///JangleAniControllerFireAnis.SetBool("isGliding", true);
//        ///JangleAniControllerFireAnis.SetBool("IsFlame", true);
//        ///JangleAniControllerFireAnis.SetBool("IsIdle", true);
//        ///JangleAniControllerFireAnis.SetBool("IsGrounded", true);


//        //JangleAniControllerFireAnis.SetBool("isGliding", currentlyGliding);
//    }

//    private void UpdateBlendTree()
//    {
//        JangleAniControllerFireAnis.SetFloat("x input", moveInput.x);
//        JangleAniControllerFireAnis.SetFloat("walkX", Mathf.Abs(moveInput.x));

//        //JangleAniControllerFireAnis.SetFloat("MoveX", Mathf.Abs(moveInput.x));
//        //JangleAniControllerFireAnis.SetFloat("MoveY", rb2d.linearVelocity.y);
//    }

//    private void ToggleFireBreath()
//    {
//        if (jangleFlame != null) //---- verifies the flameobject exists ---- CF
//        {
//            jangleFlame.SetActive(flameOn); // ---- Brings the Fwoooooshhhhhhhhhhh---- CF
//            littleFwoosh();
//        }
//        else
//        {
//            Debug.LogWarning("jangleFlame reference is missing in Inspector!");
//        }
//    }

//    private void FlipCharacter()
//    {
//        isFacingRight = !isFacingRight; //---- checks facing ----CF
//        Vector3 currentScale = transform.localScale; // ----selects the parent's scale value asvariable to adjust----CF
//        currentScale.x *= -1; // ---- flips sprite packet parrnt through neg x to turn it over / flip direction---- CF
//        transform.localScale = currentScale; // ---- sets new scale transform as currnet value---- CF
//    }

//    public void BakingFwoosh()
//    {
//        if (BakeFire != null)
//        {
//            if (isBakingPie == true)
//            //if (flameOn == true)
//            {
//                BakeFire.SetActive(true);
//            }
//            else
//            {
//                BakeFire.SetActive(false);
//            }
//        }
//    }

//    public void littleFwoosh()
//    {
//        if (Fire != null && flameOn == true )
//        {
//            Fire.SetActive(true);

//            JangleAniControllerFireAnis.SetBool("IsFlame", true);


//            ///JangleAniControllerFireAnis.SetBool("iswalking", true);
//            ///JangleAniControllerFireAnis.SetBool("isjumpFlapping", true);
//            ///JangleAniControllerFireAnis.SetBool("isGliding", true);
//            ///JangleAniControllerFireAnis.SetBool("IsFlame", true);
//            ///JangleAniControllerFireAnis.SetBool("IsIdle", true);
//            ///JangleAniControllerFireAnis.SetBool("IsGrounded", true);


//        }

//        else
//        { 
//            Fire.SetActive(false);
//            JangleAniControllerFireAnis.SetBool("IsFlame", false);



//            ///JangleAniControllerFireAnis.SetBool("iswalking", true);
//            ///JangleAniControllerFireAnis.SetBool("isjumpFlapping", true);
//            ///JangleAniControllerFireAnis.SetBool("isGliding", true);
//            ///JangleAniControllerFireAnis.SetBool("IsFlame", true);
//            ///JangleAniControllerFireAnis.SetBool("IsIdle", true);
//            ///JangleAniControllerFireAnis.SetBool("IsGrounded", true);




//        }
//    }



//}
#endregion
>>>>>>> FlightBlends-CF
