using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int health;
    public Slider sliderHealth;

    private void Start()
    {
        sliderHealth.value = sliderHealth.maxValue = health;
    }

    private void OnCollisionEnter(Collision x)
    {
        if (x.gameObject.CompareTag("StoneEnemy")){
            Debug.Log("Player Slider" + sliderHealth.value);
            Destroy(x.gameObject);
            health--;
            sliderHealth.value = health;
        }
    } 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Health"))
        {
            health++;
            sliderHealth.value = health;
            Destroy(other.gameObject);
        }
    }
}