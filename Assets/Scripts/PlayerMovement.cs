using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float rotationSpeed = 10f; // Donus hizi

    [Header("Dash Settings")]
    public float dashSpeed = 15f;      // Dash hizi
    public float dashDuration = 0.2f;   // Dash suresi (saniye)
    public float dashCooldown = 1f;     // Dash bekleme suresi
    private bool isDashing = false;
    private bool canDash = true;

    [Header("Jump & Gravity Settings")]
    public float jumpHeight = 1.5f;     // Ziplama yuksekligi
    public float gravity = -9.81f;      // Yercekimi ivmesi
    private Vector3 verticalVelocity;   // Dikey hiz vektoru

    private CharacterController controller;
    private Animator animator;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (isDashing) return; // Dash esnasinda normal hareket kontrolunu devre disi birak

        // Karaktere yercekimi uygula (Yerdeyken hiz birikmesini onlemek icin sifirlanir)
        if (controller.isGrounded && verticalVelocity.y < 0)
        {
            verticalVelocity.y = -2f;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(horizontal, 0, vertical);
        move = Vector3.ClampMagnitude(move, 1f);

        // Karakteri hareket ettir
        controller.Move(move * speed * Time.deltaTime);

        bool isMoving = move.magnitude > 0.1f;

        // Eger hareket ediyorsa, hareket ettigi yone dogru donsun
        if (isMoving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        animator.SetBool("IsWalking", isMoving);

        // Ziplama Tetikleme (Space)
        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null)
            {
                animator.Play("jumping");
            }
        }

        // Yercekimi hesaplama ve uygulama
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);

        // Dash Tetikleme (Sol Shift)
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            // Eger hareket ediyorsa hareket yonune, duruyorsa baktigi yone dogru dash atsin
            Vector3 dashDirection = isMoving ? move.normalized : transform.forward;
            StartCoroutine(PerformDash(dashDirection));
        }
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        StartCoroutine(SpeedBoostCoroutine(multiplier, duration));
    }

    private IEnumerator SpeedBoostCoroutine(float multiplier, float duration)
    {
        speed *= multiplier;
        yield return new WaitForSeconds(duration);
        speed /= multiplier;
    }

    IEnumerator PerformDash(Vector3 direction)
    {
        isDashing = true;
        canDash = false;

        float startTime = Time.time;

        while (Time.time < startTime + dashDuration)
        {
            controller.Move(direction * dashSpeed * Time.deltaTime);
            yield return null;
        }

        isDashing = false;

        // Cooldown suresini bekle
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
