using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private InputAction moveInput; 
    private CharacterController characterController; 
    [SerializeField] private float speed; 
    private float gravity = -9.8f;  
    public bool isShooting = false; 
    private InputAction mouseScreenPosition;


    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        mouseScreenPosition = InputSystem.actions.FindAction("Point");
        characterController = GetComponent<CharacterController>();
    }


    void Update()
    {
        Vector2 mousePosition = mouseScreenPosition.ReadValue<Vector2>();
        Vector3 mouseWorldPosition = GameManager.instance.mainCamera.ScreenToWorldPoint(mousePosition);
        Vector3 shootingLookPosition = new Vector3 (mouseWorldPosition.x, 0, mouseWorldPosition.z);

        Vector2 movementRead =  moveInput.ReadValue<Vector2>();
        Vector3 movement = new Vector3(movementRead.x, gravity, movementRead.y);
        Vector3 targetLook = new Vector3(movementRead.x, 0, movementRead.y);

        if(isShooting)
        {
            transform.LookAt(shootingLookPosition);   
        }
        else
        {
            characterController.Move(movement * speed * Time.deltaTime);
            transform.LookAt(transform.position+targetLook);
        }
    }
}
