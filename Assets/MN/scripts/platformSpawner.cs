using UnityEngine;

public class platformSpawner : MonoBehaviour

{

    public GameObject platformPrefab_1;
    public GameObject platformPrefab_2;
    public GameObject platformPrefab_3;
    public int sectorWidth;
    int sectionNumber = 0;
    int nextSection = 0;
    int numberOfChildren = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void AddSection()
    {
          
        if (nextSection == 0)
        {
            numberOfChildren += 1;  
            sectionNumber = Random.Range(1,4);
            Debug.Log(sectionNumber);
            if (sectionNumber == 1)
            {
                Vector3 sectorPosition = new Vector3(transform.position.x,transform.position.y,transform.position.z+(sectorWidth*numberOfChildren));
                Instantiate(platformPrefab_1,sectorPosition,Quaternion.identity,transform);
                sectionNumber = 0;
                nextSection = 0;
            }
            if (sectionNumber == 2)
            {
                Vector3 sectorPosition = new Vector3(transform.position.x,transform.position.y,transform.position.z+(sectorWidth*numberOfChildren));
                Instantiate(platformPrefab_2,sectorPosition,Quaternion.identity,transform);
                sectionNumber = 0;
                nextSection = 1;
            }
            if (sectionNumber == 3)
            {
                Vector3 sectorPosition = new Vector3(transform.position.x,transform.position.y,transform.position.z+(sectorWidth*numberOfChildren));
                Instantiate(platformPrefab_3,sectorPosition,Quaternion.identity,transform);
                sectionNumber = 0;
                nextSection = 0;
            }
        }
        else{
            if (nextSection == 1)    
            {
                numberOfChildren += 1;
                Debug.Log("5");
                Vector3 sectorPosition = new Vector3(transform.position.x,transform.position.y,transform.position.z+(sectorWidth*numberOfChildren));
                Instantiate(platformPrefab_3,sectorPosition,Quaternion.identity,transform);
                sectionNumber = 0;
                nextSection = 0;
            }
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        int numberOfChildren2 = transform.childCount;  
        if (numberOfChildren2 < 20)
        {
            AddSection();
        }
    }
}
