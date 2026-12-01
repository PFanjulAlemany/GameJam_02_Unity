using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ProjectileSpawner : MonoBehaviour
{
    private InputAction shoot; 
    [SerializeField] private float shootCooldown = 1f; 
    private bool canShoot = true; 
    private float cooldownTimer;
    void Start()
    {
        shoot = InputSystem.actions.FindAction("Attack");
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
            GameManager.instance.player.GetComponent<PlayerController>().isShooting = true; 
            Instantiate(GameManager.instance.projectile, transform.position + GameManager.instance.player.transform.forward/2 , Quaternion.identity);    
        }
    }
}
