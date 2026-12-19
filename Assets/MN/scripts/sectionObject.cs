using UnityEngine;

public class sectionObject : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("wall"))
        { 
            Destroy(transform.parent.gameObject);
        }
    }
}

