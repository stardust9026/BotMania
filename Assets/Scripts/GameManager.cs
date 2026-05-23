using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float rocketScaleBilGame = 0.65f;
    public static GameManager Instance { get; private set; }
    public bool gameStarted = false;
    public float lastSelect = 0f;
    public float timeOut = 180f; // 3 minutes
    private float resetBoxPopUpTime = 20f;
    private GameObject resetBox;
    private Color bottom, mid, top;
    [SerializeField] 
    public bool holdEnabled;
    public bool puckState = false;
    public bool comingFromGame = false;

    [SerializeField]
    private GameObject FadeCanvasGoup;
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

        Screen.SetResolution(1920, 1080, true);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
    }

    void Start()
    {
        bottom = Rocket.Instance.bottomMat.color;
        mid = Rocket.Instance.middleMat.color;
        top = Rocket.Instance.topMat.color;

        Hand.EnableHold(holdEnabled);
        resetBox = GameObject.Find("/KinectController/Canvas(For Settings)/Reset").transform.GetChild(0).gameObject;
        FadeCanvasGoup.GetComponent<CanvasGroup>().alpha = 0;
    }

    void FixedUpdate()
    {
        lastSelect += Time.deltaTime;
        if (lastSelect > timeOut - resetBoxPopUpTime && SceneManager.GetActiveScene().buildIndex != 0)
        {
            if (resetBox != null)
            {
                resetBox.SetActive(true);
                resetBox.transform.GetChild(1).GetComponent<TMP_Text>().text =
                    "Game will reset in " + (int)(timeOut - lastSelect + 1) + " seconds...";
            }
        }
        if (lastSelect > timeOut) 
        {
            SceneManager.LoadScene(0);
            Rocket.Instance.Reset();
            KeepPlaying();
        }
    }

    // specific scene settings
    private void SceneManager_sceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.isLoaded)
        {
            KeepPlaying();
            GameObject.Find("/KinectController/Canvas(For Settings)").GetComponent<Canvas>().worldCamera = Camera.main;
            switch (scene.buildIndex)
            {
                case 0: // idle
                    Hand.EnableHold(false);
                    Hand.EnableBlock(false);
                    ChangeSpriteToPuck(false);
                    Rocket.Instance.ShowRocket(false);
                    break;
                case 1: // start
                    Hand.EnableHold(false);
                    Hand.EnableBlock(true);
                    ChangeSpriteToPuck(false);
                    Rocket.Instance.MoveRocket(new Vector3(0, 0, 0));
                    Rocket.Instance.ScaleRocket(new Vector3(1f, 1f, 1f));
                    Rocket.Instance.ShowRocket(true);
                    Rocket.Instance.EnableAnimator(true);
                    Rocket.Instance.smokeReset();
                    MenuController.Instance.SetBounds(new Vector2(-1100, 1100), new Vector2(-570, 620));
                    break;
                case 2: // won
                    Hand.EnableHold(false);
                    Hand.EnableBlock(false);
                    ChangeSpriteToPuck(false);
                    Rocket.Instance.MoveRocket(new Vector3(-315, -391, -1169));
                    Rocket.Instance.ScaleRocket(new Vector3(1f, 1f, 1f));
                    Rocket.Instance.ShowRocket(false);
                    Rocket.Instance.EnableAnimator(false);
                    Rocket.Instance.smokeReset();
                    MenuController.Instance.SetBounds(new Vector2(-820, 820), new Vector2(-400, 450));
                    break;
                case 3: // mage
                    Hand.EnableHold(false);
                    Hand.EnableBlock(false);
                    ChangeSpriteToPuck(false);
                    Rocket.Instance.MoveRocket(new Vector3(0, 0, 0));
                    Rocket.Instance.ScaleRocket(new Vector3(1f, 1f, 1f));
                    Rocket.Instance.ShowRocket(true);
                    Rocket.Instance.EnableAnimator(false);
                    Rocket.Instance.smokeReset();
                    MenuController.Instance.SetBounds(new Vector2(-810, 830), new Vector2(-400, 465));
                    break;
                case 4: // bil
                    Hand.EnableHold(false);
                    Hand.EnableBlock(false);
                    ChangeSpriteToPuck(true);
                    Rocket.Instance.MoveRocket(new Vector3(-225, -215, -1048));
                    Rocket.Instance.ScaleRocket(new Vector3(rocketScaleBilGame, rocketScaleBilGame, rocketScaleBilGame));
                    Rocket.Instance.ShowRocket(false);
                    Rocket.Instance.EnableAnimator(false);
                    Rocket.Instance.smokeReset();
                    MenuController.Instance.SetBounds(new Vector2(-980, 980), new Vector2(-490, 540));
                    break;
                case 5: // launch speed
                    Rocket.Instance.EnableAnimator(false);
                    Rocket.Instance.ShowRocket(true);
                    StartCoroutine(Rocket.Instance.LaunchSpeed());
                    break;
                case 6: // launch efficiency
                    Rocket.Instance.ShowRocket(true);
                    StartCoroutine(Rocket.Instance.LaunchEff());
                    break;
                case 7: // end screen
                    Rocket.Instance.ResetForMenu();
                    Rocket.Instance.ShowRocket(true);
                    MenuController.Instance.SetBounds(new Vector2(-1330, 860), new Vector2(-500, 680));
                    break;
                default:
                    Rocket.Instance.ShowRocket(false);
                    break;
            }
            Hand.SetBlock(false);

            if (scene.buildIndex != 1)
            {
                comingFromGame = false;
            }

        }
    }

    public void ChangeSpriteToPuck(bool on)
    {
        Hand[] allHands = FindObjectsOfType<Hand>(true);

        foreach (Hand h in allHands)
        {
            h.gameObject.GetComponent<Animator>().SetBool("isPuck", on);
            if (on)
            {
                h.gameObject.GetComponent<CircleCollider2D>().offset = new Vector2(0, 0);
            }
            else
            {
                h.gameObject.GetComponent<CircleCollider2D>().offset = new Vector2(0.2f, -0.75f);
            }
        }

        puckState = on;
    }

    public float getRocketSize()
    {
        return rocketScaleBilGame;
    }

    public void ResetRocketColors()
    {
        Rocket.Instance.ChangeRocketColor(0, bottom);
        Rocket.Instance.ChangeRocketColor(1, mid);
        Rocket.Instance.ChangeRocketColor(2, top);
    }

    public void StartFadeOutSceneChange(int SceneNumber, float duration)
    {
        StartCoroutine(FadeOutProcess(SceneNumber, duration));
    }
    private IEnumerator FadeOutProcess(int SceneNumber, float duration)
    {
        CanvasGroup canvasGroup = FadeCanvasGoup.GetComponent<CanvasGroup>();
        Hand.SetBlock(true);
        // Hand.blockAllHands = true;
        for (float time = 0; time < duration * 2; time += Time.deltaTime)
        {
            var factor = time / duration;
            // [optional] add ease-in and -out
            //factor = Mathf.SmoothStep(0, 1, factor);
            canvasGroup.alpha = Mathf.Lerp(0, 1, factor);
            yield return null;
        }
        SceneManager.LoadScene(SceneNumber);
        for (float time = 0; time < duration * 2; time += Time.deltaTime)
        {
            var factor = time / duration;
            // [optional] add ease-in and -out
            //factor = Mathf.SmoothStep(0, 1, factor);
            canvasGroup.alpha = Mathf.Lerp(1, 0, factor);
            yield return null;
        }
        // Hand.blockAllHands = false;
        Hand.SetBlock(false);
    }

    public void KeepPlaying()
    {
        lastSelect = 0f;
        if (resetBox != null)
        {
            resetBox.SetActive(false);
        }
    }
}
