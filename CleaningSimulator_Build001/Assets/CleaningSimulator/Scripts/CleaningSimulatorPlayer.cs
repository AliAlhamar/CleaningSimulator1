using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CleaningSimulatorPlayer : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 6.5f;
    [SerializeField] private float jumpHeight = 1.1f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float interactionDistance = 3f;

    private CharacterController controller;
    private Transform playerCamera;
    private float pitch;
    private float verticalVelocity;

    public void SetCamera(Transform cameraTransform) => playerCamera = cameraTransform;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (playerCamera == null && Camera.main != null) playerCamera = Camera.main.transform;
        LockCursor(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            LockCursor(Cursor.lockState != CursorLockMode.Locked);

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (Input.GetMouseButtonDown(0)) LockCursor(true);
            return;
        }

        Look();
        Move();
        CleanTarget();
    }

    private void Look()
    {
        if (playerCamera == null) return;
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        pitch = Mathf.Clamp(pitch - mouseY, -85f, 85f);
        playerCamera.localRotation = Quaternion.Euler(pitch, 0, 0);
    }

    private void Move()
    {
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        Vector3 direction = transform.right * Input.GetAxisRaw("Horizontal") +
                            transform.forward * Input.GetAxisRaw("Vertical");
        direction = Vector3.ClampMagnitude(direction, 1f);

        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = direction * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    private void CleanTarget()
    {
        if (!Input.GetKey(KeyCode.E) || playerCamera == null) return;
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out RaycastHit hit, interactionDistance))
        {
            var dirt = hit.collider.GetComponent<CleaningSimulatorDirt>();
            if (dirt != null) dirt.Clean(Time.deltaTime * 35f);
        }
    }

    private static void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
