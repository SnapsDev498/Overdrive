using UnityEngine;

public class gasCan : MonoBehaviour
{

    float pos = 0f;
    public float angle = 10f;
    public float  speed = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        angle += 0.4f;
        if (angle >= 360)
        {
            angle = 0;
        }
        pos = Mathf.Sin(angle);
        transform.Rotate(new Vector3(0,0,5));
        Vector3 movement = new Vector3(transform.position.x,transform.position.y+pos*speed*Time.deltaTime,transform.position.z);
        transform.position = movement;
    }
}
