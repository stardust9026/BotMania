using System.Collections;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Net.NetworkInformation;
using System.Security.Permissions;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;
using static Circuit;

public class BilGameManager : MonoBehaviour
{
    // Start is called before the first frame update

    public static BilGameManager Instance { get; private set; }

    [SerializeField]
    private int pieceSnapCounter;

    [SerializeField]
    private GameObject launchButtonPanel;

    [SerializeField]
    private WonDialogue dialogueController;

    public enum BilGameStates
    {
        LSelect,
        Rocket1,
        Rocket2,
        Rocket3
    }
    public GameObject LSelectObj, Rocket1Obj, Rocket2Obj, Rocket3Obj;
    public BilGameStates currentState;
    private Dictionary<BilGameStates, GameObject> stateToObj = new Dictionary<BilGameStates, GameObject>();

    [SerializeField]
    private GameObject levels;

    [SerializeField]
    private GameObject arrow;

    [SerializeField]
    private int currentRocket;
    [SerializeField]
    private float speed;
    private float rocketSize;
    [SerializeField]
    private Vector3 rocketFallback;
    private Vector3 rocketStartPosition;
    private int previousRocketID;
    private GameObject backButton;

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
        currentRocket = Rocket.Instance.GetCurrentRocketModel();
    }

    private void Start()
    {
        backButton = GameObject.Find("BackButton");
    
        launchButtonPanel.SetActive(false);
        pieceSnapCounter = 0;

        stateToObj[BilGameStates.LSelect] = LSelectObj;
        stateToObj[BilGameStates.Rocket1] = Rocket1Obj;
        stateToObj[BilGameStates.Rocket2] = Rocket2Obj;
        stateToObj[BilGameStates.Rocket3] = Rocket3Obj;

        SwitchBilState(BilGameStates.LSelect);
        GameManager.Instance.ChangeSpriteToPuck(false);
        rocketSize = GameManager.Instance.getRocketSize();
        Rocket.Instance.DestroySmoke();
        for (int i = 0; i < transform.childCount; i++)
        {
            DisplayPrevRocket(i, false);
        }
        rocketStartPosition = Rocket.Instance.GetRocketPosition();
        //rocketFallback = new Vector3(0, 0, 1206f);
    }

    // Update is called once per frame
    void Update()
    {
        if (pieceSnapCounter == 7 && (currentState.Equals(BilGameStates.Rocket2) || currentState.Equals(BilGameStates.Rocket3)))
        {
            Debug.Log("all pieces snapped");
            SoundManager.Instance.PlaySound("LevelComplete");
            StartCoroutine(completeLevel(1f));
            pieceSnapCounter = 8;
            dialogueController.BeatLevelText();
            if (currentState.Equals(BilGameStates.Rocket2))
            {
                previousRocketID = Rocket.Instance.GetCurrentRocketModel();
                currentRocket = 1;
                speed = 2000;
                Rocket.Instance.BilCompleteLvl(currentRocket, speed);
            }
            if (currentState.Equals(BilGameStates.Rocket3))
            {
                previousRocketID = Rocket.Instance.GetCurrentRocketModel();
                currentRocket = 2;
                speed = 3000;
                Rocket.Instance.BilCompleteLvl(currentRocket, speed);
            }
        }
        else if (pieceSnapCounter == 6 && currentState.Equals(BilGameStates.Rocket1))
        {
            SoundManager.Instance.PlaySound("LevelComplete");
            StartCoroutine(completeLevel(1f));
            pieceSnapCounter = 8;
            dialogueController.BeatLevelText();
            previousRocketID = Rocket.Instance.GetCurrentRocketModel();
            currentRocket = 0;
            speed = 1000;
            Rocket.Instance.BilCompleteLvl(currentRocket, speed);
        }
    }

    public int getCounter()
    {
        return pieceSnapCounter;
    }

    public void increaseCounter()
    {
        pieceSnapCounter += 1;
    }

    public void respawnPiece(Vector3 startPosition, GameObject piece, string gameTag)
    {
        piece.transform.position = startPosition;
    }

    public void launchButtonOff()
    {
        if (launchButtonPanel.activeSelf)
        {
            launchButtonPanel.SetActive(false);
        }
    }

    public IEnumerator completeLevel(float duration)
    {
        SerialCommunication.Instance.SetActuator("extend");
        backButton.tag = "Untagged";
        Rocket.Instance.ShowRocket(true);
        Vector3 initialScale = Vector3.zero;
        Vector3 finalScale = new Vector3(rocketSize, rocketSize, rocketSize);

        for (float time = 0; time < duration * 2; time += Time.deltaTime)
        {
            var factor = time / duration;
            // [optional] add ease-in and -out
            //factor = Mathf.SmoothStep(0, 1, factor);
            Rocket.Instance.transform.localScale = Vector3.Lerp(initialScale, finalScale, factor);
            yield return null;
        }
        Rocket.Instance.transform.localScale = finalScale;
        Vector3 rocketCurrentPosition = Rocket.Instance.GetRocketPosition();
        Vector3 rocketEndPosition = rocketStartPosition + new Vector3(350f, 0f, 0f);
        Rocket.Instance.MoveRocketSmoothly(rocketCurrentPosition, rocketEndPosition, 1f);
        foreach (Transform child in levels.transform)
        {
            Destroy(child.gameObject);
        }
        yield return new WaitForSeconds(0.75f);
        DisplayPrevRocket(previousRocketID, true);
        yield return new WaitForSeconds(2.75f);
        MoveBackRocket();
        for (int i = 0; i < transform.childCount; i++)
        {
            DisplayPrevRocket(i, false);
        }
        Rocket.Instance.MoveRocket(rocketStartPosition);
        launchButtonPanel.SetActive(true);
        GameManager.Instance.ChangeSpriteToPuck(false);
    }
    public void SwitchBilState(BilGameStates newState)
    {
        backButton.tag = "Interactable";
        Rocket.Instance.ShowRocket(false);
        foreach (Transform child in levels.transform)
        {
            if (child != null)
            {
                Destroy(child.gameObject);

            }
        }
        //stateToObj[currentState].SetActive(false);

        currentState = newState;
        //stateToObj[currentState].SetActive(true);
        GameObject.Instantiate(stateToObj[currentState], levels.transform);

        if (newState == BilGameStates.LSelect)
        {
            //InitActiveLevel();
            SerialCommunication.Instance.SetActuator("retract");
            pieceSnapCounter = 0;
            dialogueController.NewLevel(WonGameStates.LSelect);

        }

        if (newState == BilGameStates.Rocket1 || newState == BilGameStates.Rocket2 || newState == BilGameStates.Rocket3)
        {
            dialogueController.NewLevel(WonGameStates.L1);
        }

    }

    public void MoveBackRocket()
    {
        Rocket.Instance.MoveRocket(Rocket.Instance.transform.position + rocketFallback);
    }
    public void MoveForwardRocket()
    {
        Rocket.Instance.MoveRocket(Rocket.Instance.transform.position - rocketFallback);
    }

    private void DisplayPrevRocket(int rocketID, bool toggle)
    {
        transform.GetChild(rocketID).gameObject.SetActive(toggle);
        arrow.gameObject.SetActive(toggle);
    }

    public int GetCurrentRocket()
    {
        return currentRocket;
    }

}
