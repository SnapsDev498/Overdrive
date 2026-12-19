using TMPro;
using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using System.Linq;


public class carController : MonoBehaviour
{

    public InputActionAsset input_Actions;
    private  InputActionMap carActionMap;
    private InputAction m_moveAction;
    private InputAction m_brakeAction;
    private InputAction m_accelerateAction;
    private InputAction m_deccelerateAction;
    private InputAction m_RestartAction;


    public WheelCollider backwheelright;
    public WheelCollider backwheelleft;
    public WheelCollider frontwheelright;
    public WheelCollider frontwheelleft;

    public GameObject FR;
    public GameObject FL;
    public GameObject RR;
    public GameObject RL;


    public float motorForce;
    public float currentBrakeForce = 4000f;
    float maxSteerAngle = 50;
    float currentSteerAngle = 0;
    public float speed = 3;


    public bool isActive = true;
    public float fuelAmount = 100f; 
    private GameObject fuelGage;
    public bool gameOver = false;
    public GameObject gameOverScreen;
    private GameObject canvasParent;

    public int playerScore = 0;
    public GameObject scoreText;
    public bool isFourWheel = false;
    private int ov = 0;
    int highScore = 0;

    public GameObject patrolSound;
    public GameObject hitSound;
    public GameObject buttonSound;
    public GameObject crashSound;
    public GameObject engineSound;

    private float enginePitch = 1;
    private float maxPitch;

    private DataModel carData;

    
    
  
   void OnEnable()
    {
       InputSystem.actions.FindActionMap("Car").Enable();
    }

    void OnDisable()
    {
       InputSystem.actions.FindActionMap("Car").Disable();
    }
    void Awake()
    {
        
        
        string highScoreText = File.ReadAllText(Application.persistentDataPath+"/10111.bin");
        highScore = int.Parse(highScoreText);

        patrolSound = GameObject.FindGameObjectWithTag("patrolSound");
        hitSound = GameObject.FindGameObjectWithTag("hitSound");
        buttonSound = GameObject.FindGameObjectWithTag("buttonSound");
        crashSound = GameObject.FindGameObjectWithTag("crashSound");
        engineSound = GameObject.FindGameObjectWithTag("engineSound");

        ov = 0;
        scoreText = GameObject.FindGameObjectWithTag("score");
        scoreText.GetComponent<TMP_Text>().text = playerScore.ToString();

        InputSystem.actions.FindActionMap("UI").Disable(); 

  
        fuelGage = GameObject.FindGameObjectWithTag("FuelGage");
        canvasParent = GameObject.FindGameObjectWithTag("CanvasParent");

        playerScore = 0;    
        fuelAmount = 100;
        
        Time.timeScale = 1;
        isActive = true;
        gameOver = false;
        
        carActionMap = InputSystem.actions.FindActionMap("Car",true);

        m_moveAction = carActionMap.FindAction("Move");
        m_brakeAction = carActionMap.FindAction("Brake");
        m_accelerateAction = carActionMap.FindAction("Accelerate");
        m_deccelerateAction = carActionMap.FindAction("Deccelerate");
        m_RestartAction = carActionMap.FindAction("Restart");
       
    }
    void HandleMotor()
    {
        
        Vector2 accelerationInput = m_accelerateAction.ReadValue<Vector2>();
        backwheelright.motorTorque = accelerationInput.y*motorForce*speed;
        backwheelleft.motorTorque = accelerationInput.y*motorForce*speed;

        if (accelerationInput.y >= 1)
        {
            enginePitch += 0.01f;
        }
        else
        {
            enginePitch -= 0.03f;
        }

        if (enginePitch <= 1)
        {
            enginePitch = 1;
        }
        if (enginePitch >= maxPitch)
        {
            enginePitch = maxPitch;
        }

        engineSound.GetComponent<AudioSource>().pitch = enginePitch;

        if (isFourWheel)
        {
            maxPitch = 3;
            frontwheelleft.motorTorque = accelerationInput.y*motorForce*speed;
            frontwheelright.motorTorque = accelerationInput.y*motorForce*speed; 
        }
        else
        {
            maxPitch = 2;
        }
          
        ApplyBraking();
    }

    void HandleSteering()
    {
        if (isFourWheel)
        {
            maxSteerAngle = 60f;
        }
        else
        {
            maxSteerAngle = 50f;
        }
        Vector2 movementInputAngle = m_moveAction.ReadValue<Vector2>();
        currentSteerAngle = movementInputAngle.x*maxSteerAngle;
        frontwheelleft.steerAngle = currentSteerAngle;
        frontwheelright.steerAngle = currentSteerAngle;
    }

    void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheeltransform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        wheeltransform.position = pos;
        wheeltransform.rotation = rot;
    }

    void UpdateWheels()
    {
        UpdateSingleWheel(frontwheelright, FR.transform);
        UpdateSingleWheel(frontwheelleft, FL.transform);
        UpdateSingleWheel(backwheelright, RR.transform);
        UpdateSingleWheel(backwheelleft, RL.transform);
    }
    void ApplyBraking()
    {
        if (m_brakeAction.IsPressed())
        {
            currentBrakeForce = 100000f;
        }
        else
        {
            currentBrakeForce = 0f;
        }

        backwheelleft.brakeTorque = currentBrakeForce;
        backwheelright.brakeTorque = currentBrakeForce;
        frontwheelleft.brakeTorque = currentBrakeForce;
        frontwheelright.brakeTorque = currentBrakeForce;
    }

    public void AddFuel()
    {
        fuelAmount = 100f;
    }

    void RestartGame()
    {
        
    }

    void Update()
    {
        if (playerScore == 50)
        {
            carData = ReadData();
            SaveData("110110111100010111",carData.binRef2,carData.binRef3,carData.binRef4,carData.binRef5);
        }
        if (playerScore == 100)
        {
            carData = ReadData();
            SaveData(carData.binVar,"1101001010101010",carData.binRef3,carData.binRef4,carData.binRef5);
        }
        if (playerScore == 150)
        {
            carData = ReadData();
            SaveData(carData.binVar,carData.binRef2,"0110001100111010",carData.binRef4,carData.binRef5);
        }
        if (playerScore == 200)
        {
            carData = ReadData();
            SaveData(carData.binVar,carData.binRef2,carData.binRef3,"0001000010100010101",carData.binRef5);
        }
        if (playerScore == 250)
        {
            carData = ReadData();
            SaveData(carData.binVar,carData.binRef2,carData.binRef3,carData.binRef4,"111100001111");
        }

        scoreText.GetComponent<TMP_Text>().text = playerScore.ToString();
        if (fuelAmount <= 0)
        {
            Time.timeScale = 0;
            if (ov == 0)
            {
            hitSound.GetComponent<AudioSource>().Play();
            Instantiate(gameOverScreen,canvasParent.transform,false);
            ov = 1;
            }
            isActive = false;
            gameOver = true;

        }
        
        if (gameOver)
        {
            InputSystem.actions.FindActionMap("UI").Enable();
            if (m_RestartAction.WasPressedThisFrame())
            {
                buttonSound.GetComponent<AudioSource>().Play();
                RestartGame(); 
            }
            
        }
        if (isActive)
        {   
            if (playerScore > highScore)
            {
                File.WriteAllText(Application.persistentDataPath+"/10111.json",playerScore.ToString());
            }    
            fuelAmount -= 7*Time.deltaTime;
            fuelGage.transform.localScale = new Vector3(1,(1*fuelAmount)/100,1);

            HandleMotor();
            HandleSteering();
            UpdateWheels();
        }
    }

    
    void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Fuel"))
        {
            patrolSound.GetComponent<AudioSource>().Play();
            AddFuel();
            Destroy(other.gameObject);
        }

        if (other.CompareTag("wall"))
        {
            
            Time.timeScale = 0;
            if (ov == 0)
            {
            hitSound.GetComponent<AudioSource>().Play();
            Instantiate(gameOverScreen,canvasParent.transform,false); 
            ov = 1;
            }
            
            isActive = false;
            gameOver = true;
        }
        
    }

    public void OnCollisionEnter()
    {
        crashSound.GetComponent<AudioSource>().Play();
    }

    public DataModel ReadData()
    {
        DataModel m_model = JsonUtility.FromJson<DataModel>(File.ReadAllText(Application.persistentDataPath+"/binary.json"));
        return m_model;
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
}
