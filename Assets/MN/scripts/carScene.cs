using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class carScene : MonoBehaviour
{
    public InputActionAsset Inputs_Actions;
    private InputAction m_startAction;
    InputActionMap carSceneActions;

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
       carSceneActions = InputSystem.actions.FindActionMap("UI",true);
       m_startAction = carSceneActions.FindAction("Start");
    }
    public void LoadSceneByName(string scene_Name)
    {
        SceneManager.LoadScene(scene_Name);
    }

    void Update()
    {
        if (m_startAction.WasPressedThisFrame())
        {
            LoadSceneByName("Menu");
        }
    }

}
