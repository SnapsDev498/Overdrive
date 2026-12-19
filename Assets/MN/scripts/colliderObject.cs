using UnityEngine;

public class colliderObject : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {  
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.GetComponent<carController>().playerScore += 2;
            Destroy(gameObject);
        }
    }
}