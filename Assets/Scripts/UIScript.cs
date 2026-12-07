using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class UIScript : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI healthText;  

    private int maxHealth = 10; 

    void Start()
    {
        slider.maxValue = maxHealth;
        slider.value = maxHealth; 
    }

    void Update()
    {
        Debug.Log(GameManager.instance.player.GetComponent<PlayerStats>().health);
        slider.value = GameManager.instance.player.GetComponent<PlayerStats>().health; 

        healthText.GetComponent<TextMeshProUGUI>().text = slider.value + "/" + slider.maxValue;
        
    }
}
