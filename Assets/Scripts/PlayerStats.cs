using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int health = 10;
    /*public int Health
    {
        get{return health;}
        set{health = value;}   
    }*/
    
    void Start()
    {
        
    }


    void Update()
    {
        die();
    }
    bool die()
    {
        if(health <=0)
        {
            Debug.Log("You Lost ");
        }
        return true; 
    }
}
