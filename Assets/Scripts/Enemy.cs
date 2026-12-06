using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    public GameObject stone;
    bool playerDetected; // Variable to check if the player is detected
    public float cadency; // Time between attacks
    public Transform shootPoint;
    public float shootForce;
    public int health;
    public Slider sliderHealth;

    void Start()
    {
        sliderHealth.value = sliderHealth.maxValue = health;
    }

    private void OnTriggerEnter(Collider x)
    {
        if(x.gameObject.CompareTag("Player")) StartCoroutine("Attack");
    }

    private void OnTriggerExit(Collider x)
    {
        if(x.gameObject.CompareTag("Player")) StopCoroutine("Attack");
    }

    private void OnCollisionEnter(Collision x)
    {
        Debug.Log(x.gameObject.tag);
        if (x.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(1);
        }
        else if (x.gameObject.CompareTag("Tnt"))
        {
            TakeDamage(3);
        }
    }

    public void TakeDamage(int damage)
    {
        health--;
            sliderHealth.value = health;
            Debug.Log("Contacto");
            Debug.Log(health);
            if (health <= 0)
            {   
                // Stop all coroutines to prevent further attacks
                StopAllCoroutines();

                // Disable the enemy's components to simulate death
                GetComponent<Rigidbody>().isKinematic = true;
                GetComponent<SphereCollider>().enabled = false;
                GetComponent<CapsuleCollider>().enabled = false;
                GetComponent<Animator>().Play("Dying");

                this.enabled = false;
            }
    }

    public IEnumerator Attack()
    {
        while (true)
        {

            // Make the enemy look at the player
            transform.LookAt(GameObject.FindGameObjectWithTag("Player").transform);

            yield return new WaitForSeconds(0.2f);
            GetComponent<Animator>().Play("Attack");

            yield return new WaitForSeconds(cadency);
        }
    }

    public void ShootStone()
    {
        Instantiate(stone, shootPoint.position, shootPoint.rotation)
            .GetComponent<Rigidbody>().AddForce(shootPoint.forward * shootForce);
    }
}   
