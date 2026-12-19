using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class mainSceneContrroller : MonoBehaviour
{
    public InputActionAsset Inputs_Actions;
    private InputAction m_restartAction;
    private InputAction m_homeAction;
    InputActionMap menuActions;
    string carType;
    public GameObject car1;
    public GameObject car2;
    public GameObject car3;
    public GameObject car4;
    public GameObject car5;
    public GameObject car6;

    void Awake()
    {
        InputSystem.actions.FindActionMap("UI").Disable();
        Vector3 carPos = new Vector3(transform.position.x,transform.position.y+4,transform.position.z);
       carType = File.ReadAllText(Application.persistentDataPath+"/bin.bin");

       if (carType == "11111000110001"+"1110110100001")
        {
            Instantiate(car1,carPos,Quaternion.identity);
        }
        if (carType == "11111000110001"+"110110111100010111")
        {
            Instantiate(car2,carPos,Quaternion.identity);
        }
        if (carType == "11111000110001"+"1101001010101010")
        {
            Instantiate(car3,carPos,Quaternion.identity);
        }
        if (carType == "11111000110001"+"0110001100111010")
        {
            Instantiate(car4,carPos,Quaternion.identity);
        }
        if (carType == "11111000110001"+"0001000010100010101")
        {
            Instantiate(car5,carPos,Quaternion.identity);
        }
        if (carType == "11111000110001"+"111100001111")
        {
            Instantiate(car6,carPos,Quaternion.identity);
        }

       menuActions = InputSystem.actions.FindActionMap("UI",true);
       m_restartAction = menuActions.FindAction("Start");
       m_homeAction = menuActions.FindAction("Back");
    }
    public void LoadSceneByName(string scene_Name)
    {
        SceneManager.LoadScene(scene_Name);
    }

    void Update()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player.GetComponent<carController>().gameOver)
        {
            InputSystem.actions.FindActionMap("UI").Enable();
            if (m_restartAction.WasPressedThisFrame())
            {
                Time.timeScale = 1;
                LoadSceneByName("Main");
            }
            if (m_homeAction.WasPressedThisFrame())
            {
                LoadSceneByName("carScene");
            }    
        }
        
    }
}
