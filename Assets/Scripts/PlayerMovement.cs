using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    #region Variables: Movement Settings
    [Header("Movement Speeds")]
    [SerializeField] [Tooltip("How fast the player walks.")] 
    private float walkSpeed = 5f;
    
    [SerializeField] [Tooltip("How fast the player sprints.")] 
    private float sprintSpeed = 9f;
    
    [SerializeField] [Tooltip("How fast the player moves while crouching.")] 
    private float crouchSpeed = 2.5f;

    private float currentSpeed; 
    #endregion

    #region Variables: Physics & Jumping
    [Header("Jumping & Gravity")]
    [SerializeField] [Tooltip("How high the player jumps.")] 
    private float jumpForce = 2.5f;
    
    [SerializeField] [Tooltip("Gravity strength affecting the player.")] 
    private float gravity = -19.62f;

    [SerializeField] [Tooltip("How long the player can still jump after falling off a ledge.")] 
    private float coyoteTime = 0.15f;
    private float coyoteTimeCounter;

    private Vector3 velocity; // Used to calculate falling speed
    private bool canDoubleJump; // Tracks if double jump is available
    private bool isGrounded; // Internal check for ground status
    #endregion

    #region Variables: Ground Detection
    [Header("Ground Detection")]
    [SerializeField] [Tooltip("Transform point at the player's feet to check for ground.")] 
    private Transform groundCheck;
    
    [SerializeField] [Tooltip("Radius of the sphere check at the feet.")] 
    private float groundDistance = 0.4f;
    
    [SerializeField] [Tooltip("Assign the 'Ground' layer here.")] 
    private LayerMask groundMask;
    #endregion

    #region Variables: Internal References
    private CharacterController controller; // Reference to the CharacterController
    private Vector2 moveInput; // Stores our X and Z input
    private bool isSprinting;
    private bool isCrouching;
    private float originalHeight; // To reset height after crouching
    #endregion

    #region Unity Methods
    private void Awake()
    {
        // Get the components attached to this object
        controller = GetComponent<CharacterController>();
        originalHeight = controller.height;
    }

    private void Update()
    {
        CheckGroundStatus();
        HandleMovement();
        HandleGravity();
    }
    #endregion

    #region Input Handlers (Called by Player Input Component)
    // These methods match the names in your Input Action Map
    public void OnMove(InputValue value)
    {
        // Reads the Vector2 from the WASD/Joystick input
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            // If we are within the coyote time window or on the ground
            if (coyoteTimeCounter > 0f)
            {
                Jump();
                canDoubleJump = true; // Enable the ability to jump again in air
            }
            else if (canDoubleJump)
            {
                Jump();
                canDoubleJump = false; // Disable double jump after use
            }
        }
    }

    public void OnSprint(InputValue value)
    {
        isSprinting = value.isPressed;
    }

    public void OnCrouch(InputValue value)
    {
        isCrouching = value.isPressed;
        
        // Physically shrink the character controller height
        if (isCrouching)
        {
            controller.height = originalHeight * 0.5f;
        }
        else
        {
            controller.height = originalHeight;
        }
    }
    #endregion

    #region Movement Logic
    private void CheckGroundStatus()
    {
        // Uses a small invisible sphere at the feet to detect the Ground layer
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime; // Reset timer when touching ground
            
            // Keeps the player pinned to the ground slightly
            if (velocity.y < 0)
            {
                velocity.y = -2f; 
            }
        }
        else
        {
            // Start counting down when we leave the ground
            coyoteTimeCounter -= Time.deltaTime;
        }
    }

    private void HandleMovement()
    {
        // Determine current speed based on state
        if (isCrouching) currentSpeed = crouchSpeed;
        else if (isSprinting) currentSpeed = sprintSpeed;
        else currentSpeed = walkSpeed;

        // Create a movement vector based on our 2.5D plane (X and Z)
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;

        // Move the controller
        controller.Move(move * currentSpeed * Time.deltaTime);
    }

    private void HandleGravity()
    {
        // Standard physics equation for falling: v = a * t
        velocity.y += gravity * Time.deltaTime;

        // Move the controller based on falling velocity
        controller.Move(velocity * Time.deltaTime);
    }

    private void Jump()
    {
        // Physics formula for jump height: velocity = sqrt(height * -2 * gravity)
        velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        coyoteTimeCounter = 0; // Prevent multiple jumps during coyote window
    }
    #endregion

    /* ================================================================================
    IMPLEMENTATION GUIDE FOR UNITY 6.3:
    ================================================================================
    1.  INPUT SYSTEM SETUP:
        - Right-click in Project window -> Create -> Input Actions. Name it "Controls".
        - Add an Action Map called "Player".
        - Add Actions: 
            * "Move" (Value/Vector2) -> Bind to WASD.
            * "Jump" (Button) -> Bind to Space.
            * "Sprint" (Button) -> Bind to Left Shift.
            * "Crouch" (Button) -> Bind to Left Control.
        - Click "Save Asset".
    
    2.  PLAYER OBJECT SETUP:
        - Drag your FBX model into the scene.
        - Tag the object as "Player1". Set the Layer to "Player".
        - Add a "Character Controller" component.
        - Add a "Player Input" component. Drag your "Controls" asset into the Actions slot.
        - Change 'Behavior' to 'Send Messages' or 'Invoke Unity Events' (Send Messages is used here).
        - Attach this "PlayerMovement" script.

    3.  GROUND DETECTION SETUP:
        - Create an empty GameObject as a child of the Player. 
        - Move it to the very bottom of the player's feet. Name it "GroundCheck".
        - Drag this object into the "Ground Check" slot in the script inspector.
        - Create your floor/platforms. Set their Tag to "Ground" and Layer to "Ground".

    4.  INSPECTOR VALUES:
        - Ensure the "Ground Mask" dropdown in the script is set to ONLY the "Ground" layer.
    ================================================================================
    */

}