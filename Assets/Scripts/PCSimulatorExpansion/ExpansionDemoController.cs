using UnityEngine;

/// <summary>Simple first-person WASD controller for the generated Expansion Lab scene.</summary>
[RequireComponent(typeof(CharacterController))]
public class ExpansionDemoController : MonoBehaviour
{
    [SerializeField] private Transform view;
    [SerializeField] private float speed = 4.5f;
    [SerializeField] private float mouseSensitivity = 2f;
    private float pitch;
    private CharacterController controller;
    private void Awake() { controller = GetComponent<CharacterController>(); }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
        if (Cursor.lockState == CursorLockMode.Locked && view != null)
        {
            transform.Rotate(0f, Input.GetAxis("Mouse X") * mouseSensitivity, 0f);
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity, -80f, 80f);
            view.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
        Vector3 move = transform.right * Input.GetAxisRaw("Horizontal") + transform.forward * Input.GetAxisRaw("Vertical");
        move = Vector3.ClampMagnitude(move, 1f) * speed;
        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space)) move.y = 4f;
        move.y += Physics.gravity.y * Time.deltaTime;
        controller.Move(move * Time.deltaTime);
    }
}
