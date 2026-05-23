using System.Collections;
using System.Collections.Generic;
// using Microsoft.Azure.Kinect.BodyTracking;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    private MenuInputs menuInputActions;
    private static float cooldownTime = 5f;
    static bool blockButton = false;
    private float altSpeed = 700f;
    [SerializeField] GameObject altController;
    private Transform lHand, rHand;
    private Vector3 lMove, rMove;
    // set up for start scene
    private Vector2 horizBounds = new Vector2(-1100, 1100);
    private Vector2 vertBounds = new Vector2(-570, 620);

    public static MenuController Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null & Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        menuInputActions = new MenuInputs();
        lHand = altController.transform.GetChild(0).GetChild(1);
        rHand = altController.transform.GetChild(0).GetChild(0);
    }

    void FixedUpdate()
    {
        if (altController.transform.GetChild(0) == null || !altController.transform.GetChild(0).gameObject.activeSelf)
        {
            return;
        }
        lHand.Translate(lMove * altSpeed * Time.deltaTime);
        rHand.Translate(rMove * altSpeed * Time.deltaTime);

        // clamp so doesn't go out of bounds
        lHand.localPosition = new Vector3(Mathf.Clamp(lHand.localPosition.x, horizBounds.x, horizBounds.y), Mathf.Clamp(lHand.localPosition.y, vertBounds.x, vertBounds.y), 0);
        rHand.localPosition = new Vector3(Mathf.Clamp(rHand.localPosition.x, horizBounds.x, horizBounds.y), Mathf.Clamp(rHand.localPosition.y, vertBounds.x, vertBounds.y), 0);
    }

    public void OnWon()
    {
        if (blockButton)
        {
            return;
        }
        StartCoroutine(ButtonCooldown());
        Debug.Log("Won selected");
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            GameManager.Instance.StartFadeOutSceneChange(1, 0.8f);
            //SceneManager.LoadScene(1);
        }
        else
        {
            //SceneManager.LoadScene(2);
            GameManager.Instance.StartFadeOutSceneChange(2, 0.8f);
        }
    }
    public void OnMage()
    {
        if (blockButton)
        {
            return;
        }
        StartCoroutine(ButtonCooldown());
        Debug.Log("Mage selected");
        if (SceneManager.GetActiveScene().buildIndex == 3)
        {
            GameManager.Instance.StartFadeOutSceneChange(1, 0.8f);
            //SceneManager.LoadScene(1);
        }
        else
        {
            GameManager.Instance.StartFadeOutSceneChange(3, 0.8f);
            //SceneManager.LoadScene(3);
        }
    }
    public void OnBil()
    {
        if (blockButton)
        {
            return;
        }
        StartCoroutine(ButtonCooldown());
        if (SceneManager.GetActiveScene().buildIndex == 4)
        {
            GameManager.Instance.StartFadeOutSceneChange(1, 0.8f);
            //SceneManager.LoadScene(1);
        }
        else
        {
            GameManager.Instance.StartFadeOutSceneChange(4, 0.8f);
            //SceneManager.LoadScene(4);
        }
    }

    public void OnMenu()
    {
        if (blockButton)
        {
            return;
        }
        blockButton = false;
        // StartCoroutine(ButtonCooldown());
        Debug.Log("Menu selected");
        GameManager.Instance.StartFadeOutSceneChange(1, 0.8f);
        //SceneManager.LoadScene(1);
        Rocket.Instance.smokeReset();
    }

    public void OnLaunchRocket()
    {
        Debug.Log("Launching rocket");
        StartCoroutine(ButtonCooldown());
        //SceneManager.LoadScene(1);
        GameManager.Instance.StartFadeOutSceneChange(1, 0.8f);
        StartCoroutine(Rocket.Instance.LaunchPower());

        SerialCommunication.Instance.ResetArduino();
    }

    static IEnumerator ButtonCooldown()
    {
        blockButton = true;
        yield return new WaitForSeconds(cooldownTime);
        blockButton = false;
    }

    public void OnLHand(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        lMove = new Vector3(-input.x, input.y, 0);
    }

    public void OnRHand(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        rMove = new Vector3(input.x, input.y, 0);
    }

    public void OnAltControl()
    {
        altController.GetComponent<AltCtrl>().OnChildEnable(!altController.transform.GetChild(0).gameObject.activeSelf);
    }

    public void OnSettings()
    {
        GameObject settings = GameObject.Find("/KinectController/Canvas(For Settings)/Settings");
        if (settings == null)
        {
            Debug.Log("error: settings not found");
            return;
        }
        GameObject settingsChild = settings.transform.GetChild(0).gameObject;
        settingsChild.SetActive(!settingsChild.activeSelf);
        // Hand.settingsBlock = settingsChild.activeSelf;
    }

    public void SetBounds(Vector2 horizontal, Vector2 vertical)
    {
        horizBounds = horizontal;
        vertBounds = vertical;
    }

}
