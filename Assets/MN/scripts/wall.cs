using UnityEngine;

public class wall : MonoBehaviour
{
    public float speed = 2;
    void Update()
    {

        speed += 0.002f;
        Vector3 movement = new Vector3(0,0,1);
        transform.Translate(movement*speed*Time.deltaTime);
    }
}
