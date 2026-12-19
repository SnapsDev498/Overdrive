using UnityEngine;

public class section1 : MonoBehaviour
{
    public GameObject p1;
    public GameObject p2;
    public GameObject p3;
    public GameObject p4;
    public GameObject p5;
    public GameObject p6;
    public GameObject wayPointObject;


    private void Awake()
    {
        int type = Random.Range(1,7);
        if (type == 1)
        {
            Instantiate(wayPointObject,p1.transform.position,Quaternion.identity);
        }
        if (type == 2)
        {
            Instantiate(wayPointObject,p2.transform.position,Quaternion.identity);
        }
        if (type == 3)
        {
            Instantiate(wayPointObject,p3.transform.position,Quaternion.identity);
        }
        if (type == 4)
        {
            Instantiate(wayPointObject,p4.transform.position,Quaternion.identity);
        }
        if (type == 5)
        {
            Instantiate(wayPointObject,p5.transform.position,Quaternion.identity);
        }
        if (type == 6)
        {
            Instantiate(wayPointObject,p6.transform.position,Quaternion.identity);
        }
    }
}
