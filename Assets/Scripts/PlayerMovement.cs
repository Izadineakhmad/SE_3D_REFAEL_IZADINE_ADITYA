using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -20f; // Lebih responsif & tidak melayang terlalu lama
    public float rotationSpeed = 10f;

    [Header("Jump Responsiveness")]
    public float coyoteTime = 0.15f;     // Tetap bisa lompat sesaat setelah meninggalkan tanah
    public float jumpBufferTime = 0.15f; // Input lompat tetap terbaca jika ditekan sesaat sebelum mendarat

    [Header("Mouse Look Settings")]
    public Transform playerCamera; // Masukkan Main Camera (child dari Player) ke sini
    public float mouseSensitivity = 100f;
    private float xRotation = 0f;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    private bool isDead = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (isDead) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

        transform.Rotate(Vector3.up * mouseX);

        // 1. Cek status tanah & atur Coyote Time
        if (controller.isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            if (velocity.y < 0f)
            {
                velocity.y = -4f; // Menekan karakter agar selalu menempel stabil di lantai saat diam
            }
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // 2. Tangkap input lompat & atur Jump Buffer
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // 3. Input gerak WASD & Panah
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");


        Vector3 move = (transform.right * x + transform.forward * z).normalized;

        // 4. Eksekusi Lompat (berfungsi mulus baik saat diam maupun berjalan)
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;

            if (animator != null)
            {
                animator.ResetTrigger("Jump");
                animator.SetTrigger("Jump");
            }
        }

        // 5. Terapkan gravitasi & gabungkan semua gerakan dalam SATU kali Move()
        velocity.y += gravity * Time.deltaTime;
        Vector3 finalMovement = (move * speed) + velocity;
        controller.Move(finalMovement * Time.deltaTime);

        // 6. Update animasi jalan
        if (animator != null)
        {
            bool isWalking = move.magnitude > 0.1f;
            animator.SetBool("isWalking", isWalking);
        }
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        if (animator != null)
        {
            animator.SetBool("isWalking", false);
            animator.SetTrigger("Die");
        }

        Cursor.lockState = CursorLockMode.None;
    }

}