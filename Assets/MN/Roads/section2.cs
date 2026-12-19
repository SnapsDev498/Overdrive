using UnityEngine;

public class ionsect : MonoBehaviour
{
    public GameObject p1;
    public GameObject p2;
    public GameObject wayPointObject;
    private void Awake()
    {
        int type = Random.Range(1,3);
        if (type == 1)
        {
            Instantiate(wayPointObject,p1.transform.position,Quaternion.identity);
        }
        if (type == 2)
        {
            Instantiate(wayPointObject,p2.transform.position,Quaternion.identity);
        }
    } 
}
