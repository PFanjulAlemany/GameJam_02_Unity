using UnityEngine;
using UnityEngine.InputSystem;

public class ProjectileShot : MonoBehaviour
{
    [SerializeField] private float force; 
    private InputAction mouseScreenPosition; 
    void Start()
    {
        mouseScreenPosition = InputSystem.actions.FindAction("Point");
    }


    void Update()
    {
        Vector2 mousePosition = mouseScreenPosition.ReadValue<Vector2>();
        Vector3 clickPoint = GameManager.instance.mainCamera.ScreenToWorldPoint(mousePosition);
        Debug.Log(clickPoint);
        Vector3 direccionDisparo = new Vector3 (clickPoint.x, 0, clickPoint.y) - new Vector3(transform.position.x, 0, transform.position.y); 
        transform.position += direccionDisparo.normalized * force * Time.deltaTime;
    }
}
