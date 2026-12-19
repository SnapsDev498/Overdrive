using UnityEngine;

public class section3 : MonoBehaviour
{
    public GameObject p1;
    public GameObject wayPointObject;
    private void Awake()
    {
        int type = Random.Range(1,3);
        if (type == 1)
        {
            Instantiate(wayPointObject,p1.transform.position,Quaternion.identity);
        }
    } 
}
