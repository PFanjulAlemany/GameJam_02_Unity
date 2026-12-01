using System;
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
        }
        
        float clickAttack = shoot.ReadValue<float>();


        if(clickAttack==1 && canShoot)
        {
            canShoot=false;
            cooldownTimer = shootCooldown;
            
            /*
            Vector3 direccionDisparo = new Vector3(
                mousePosition.x-GameManager.instance.player.transform.position.x, 
                0, 
                mousePosition.y - GameManager.instance.player.transform.position.x
            );

            GameManager.instance.player.GetComponent<PlayerController>().shootingLookPosition = direccionDisparo.normalized;
            */


            Ray ray = Camera.main.ScreenPointToRay(mouseScreenPosition.ReadValue<Vector2>());

            if(Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, 1 >> 0))
            {
                mousePosition = hit.point;
                Debug.Log(mousePosition);
       
            }

            GameManager.instance.player.GetComponent<PlayerController>().isShooting = true; 
            GameObject projectile = GameManager.instance.instantiateProjectile(mousePosition);   
        }
    }
}
