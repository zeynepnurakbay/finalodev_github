using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine; 

[RequireComponent(typeof(Rigidbody), typeof(Animator), typeof(CapsuleCollider))]
public class MouseLookController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float crouchSpeed = 2.5f;
    public float jumpForce = 5f;
    
    [Header("Dönüş Ayarları")]
    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;
    
    [Header("Eğilme (Crouch) Ayarları")]
    public float crouchHeight = 1.0f;
    private float originalHeight;
    private Vector3 originalCenter;
    private Vector3 crouchCenter;

    [Header("Zemin ve Düşme Kontrolü")]
    public Transform groundCheck;
    public float groundRadius = 0.2f;
    public LayerMask groundLayer;
    [Tooltip("Karakter Y ekseninde bu değerin altına inerse oyun baştan başlar.")]
    public float fallThreshold = -10f; 

    private Rigidbody rb;
    private Animator animator;
    private CapsuleCollider col;
    private bool isGrounded;
    private Transform cameraTransform;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        col = GetComponent<CapsuleCollider>();
        rb.freezeRotation = true;

        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogError("Sahnede MainCamera tag'ine sahip bir kamera yok!");
        }

        originalHeight = col.height;
        originalCenter = col.center;
        crouchCenter = new Vector3(originalCenter.x, originalCenter.y / 2, originalCenter.z);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundRadius, groundLayer);
        
        if (transform.position.y < fallThreshold)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetTrigger("jumping");
        }
        bool isCrouchingInput = Input.GetKey(KeyCode.C) || Input.GetKey(KeyCode.LeftControl);
        HandleCrouch(isCrouchingInput);
        
        UpdateAnimations();
    }

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        
        Vector3 direction = new Vector3(h, 0f, v).normalized;

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
           

            float targetSpeed = walkSpeed;

            if (Input.GetKey(KeyCode.C) || Input.GetKey(KeyCode.LeftControl))
            {
                targetSpeed = crouchSpeed;
            }
            else if (Input.GetKey(KeyCode.LeftShift))
            {
                targetSpeed = runSpeed;
            }
            
            rb.linearVelocity = new Vector3(moveDir.x * targetSpeed, rb.linearVelocity.y, moveDir.z * targetSpeed);
        }
        else
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }

    void HandleCrouch(bool isCrouching)
    {
        animator.SetBool("isCrouching", isCrouching);

        if (isCrouching)
        {
            col.height = crouchHeight;
            col.center = crouchCenter;
        }
        else
        {
            col.height = originalHeight;
            col.center = originalCenter;
        }
    }

    void UpdateAnimations()
    {
        float speed = new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude;
        animator.SetFloat("speed", speed);
        animator.SetBool("isGrounded", isGrounded);
        
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && speed > 0.1f;
        animator.SetBool("isRunning", isRunning);
    }
}