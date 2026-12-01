using UnityEngine;
using UnityEngine.InputSystem;

public class ProjectileShot : MonoBehaviour
{
    [SerializeField] private float force; 
    public Camera cam; 
    private InputAction mouseScreenPosition; 

    void Start()
    {
        mouseScreenPosition = InputSystem.actions.FindAction("Point");
    }


    void Update()
    {
        Vector2 screenPosition = mouseScreenPosition.ReadValue<Vector2>();
        Vector3 mousePosition = new Vector3(screenPosition.x, screenPosition.y, GameManager.instance.mainCamera.nearClipPlane);
        Vector3 clickPoint = GameManager.instance.mainCamera.ScreenToWorldPoint(mousePosition);
        //Vector3 clickPoint = cam.ScreenToWorldPoint(mousePosition);
        Debug.Log(clickPoint);
        Vector3 direccionDisparo = new Vector3 (clickPoint.x, 0, clickPoint.y) - new Vector3(transform.position.x, 0, transform.position.y); 
        transform.position += direccionDisparo.normalized * force * Time.deltaTime;
    }

    void OnCollisionEnter(Collision collision)
    {
        if(!collision.gameObject.CompareTag("Player"))
            Destroy(gameObject);
        if(collision.gameObject.CompareTag("Enemy"))
            Destroy(collision.gameObject);
    }
}
