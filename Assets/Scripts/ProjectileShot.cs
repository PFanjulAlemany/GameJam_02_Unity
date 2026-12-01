using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class ProjectileShot : MonoBehaviour
{
    [SerializeField] private float force; 

    void Start()
    {
        
    }


    void Update()
    {
        /*
        Vector3 direccionDisparo = new Vector3(
            mousePosition.x-GameManager.instance.player.transform.position.x, 
            0, 
            mousePosition.y - GameManager.instance.player.transform.position.x
        );
        transform.position += direccionDisparo.normalized * force * Time.deltaTime;
        */
    }

    void OnCollisionEnter(Collision collision)
    {
        //if(!collision.gameObject.CompareTag("Player"))
           // Destroy(gameObject);
        if(collision.gameObject.CompareTag("Enemy"))
            Destroy(collision.gameObject);
    }
}
