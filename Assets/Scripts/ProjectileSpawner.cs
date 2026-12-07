using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ProjectileSpawner : MonoBehaviour
{
    private InputAction shoot; 
    private InputAction mouseScreenPosition;  

    private Vector3 mousePosition; 
    
    [SerializeField] private float shootCooldown = 1f; 
    private bool canShoot = true; 
    private float cooldownTimer;
    
    
    void Start()
    {
        shoot = InputSystem.actions.FindAction("Attack");
        mouseScreenPosition = InputSystem.actions.FindAction("Point");
      
    }

    void Update()
    {
        if(!canShoot)
        {
            cooldownTimer -= Time.deltaTime; 
        }

        if(cooldownTimer<0) 
        {
            canShoot=true; 
            cooldownTimer=0;
            GameManager.instance.player.GetComponent<PlayerController>().isShooting = false; 
            GameManager.instance.player.GetComponent<animationStateController>().shooting = false;
        }
        
        float clickAttack = shoot.ReadValue<float>();


        if(clickAttack==1 && canShoot)
        {
            canShoot=false;
            cooldownTimer = shootCooldown;

            Ray ray = Camera.main.ScreenPointToRay(mouseScreenPosition.ReadValue<Vector2>());

            if(Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, 1 >> 0))
            {
                mousePosition = hit.point;
       
            }

            //----Personaje----
            GameManager.instance.player.GetComponent<PlayerController>().isShooting = true; 
            GameManager.instance.player.GetComponent<PlayerController>().shootingLookPosition = new Vector3(mousePosition.x, 1, mousePosition.z); 

            //---Disparo---

            Vector3 playerPosition = new Vector3(GameManager.instance.player.transform.position.x, 0, GameManager.instance.player.transform.position.z);
            Vector3 clickPosition = new Vector3(mousePosition.x, 0, mousePosition.z);
            Vector3 direccion = clickPosition - playerPosition; 
            Vector3 spawnPosition = playerPosition + direccion.normalized; 

            // rotacion projectil manual

            float anguloEuler;

            //anguloEuler = arccos (new Vector2(1 * direccion.x ) + new Vector2(0 * direccion.z));

            float productoEscalar = direccion.normalized.x;
            anguloEuler = Mathf.Acos(productoEscalar);
            anguloEuler = anguloEuler * 180 / Mathf.PI; 

            if(direccion.z > 0) 
                anguloEuler = -anguloEuler + 360;
            
            Quaternion anguloQuaternion =  Quaternion.Euler(0,anguloEuler,0);   

            // la rotacion se podía hacer automatica con funciones propias de Unity tipo  Quaternion rotacion = Quaternion.LookRotation(direccion);

            StartCoroutine (instanciarProyectil(direccion, spawnPosition, anguloQuaternion));

            //----Animacion disparo----
            GameManager.instance.player.GetComponent<animationStateController>().walking = false;
            GameManager.instance.player.GetComponent<animationStateController>().shooting = true;
            GameManager.instance.player.GetComponent<animationStateController>().idling = false;
        }
    }

    IEnumerator instanciarProyectil(Vector3 direccion, Vector3 spawnPosition, Quaternion anguloQuaternion)
    {
        yield return new WaitForSeconds(0.3f);

        GameObject projectile = GameManager.instance.instantiateProjectile(new Vector3(spawnPosition.x, 1.6f, spawnPosition.z), anguloQuaternion, false);

        projectile.GetComponent<ProjectileShot>().direction = direccion.normalized;
        projectile.GetComponent<ProjectileShot>().moving = true;
    }
}
