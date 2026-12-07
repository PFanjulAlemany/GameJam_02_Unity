using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private InputAction moveInput; 
    private CharacterController characterController; 
    [SerializeField] private float speed; 
    private float gravity = -9.8f;  
    public bool isShooting; 
    public Vector3 shootingLookPosition; 


    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        characterController = GetComponent<CharacterController>();

    }


    void Update()
    {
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
            
            Camera.main.transform.position = transform.position + new Vector3(0, 24, -18);

            //Animations
            if(movementRead != Vector2.zero)
            {
                GetComponent<animationStateController>().walking = true; 
                GetComponent<animationStateController>().shooting = false;
                GetComponent<animationStateController>().idling = false;
            }
            else if(movementRead == Vector2.zero)
            {
                GetComponent<animationStateController>().walking = false; 
                GetComponent<animationStateController>().shooting = false;
                GetComponent<animationStateController>().idling = true;
            }
        }
    }
}
