using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    private const float ForcedWallSlideSpeed = 5.5f;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 8.5f;
    [SerializeField] private float jumpForce = 7.5f;
    
    [Header("Wall Settings")]
    [SerializeField] private float wallSlideSpeed = 5.5f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(5f, 10f);
    [SerializeField] private float wallExitanceDelay = 0.2f;
    [SerializeField] private Vector2 wallSlideColliderSize = new Vector2(0.8f, 1.2f);
    [SerializeField] private Vector2 wallSlideColliderOffset = new Vector2(0.2f, 0f);

    [Header("Detection")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private Transform wallCheckPoint;
    [SerializeField] private float checkRadius = 0.15f;
    [SerializeField] private float wallCheckDistance = 0.25f;
    [SerializeField, Range(0.1f, 1f)] private float wallDetectWidthScale = 0.6f;
    [SerializeField, Range(0.1f, 1f)] private float wallDetectHeightScale = 0.8f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Victory Settings")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private GameObject victoryScreen; 
    [SerializeField] private GameObject firstSelectedButton; // Перетащи сюда кнопку Next Level в инспекторе
    [SerializeField] private float fadeDuration = 0.8f;

    private Rigidbody2D rb;
    private Animator anim;
    private BoxCollider2D col;
    private SpriteRenderer spriteRenderer;
    
    private Vector2 defaultColliderSize;
    private Vector2 defaultColliderOffset;

    private bool isGrounded;
    private bool isTouchingWall;
    private bool isWallSliding;
    private bool isWallJumping;
    private bool isDead;
    private bool isFinished;
    private float wallExitTimer;
    private float airTimer; 
    private float currentWallSide;
    private RaycastHit2D currentWallHit;
    
    private float moveInput;
    private InputAction moveAction, runAction, jumpAction;

    private void Awake()
    {
        Time.timeScale = 1f;
        wallSlideSpeed = ForcedWallSlideSpeed; // Force runtime value even if Inspector has old override
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        col = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        defaultColliderSize = col.size;
        defaultColliderOffset = col.offset;
        
        moveAction = new InputAction("Move", binding: "<Keyboard>/adVector");
        moveAction.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
        runAction = new InputAction("Run", binding: "<Keyboard>/leftShift");
        jumpAction = new InputAction("Jump", binding: "<Keyboard>/space");
        jumpAction.performed += _ => TryJump();
    }

    private void OnEnable() { moveAction.Enable(); runAction.Enable(); jumpAction.Enable(); }
    private void OnDisable() { moveAction.Disable(); runAction.Disable(); jumpAction.Disable(); }

    private void Update()
    {
        if (isDead || isFinished || isWallJumping) return;

        moveInput = moveAction.ReadValue<float>();
        isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, checkRadius, groundLayer);
        currentWallHit = DetectWall();
        isTouchingWall = currentWallHit.collider != null;

        HandleWallSliding();
        UpdateAnimations();

        if (!isWallSliding) Flip();
    }

    private void HandleWallSliding()
    {
        bool canWallSlide = isTouchingWall && !isGrounded && rb.linearVelocity.y <= 0.1f;

        if (canWallSlide)
        {
            if (!isWallSliding)
            {
                isWallSliding = true;
                transform.localScale = new Vector3(currentWallSide > 0 ? -0.6f : 0.6f, 0.6f, 1f);
                airTimer = 0; 
            }
            else
            {
                wallExitTimer = wallExitanceDelay;
            }
        }
        else
        {
            wallExitTimer -= Time.deltaTime;
            if (wallExitTimer <= 0 && isWallSliding) ExitWallSlide();
        }
    }

    private void ExitWallSlide()
    {
        isWallSliding = false;
    }

    private void UpdateAnimations()
    {
        if (anim == null) return;
        if (!isGrounded && !isWallSliding) airTimer += Time.deltaTime;
        else airTimer = 0f;

        bool isActuallyFallingLongTime = airTimer > 1.2f && rb.linearVelocity.y < -3f;

        anim.SetFloat("Speed", (isGrounded && !isWallSliding) ? Mathf.Abs(rb.linearVelocity.x) : 0f);
        anim.SetBool("isGrounded", isGrounded);
        anim.SetBool("isWallSliding", isWallSliding);
        anim.SetBool("isFalling", isActuallyFallingLongTime); 
    }

    private void FixedUpdate()
    {
        if (isDead || isFinished || isWallJumping) return;

        if (isWallSliding)
        {
            rb.linearVelocity = new Vector2(0, -wallSlideSpeed);
        }
        else
        {
            float speed = runAction.IsPressed() ? runSpeed : walkSpeed;
            rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        }
    }

    private void TryJump()
    {
        if (isDead || isFinished) return;
        if (isGrounded)
        {
            airTimer = 0;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            anim.SetTrigger("Jump");
        }
        else if (isWallSliding) StartCoroutine(WallJumpRoutine());
    }

    private IEnumerator WallJumpRoutine()
    {
        isWallJumping = true;
        airTimer = 0; 
        float jumpDir = -currentWallSide;
        if (Mathf.Abs(jumpDir) < 0.01f) jumpDir = transform.localScale.x > 0 ? 1f : -1f;
        ExitWallSlide();
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(wallJumpForce.x * jumpDir, wallJumpForce.y), ForceMode2D.Impulse);
        anim.SetTrigger("Jump");
        yield return new WaitForSeconds(0.2f);
        isWallJumping = false;
    }

    private RaycastHit2D DetectWall()
    {
        Bounds bounds = col.bounds;
        Vector2 castSize = new Vector2(bounds.size.x * wallDetectWidthScale, bounds.size.y * wallDetectHeightScale);

        float preferredDir = Mathf.Abs(moveInput) > 0.01f
            ? Mathf.Sign(moveInput)
            : (Mathf.Abs(rb.linearVelocity.x) > 0.01f ? Mathf.Sign(rb.linearVelocity.x) : Mathf.Sign(transform.localScale.x));

        if (Mathf.Abs(preferredDir) < 0.01f) preferredDir = 1f;

        RaycastHit2D preferredHit = Physics2D.BoxCast(bounds.center, castSize, 0f, Vector2.right * preferredDir, wallCheckDistance, groundLayer);
        RaycastHit2D oppositeHit = Physics2D.BoxCast(bounds.center, castSize, 0f, Vector2.right * -preferredDir, wallCheckDistance, groundLayer);

        if (preferredHit.collider != null && oppositeHit.collider != null)
        {
            RaycastHit2D closestHit = preferredHit.distance <= oppositeHit.distance ? preferredHit : oppositeHit;
            currentWallSide = -Mathf.Sign(closestHit.normal.x);
            return closestHit;
        }

        if (preferredHit.collider != null)
        {
            currentWallSide = -Mathf.Sign(preferredHit.normal.x);
            return preferredHit;
        }

        if (oppositeHit.collider != null)
        {
            currentWallSide = -Mathf.Sign(oppositeHit.normal.x);
            return oppositeHit;
        }

        currentWallSide = 0f;
        return default;
    }

    // --- ДОБАВЛЕННЫЕ ПРОВЕРКИ ДЛЯ GOD MODE ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (MainMenu.isGodMode) return;
        if (collision.gameObject.CompareTag("Spikes")) Die();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (MainMenu.isGodMode) return;
        
    }

    public void Die()
    {
        // Добавлена проверка MainMenu.isGodMode
        if (isDead || isFinished || MainMenu.isGodMode) return;
        
        isDead = true;
        rb.bodyType = RigidbodyType2D.Static;
        anim.SetTrigger("Die");
        Invoke("RestartLevel", 1.5f);
    }

    public void Win()
    {
        if (isFinished || isDead) return;
        isFinished = true;

        // 1. Останавливаем всё
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        // 2. Убираем персонажа с экрана (выключаем картинку)
        if (spriteRenderer != null) spriteRenderer.enabled = false;

        // 3. Настройка UI и курсора
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (victoryScreen != null)
        {
            victoryScreen.SetActive(true);
            CanvasGroup cg = victoryScreen.GetComponent<CanvasGroup>();
            if (cg != null) StartCoroutine(FadeIn(cg));

            // Авто-фокус на кнопку для управления клавиатурой
            if (EventSystem.current != null && firstSelectedButton != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstSelectedButton);
            }
        }
    }

    private IEnumerator FadeIn(CanvasGroup cg)
    {
        float currentTime = 0;
        while (currentTime < fadeDuration)
        {
            currentTime += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Lerp(0, 1, currentTime / fadeDuration);
            yield return null;
        }
        cg.alpha = 1;
    }

    // Методы для связи с UI кнопками (On Click)
    public void OnNextLevelButton() { if (!string.IsNullOrEmpty(nextSceneName)) SceneManager.LoadScene(nextSceneName); }
    public void OnRestartButton() => RestartLevel();
    public void OnMainMenuButton() => SceneManager.LoadScene("MainMenu"); 
    
    private void RestartLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    private void Flip()
    {
        if (Mathf.Abs(moveInput) > 0.1f)
            transform.localScale = new Vector3(moveInput > 0 ? 0.6f : -0.6f, 0.6f, 1f);
    }
}