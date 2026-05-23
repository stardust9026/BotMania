using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.Splines;
using UnityEngine.UI;
using UnityEngine.VFX;

public class Rocket : MonoBehaviour
{
    public float power = 0;
    public float speed = 300;
    public int efficiency = 0;
    private GameObject rocketModel;
    private Vector3 currSpeed = Vector3.zero;
    public static Rocket Instance;
    private float launchSpeed = 500f;
    private Vector3 startSpeedPos = new Vector3(-1350, -683, 0);
    private Vector3 startSpeedRot = new Vector3(0, 0, -56.25f);
    private Vector3 startSpeedScale = new Vector3(0.4f, 0.4f, 0.4f);
    private SplineAnimate splineAnim;
    private GameObject smoke;
    private float smokeRate;
    private float smokeArea;
    private Animator anim;

    // won stuff
    [SerializeField] List<Material> rocketLightMats = new List<Material>();
    public bool[] wonLvlsComplete = new bool[4];

    [SerializeField]
    private GameObject vfxParent;

    [SerializeField]
    private GameObject smokePrefab;

    //mage stuff
    public Material bottomMat;
    public Material middleMat;
    public Material topMat;
    public int currentRocketModel;

    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);

        if (Instance != null & Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        splineAnim = GetComponent<SplineAnimate>();
        rocketModel = transform.GetChild(3).gameObject;
        smokeArea = 3.5f;
        smokeRate = 50;
        anim = GetComponent<Animator>();

        rocketLightMats[0].DisableKeyword("_EMISSION");
        rocketLightMats[4].DisableKeyword("_EMISSION");
        rocketLightMats[8].DisableKeyword("_EMISSION");
        rocketLightMats[1].DisableKeyword("_EMISSION");
        rocketLightMats[5].DisableKeyword("_EMISSION");
        rocketLightMats[9].DisableKeyword("_EMISSION");
        rocketLightMats[2].DisableKeyword("_EMISSION");
        rocketLightMats[6].DisableKeyword("_EMISSION");
        rocketLightMats[10].DisableKeyword("_EMISSION");
        rocketLightMats[3].DisableKeyword("_EMISSION");
        rocketLightMats[7].DisableKeyword("_EMISSION");
        rocketLightMats[11].DisableKeyword("_EMISSION");
        ResetRocketModel();
        ShowRocket(false);
    }

    public void ShowRocket(bool on)
    {
        if (rocketModel != null)
        {
            rocketModel.SetActive(on);
        }
    }

    public void MoveRocket(Vector3 newPos)
    {
        transform.position = newPos;
    }
    public void ScaleRocket(Vector3 newScale)
    {
        transform.localScale = newScale;
    }

    public IEnumerator LaunchPower()
    {
        float size = Mathf.Lerp(0.0002f, 0.0005f, power / 10);
        EnableFlame(true).localScale = new Vector3(size, size, size);

        float powerScore = 0;
        // GameObject scoreUI = GameObject.FindGameObjectWithTag("ScoreUI");
        Debug.Log(power);
        //StartCoroutine(ScoreUpdater(powerScore, ((int)power),scoreUI,0));
        while (transform.position.y < 1110) // while onscreen
        {
            currSpeed += launchSpeed * Vector3.up * Time.deltaTime;
            transform.Translate(currSpeed * Time.deltaTime);
            float y = 1110 - transform.position.y;
            if (y > 0)
            {
                float stepAmount = transform.position.y * 5 / Mathf.Pow(y, 1.5f);
                powerScore = Mathf.Lerp(powerScore, power * 30f + 300f, stepAmount);
            }
            // Debug.Log(scoreUI.gameObject.name);
            powerScore = ((int)powerScore);
            // scoreUI.GetComponent<TextMeshProUGUI>().SetText(powerScore.ToString());
            yield return null;
        }
        //yield return new WaitForSeconds(1);
        ShowRocket(false);
        currSpeed = Vector3.zero * 50;
        GameManager.Instance.StartFadeOutSceneChange(5, 0.5f);
        //SceneManager.LoadScene(5); // to launch scene                         
    }

    public IEnumerator LaunchSpeed()
    {
        yield return new WaitForSeconds(0.05f);
        StartSmoke();
        float speedScore = 0;
        // GameObject scoreUI = GameObject.FindGameObjectWithTag("ScoreUI");
        //StartCoroutine(ScoreUpdater(speedScore, ((int)speed), scoreUI, 1));
        transform.SetPositionAndRotation(startSpeedPos, Quaternion.Euler(startSpeedRot));
        transform.localScale = startSpeedScale;
        SoundManager.Instance.PlaySound("RocketLaunch");

        while (transform.position.y < 925) // while onscreen
        {
            currSpeed += speed * Vector3.up * Time.deltaTime;
            transform.Translate(currSpeed * Time.deltaTime);
            //float y = 925 - transform.position.y;
            //if (y > 0)
            //{
            //    float stepAmount = transform.position.y * 5 / Mathf.Pow(y, 1.5f);
            //    speedScore = Mathf.Lerp(speedScore, speed, stepAmount);
            //}
            //Debug.Log(scoreUI.gameObject.name);
            //speedScore = ((int)speedScore);
            //scoreUI.GetComponent<TextMeshProUGUI>().SetText(speedScore.ToString());
            yield return null;
        }
        currSpeed = Vector3.zero;
        GameManager.Instance.StartFadeOutSceneChange(6, 0.5f);
        //SceneManager.LoadScene(6);
    }

    public IEnumerator LaunchEff()
    {
        yield return new WaitForSeconds(0.05f);
        StartSmoke();
        splineAnim.Container = GameObject.Find("Spline").GetComponent<SplineContainer>();
        splineAnim.Play();
        //yield return new WaitForSeconds(3.5f * efficiency);
        float duration = 1.75f * efficiency + 3f;
        float efficiencyScore = 0;
        Debug.Log(efficiency);
        yield return new WaitForSeconds(duration);
        GameManager.Instance.StartFadeOutSceneChange(7, 0.5f);
        // GameObject scoreUI = GameObject.FindGameObjectWithTag("ScoreUI");
        // StartCoroutine(ScoreUpdater(efficiencyScore, 200f, scoreUI, duration));
        //SceneManager.LoadScene(7);
    }

    public void ResetForMenu()
    {
        transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(Vector3.zero));
        transform.localScale = new Vector3(1, 1, 1);
        EnableFlame(false);
    }

    public void BilCompleteLvl(int lvl, float speed)
    {
        SetModel(lvl);
        SetSpeed(speed);
    }
    public IEnumerator WonCompleteLvl(int lvl)
    {
        if (!wonLvlsComplete[lvl])
        {
            wonLvlsComplete[lvl] = true;

            // recalculate power
            power = 0;
            for (int i = 0; i < wonLvlsComplete.Length; i++)
            {
                if (wonLvlsComplete[i])
                {
                    power += i + 1;
                }
            }

            // turn on light on rocket
            yield return new WaitForSeconds(7f);
            switch (lvl)
            {
                case 0:
                    rocketLightMats[0].EnableKeyword("_EMISSION");
                    rocketLightMats[4].EnableKeyword("_EMISSION");
                    rocketLightMats[8].EnableKeyword("_EMISSION");
                    SerialCommunication.Instance.SetLED(1f, 1f, 1f, 0);
                    smokeRate = 30;
                    break;
                case 1:
                    rocketLightMats[1].EnableKeyword("_EMISSION");
                    rocketLightMats[5].EnableKeyword("_EMISSION");
                    rocketLightMats[9].EnableKeyword("_EMISSION");
                    SerialCommunication.Instance.SetLED(1f, 1f, 1f, 1);
                    smokeRate = 80;
                    break;
                case 2:
                    rocketLightMats[2].EnableKeyword("_EMISSION");
                    rocketLightMats[6].EnableKeyword("_EMISSION");
                    rocketLightMats[10].EnableKeyword("_EMISSION");
                    SerialCommunication.Instance.SetLED(1f, 1f, 1f, 2);
                    smokeRate = 150;
                    break;
                case 3:
                    rocketLightMats[3].EnableKeyword("_EMISSION");
                    rocketLightMats[7].EnableKeyword("_EMISSION");
                    rocketLightMats[11].EnableKeyword("_EMISSION");
                    SerialCommunication.Instance.SetLED(1f, 1f, 1f, 3);
                    smokeRate = 400;
                    break;
            }
        }
    }

    public void SetEfficiency(int e)
    {
        efficiency = e;
    }

    public void SetSpeed(float s)
    {
        speed = s;
    }

    public void SetModel(int i) // i = 0 for base rocket, 1 for middle rocket, 2 for hardest rocket
    {
        rocketModel.SetActive(false);
        rocketModel = transform.GetChild(i).gameObject;
        currentRocketModel = i;
        if (i == 0 || i == 1)
        {
            smokeArea = 3.5f;
        }
        if (i == 2)
        {
            smokeArea = 2.6f;
        }
        rocketModel.SetActive(true);
    }

    void OnApplicationQuit()
    {
        foreach (Material light in rocketLightMats)
        {
            light.EnableKeyword("_EMISSION");
        }
        GameManager.Instance.ResetRocketColors();
    }

    public void Reset() // called from game manager after 5 min
    {
        // START
        GameManager.Instance.gameStarted = false;
        if (SceneManager.GetActiveScene().buildIndex == 0) // if in start screen
        {
            StartGame startGame = GameObject.Find("/Canvas/StartButton").GetComponent<StartGame>();
            startGame.TriggerStart(false);
        }

        // WON
        power = 0;
        smokeReset();
        for (int i = 0; i < wonLvlsComplete.Length; i++) // reset power
        {
            wonLvlsComplete[i] = false;
        }
        foreach (Material light in rocketLightMats) // reset lights
        {
            light.DisableKeyword("_EMISSION");
        }

        // MAGE
        efficiency = 0;
        GameManager.Instance.ResetRocketColors();

        // BIL
        speed = 300;
        SetModel(3);

        //Rocket
        SerialCommunication.Instance.ResetArduino();
    }

    public void ResetRocketModel()
    {
        SetModel(3);
    }

    public void StartSmoke()
    {
        if (smoke == null)
        {
            smoke = GameObject.Instantiate(smokePrefab, vfxParent.transform);
            smokeRate = 50;
            smoke.GetComponent<VisualEffect>().SetFloat("Rate", smokeRate);
            smoke.GetComponent<VisualEffect>().SetFloat("SmokeArea", smokeArea);
        }
    }

    public void smokeReset()
    {
        DestroySmoke();
        smokeRate = 50;
        smokeArea = 3.5f;
    }

    public void DestroySmoke()
    {
        Destroy(smoke);
    }

    public void Shake(bool on)
    {
        anim.SetBool("isShaking", on);
    }

    public void EnableAnimator(bool on)
    {
        anim.enabled = on;
    }
    private IEnumerator ScoreUpdater(float displayScore, float score, GameObject scoreUI, float duration)
    {
        float time = 0;
        while(time < duration)
        {
            float t = duration - time;
            float stepAmount = time * 5/Mathf.Pow(t,1.5f);
            displayScore = Mathf.Lerp(displayScore, score, stepAmount);
            displayScore = (int)displayScore;
            scoreUI.GetComponent<TextMeshProUGUI>().SetText(displayScore.ToString());
            time += Time.deltaTime * 5;
            yield return null;
        }

    }

    public void ChangeRocketColor(int part, Color col) // "part" is 0 for bottom, 1 for mid, 2, for top
    {
        Material mat = bottomMat;
        switch (part)
        {
            case 0:
                mat = bottomMat;
                break;
            case 1:
                mat = middleMat;
                break;
            case 2:
                mat = topMat;
                break;
        }

        mat.SetColor("_Color", col);

    }

    public Vector3 GetRocketPosition()
    {
        return transform.position;
    }
    public void MoveRocketSmoothly(Vector3 startPosition, Vector3 endPosition, float duration)
    {
        StartCoroutine(MoveRocketSmoothlyCoroutine(startPosition, endPosition, duration));
    }

    private IEnumerator MoveRocketSmoothlyCoroutine(Vector3 startPosition, Vector3 endPosition, float duration)
    {
        for (float time = 0; time < duration * 2; time += Time.deltaTime)
        {
            var factor = time / duration;
            // [optional] add ease-in and -out
            //factor = Mathf.SmoothStep(0, 1, factor);
            Rocket.Instance.transform.position = Vector3.Lerp(startPosition, endPosition, factor);
            yield return null;
        }
    }
    
    public int GetCurrentRocketModel()
    {
        return currentRocketModel;
    }

    // returns flame transform
    public Transform EnableFlame(bool on)
    {
        Transform flame = rocketModel.transform.GetChild(0);
        flame.gameObject.SetActive(on);
        return flame;
    }


}
