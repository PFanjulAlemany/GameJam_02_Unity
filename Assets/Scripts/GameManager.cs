using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    public GameObject player = null;
    [SerializeField] private GameObject projectilePrefab;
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
        player = Instantiate(playerPrefab);
    }


    void Update()
    {
        
    }

    public GameObject instantiateProjectile(Vector3 position, Quaternion anguloQuaternion, bool enemy)
    {
        GameObject projectile = Instantiate(projectilePrefab, position, anguloQuaternion);
        projectile.GetComponent<ProjectileShot>().isEnemies = enemy; 
        return projectile;
    }
}
