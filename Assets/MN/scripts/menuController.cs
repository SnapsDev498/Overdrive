using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class menuController : MonoBehaviour
{

    
    
    public InputActionAsset Inputs_Actions;
    private InputAction m_startAction;
    private InputAction m_backAction;
    private InputAction m_oneAction;
    private InputAction m_twoAction;
    private InputAction m_threeAction;
    private InputAction m_fourAction;
    private InputAction m_fiveAction;
    private InputAction m_sixAction;
    InputActionMap menuActions;

    public RawImage carOneBtn;
    public RawImage carTwoBtn;
    public RawImage carThreeBtn;
    public RawImage carFourBtn;
    public RawImage carFiveBtn;
    public RawImage carSixBtn;

    public Texture carTwoLocked;
    public Texture carThreeLocked;
    public Texture carFourLocked;
    public Texture carFiveLocked;
    public Texture carSixLocked;


    DataModel t_model;
    public int currentCar = 1;
    string path;
    string path2;
    string path3;


    void OnEnable()
    {
        InputSystem.actions.FindActionMap("UI").Enable();
    }
    void OnDisable()
    {
        InputSystem.actions.FindActionMap("UI").Disable();
    }
    void Awake()
    {
       path = Path.Combine(Application.persistentDataPath+"/binary.json");
       if (!File.Exists(path))
        {
           SaveData2(); 
        }

        path2 = Path.Combine(Application.persistentDataPath+"/10111.bin");
       if (!File.Exists(path2))
        {
           File.WriteAllText(Application.persistentDataPath+"/10111.bin","0");
        }

        path3 = Path.Combine(Application.persistentDataPath+"/bin.bin");
       if (!File.Exists(path3))
        {
            File.WriteAllText(Application.persistentDataPath+"/bin.bin","11111000110001"+"1110110100001");
        }
       
        
       t_model = ReadData();
       menuActions = InputSystem.actions.FindActionMap("UI",true);
       m_startAction = menuActions.FindAction("Start");
       m_backAction = menuActions.FindAction("Back");
       m_oneAction = menuActions.FindAction("car1");
       m_twoAction = menuActions.FindAction("car2");
       m_threeAction = menuActions.FindAction("car3");
       m_fourAction = menuActions.FindAction("car4");
       m_fiveAction = menuActions.FindAction("car5");
       m_sixAction = menuActions.FindAction("car6");
    }
    public void LoadSceneByName(string scene_Name)
    {
        SceneManager.LoadScene(scene_Name);
    }

    void Update()
    {
        if (t_model.binVar == "110110111100010111")
        {
            
        }
        else
        {
            carTwoBtn.texture = carTwoLocked;
        }


        if (t_model.binRef2 == "1101001010101010")
        {
            
        }
        else
        {
            carThreeBtn.texture = carThreeLocked;
        }


        if (t_model.binRef3 == "0110001100111010")
        {
            
        }
        else
        {
            carFourBtn.texture = carFourLocked;
        }

        if (t_model.binRef4 == "0001000010100010101")
        {
            
        }
        else
        {
            carFiveBtn.texture = carFiveLocked;
        }

        if (t_model.binRef5 == "111100001111")
        {
            
        }
        else
        {
            carSixBtn.texture = carSixLocked;
        }



        if (m_startAction.WasPressedThisFrame())
        {
            LoadSceneByName("Main");
        }
        if (m_backAction.WasPressedThisFrame())
        {
            LoadSceneByName("carScene");
        }
        if (m_oneAction.WasPressedThisFrame() && t_model.binNum == "1110110100001")
        {
            File.WriteAllText(Application.persistentDataPath+"/bin.bin","11111000110001"+"1110110100001");
        }
        if (m_twoAction.WasPressedThisFrame() && t_model.binVar == "110110111100010111")
        {
            File.WriteAllText(Application.persistentDataPath+"/bin.bin","11111000110001"+"110110111100010111");
        }
        if (m_threeAction.WasPressedThisFrame() && t_model.binRef2 == "1101001010101010")
        {
            File.WriteAllText(Application.persistentDataPath+"/bin.bin","11111000110001"+"1101001010101010");
        }
        if (m_fourAction.WasPressedThisFrame() && t_model.binRef3 == "0110001100111010")
        {
            File.WriteAllText(Application.persistentDataPath+"/bin.bin","11111000110001"+"0110001100111010");
        }
        if (m_fiveAction.WasPressedThisFrame() && t_model.binRef4 == "0001000010100010101")
        {
            File.WriteAllText(Application.persistentDataPath+"/bin.bin","11111000110001"+"0001000010100010101");
        }
        if (m_sixAction.WasPressedThisFrame() && t_model.binRef5 == "111100001111")
        {
            File.WriteAllText(Application.persistentDataPath+"/bin.bin","11111000110001"+"111100001111");
        }

    }


    public void SaveData2()
    {
        DataModel m_model = new DataModel();
        m_model.binRef = "11111000110001"+"1011110110";
        m_model.binNum = "1110110100001";
        m_model.binVar = "1101101116578100010111";
        m_model.binRef2 = "11010023571010101010";
        m_model.binRef3 = "011000098701100111010";
        m_model.binRef4 = "0001000010177789500010101"; 
        m_model.binRef5 = "111100078146001111";

        string json = JsonUtility.ToJson(m_model);
        File.WriteAllText(Application.persistentDataPath+"/binary.json",json);
    }
    public void SaveData(string one,string two,string three, string four,string five)
    {
        DataModel m_model = new DataModel();
        m_model.binRef = "11111000110001"+"1011110110";
        m_model.binNum = "1110110100001";
        m_model.binVar = one;
        m_model.binRef2 = two;
        m_model.binRef3 = three;
        m_model.binRef4 = four; 
        m_model.binRef5 = five;

        string json = JsonUtility.ToJson(m_model);
        File.WriteAllText(Application.persistentDataPath+"/binary.json",json);
    }

    public DataModel ReadData()
    {
        DataModel m_model = JsonUtility.FromJson<DataModel>(File.ReadAllText(Application.persistentDataPath+"/binary.json"));
        return m_model;
    }
}

[Serializable]
public class DataModel
{
    public string binRef = "11111000110001"+"1110110100001";
    public string binNum = "1110110100001";
    public string binVar = "1101101116578100010111";
    public string binRef2 = "11010023571010101010";
    public string binRef3 = "011000098701100111010";
    public string binRef4 = "0001000010177789500010101"; 
    public string binRef5 = "111100078146001111";
}
