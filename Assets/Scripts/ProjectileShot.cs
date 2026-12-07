using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class ProjectileShot : MonoBehaviour
{
    [SerializeField] private float force; 
    public Vector3 direction; 
    public bool moving; 
    public bool isEnemies; 

    void Start()
    {
    
    }


    void Update()
    {
        if(moving)
        {
            transform.position += direction * force * Time.deltaTime; 

            if(transform.position.x > GameManager.instance.player.transform.position.x + Screen.width/2 ||
                transform.position.x < GameManager.instance.player.transform.position.x - Screen.width/2 ||
                transform.position.y > GameManager.instance.player.transform.position.y + Screen.height/2 ||
                transform.position.y < GameManager.instance.player.transform.position.y - Screen.height/2
            )
                Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(!isEnemies)
        {
            
        if(!collision.gameObject.CompareTag("Player"))
           Destroy(gameObject);
        if(collision.gameObject.CompareTag("Enemy"))
            Destroy(collision.gameObject);
        }
        else
        {
            if(!collision.gameObject.CompareTag("Enemy"))
                Destroy(gameObject);
            if(collision.gameObject.CompareTag("Player"))
                GameManager.instance.player.GetComponent<PlayerStats>().health--;
        }
    }
}
