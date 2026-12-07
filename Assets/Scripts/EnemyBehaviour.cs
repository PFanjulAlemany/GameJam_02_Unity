using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    [SerializeField] private int vidas; 
    [SerializeField] private float speed; 
    private bool detected; 
    private bool canShoot; 
    private float cooldownTimer; 
    private float shootCooldown = 2f;

    private Transform t; 

    void Start()
    {
        t = GetComponent<Transform>();
    }

    
    void Update()
    {
    
        if(!canShoot)
        {
            cooldownTimer -= Time.deltaTime;    
        }
        if(cooldownTimer<0)
        {
            canShoot = true;
            cooldownTimer = 0; 
        }


        Vector3 playerPosition = new Vector3(GameManager.instance.player.transform.position.x, 0, GameManager.instance.player.transform.position.z);
        Vector3 enemyPosition = new Vector3(t.position.x, 0, t.position.z);
        Vector3 direccion = playerPosition - enemyPosition; 

        if(Vector3.Distance(GameManager.instance.player.transform.position, t.position)<14)
        {
            detected = true; 
        }
        if(detected &&
           Vector3.Distance(GameManager.instance.player.transform.position, t.position)>9
        )
        {
            t.position += direccion.normalized * speed * Time.deltaTime; 
            t.LookAt(playerPosition);
        }
        else if(Vector3.Distance(GameManager.instance.player.transform.position, t.position)<=9)
        {
            t.LookAt(playerPosition);
            if(canShoot)
            {
                canShoot = false;
                cooldownTimer = shootCooldown; 

                Vector3 spawnPosition = new Vector3(t.position.x + direccion.normalized.x, 1, t.position.z + direccion.normalized.z);

                // rotacion projectil manual

                float anguloEuler;

                //anguloEuler = arccos (new Vector2(1 * direccion.x ) + new Vector2(0 * direccion.z));

                float productoEscalar = direccion.normalized.x;
                anguloEuler = Mathf.Acos(productoEscalar);
                anguloEuler = anguloEuler * 180 / Mathf.PI; 

                if(direccion.z > 0) 
                    anguloEuler = -anguloEuler + 360;
            
                Quaternion anguloQuaternion =  Quaternion.Euler(0,anguloEuler,0);  

                GameObject projectile = GameManager.instance.instantiateProjectile(spawnPosition, anguloQuaternion, true);
                projectile.GetComponent<ProjectileShot>().direction = direccion.normalized;
                projectile.GetComponent<ProjectileShot>().moving = true;
            }
        }

    }
}
