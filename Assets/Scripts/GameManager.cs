using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject player;
    public GameObject projectile;
    public Camera mainCamera; 
    public static GameManager _instance; 
    public static GameManager instance  
    {
        get
        { 
            if(_instance==null)
            {
                _instance = FindAnyObjectByType<GameManager>();
                if(_instance == null)
                Debug.LogError("GameManager object is missing from the scene");
            }
            return _instance; 
        }
    }

    void Awake()
    {
        if(instance != this)
        {
            Destroy(gameObject);
            Debug.LogError("Theres more than one gameManager object");
            return; 
        }
        DontDestroyOnLoad(_instance);
    }
    void Start()
    {
        Instantiate(player);
    }


    void Update()
    {
        
    }
}
