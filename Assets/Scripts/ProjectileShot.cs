using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class ProjectileShot : MonoBehaviour
{
    [SerializeField] private float force; 
    public Vector3 direction; 
    public bool moving; 

    void Start()
    {
        
    }


    void Update()
    {
        if(moving)
        {
            transform.position += direction * force * Time.deltaTime; 
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(!collision.gameObject.CompareTag("Player"))
           Destroy(gameObject);
        if(collision.gameObject.CompareTag("Enemy"))
            Destroy(collision.gameObject);
    }
}
