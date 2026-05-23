using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

// using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static CircuitNode;
using static FollowWayPoint;

public class Circuit : MonoBehaviour
{
    public enum WonGameStates
    {
        LSelect,
        L0A,
        L0B,
        L1,
        L2,
        L3,
        L4,
    }
    public GameObject LSelectObj, L0AObj, L0BObj, L1Obj, L2Obj, L3Obj, L4Obj;
    public WonGameStates currentState;
    private Dictionary<WonGameStates, GameObject> stateToObj = new Dictionary<WonGameStates, GameObject>();
    public static Circuit Instance { get; private set; }

    [SerializeField]
    private float overTime;

    public Dictionary<string, CircuitNode> idToNode = new Dictionary<string, CircuitNode>();
    public WonDialogue dialogueController;
    public GameObject lineCreatorPrefab;
    Dictionary<String, GameObject> lineRenderers = new Dictionary<String, GameObject>();
    NodeSelect selectedFirst;
    List<List<String>> allPaths = new List<List<String>>();
    public GameObject shortCircuitSprite;
    public GameObject buttonsCompleteLvl;
    public GameObject letsStartButton;
    public GameObject backButton;

    public class PathAndVFXtracker
    {
        public int pathIndex;
        public int currentWP;
        public GameObject electricityVFX;
    }

    public List<PathAndVFXtracker> pathAndVFXtrackers = new List<PathAndVFXtracker>();
    public List<Coroutine> electricityVFXCoroutines = new List<Coroutine>();
    public List<GameObject> electricityVFXPrefabs = new List<GameObject>();

    private List<GameObject> extraVFXPrefabs = new List<GameObject>();

    [SerializeField]
    private GameObject electricityVFXPrefab;

    [SerializeField]
    private GameObject extraVFXPrefab;

    [SerializeField]
    private Transform spawnPoint;
    private Animator batteryAnimator;
    [SerializeField] List<SwitchState> lvlSelectButtons;

    [Header("Properties:")]
    public float speed = 10.0f;
    public float rotSpeed = 1.0f;
    private int connectionCount;
    private bool maxConnections = false;


    private int electricity;
    private bool shortCircuit;
    private bool resistorFound;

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

    void Start()
    {
        backButton = GameObject.Find("BackButton");

        // init dictionary
        stateToObj[WonGameStates.LSelect] = LSelectObj;
        stateToObj[WonGameStates.L0A] = L0AObj;
        stateToObj[WonGameStates.L0B] = L0BObj;
        stateToObj[WonGameStates.L1] = L1Obj;
        stateToObj[WonGameStates.L2] = L2Obj;
        stateToObj[WonGameStates.L3] = L3Obj;
        stateToObj[WonGameStates.L4] = L4Obj;

        InitActiveLevel();
    }


    void InitActiveLevel()
    {
        // reset electricity
        // foreach (List<String> path in allPaths)
        // {
        //     foreach (String id in path)
        //     {
        //         idToNode[id].Reset();
        //     }
        // }

        idToNode.Clear();
        allPaths.Clear();

        // init node dictionary
        CircuitNode[] foundElems = FindObjectsOfType<CircuitNode>(false);
        for (int i = 0; i < foundElems.Length; i++)
        {
            idToNode.Add(foundElems[i].id, foundElems[i]);
        }

        // clear any previous connections
        foreach (CircuitNode elem in foundElems)
        {
            elem.Reset();
            elem.connectedTo.Clear();
            foreach (String s in elem.connectedToInit)
            {
                elem.connectedTo.Add(s);
            }
        }

        Transform battery = stateToObj[currentState].transform.Find("Battery");
        if (battery != null)
        {
            batteryAnimator = battery.GetChild(0).GetComponent<Animator>();

        }

        RunPower();
    }

    public void SelectNode(NodeSelect n)
    {
        if (selectedFirst == null)
        {
            selectedFirst = n;
        }
        else
        {
            GameManager.Instance.KeepPlaying();
            Node node1 = selectedFirst.GetComponent<Node>();
            Node node2 = n.GetComponent<Node>();

            if (node2.id == node1.id)
            {
                return;
            }


            SoundManager.Instance.PlaySound("Connected_Disconnected");

            if (node1.CheckConnection(node2.id)) // connected, need to disconnect
            {
                connectionCount -= 1;
                if (maxConnections && connectionCount < 7) // allow connections again
                {
                    maxConnections = false;
                    dialogueController.MaxConnectionsText(false);
                }

                // delete line
                if (lineRenderers.ContainsKey(node1.id + "_" + node2.id))
                {
                    Destroy(lineRenderers[node1.id + "_" + node2.id]);
                }
                if (lineRenderers.ContainsKey(node2.id + "_" + node1.id))
                {
                    Destroy(lineRenderers[node2.id + "_" + node1.id]);
                }

                // Debug.Log("allLines: " + String.Join(", ", lineRenderers.Keys) + "! " + node1.id + "_" + node2.id);

                // update connections
                node1.DeleteConnection(node2.id);
                node2.DeleteConnection(node1.id);

                RunPower();
            }
            else if (!maxConnections) // disconnected, need to connect
            {
                connectionCount += 1;
                if (connectionCount >= 7)
                {
                    maxConnections = true;
                    dialogueController.MaxConnectionsText(true);
                }

                // draw line between selectedFirst and n
                InitLine(node1, node2);

                // update connections
                node1.AddConnection(node2.id);
                node2.AddConnection(node1.id);

                RunPower();
            }

            // reset selections
            StartCoroutine(n.handSelecting.ResetHand(n, 0.7f));
            StartCoroutine(selectedFirst.handSelecting.ResetHand(selectedFirst, 0.7f));
        }
    }

    public void DeselectNodes()
    {
        selectedFirst = null;
    }

    // runs power through valid paths from power+ ("START") to power- ("END")
    void RunPower()
    {
        // reset
        shortCircuitSprite.SetActive(false);
        foreach (List<String> path in allPaths)
        {
            foreach (String id in path)
            {
                idToNode[id].Reset();
            }
        }
        allPaths.Clear();

        HashSet<String> visited = new HashSet<String>();
        List<String> currPath = new List<String> { "START" };

        RunPowerUtil("START", visited, currPath);
        DebugPath(allPaths);

        electricity = 100;
        shortCircuit = true;
        resistorFound = false;
        if (allPaths.Count <= 0)
        {
            shortCircuit = false;
        }
        else // check short circuit
        {
            Action func = delegate
            {
                foreach (List<String> path in allPaths)
                {
                    shortCircuit = true;
                    foreach (String id in path)
                    {
                        CircuitNode node = idToNode[id];
                        if (shortCircuit && (node.Type == NodeType.Load || node.Type == NodeType.Resistor))
                        {
                            shortCircuit = false;
                        }
                        if (!resistorFound && node.Type == NodeType.Resistor)
                        {
                            resistorFound = true;
                            electricity = 70;
                        }
                    }
                    if (shortCircuit)
                    {
                        return;
                    }
                }
            };
            func();
        }

        if (shortCircuit)
        {
            // Debug.Log("short circuit");
            shortCircuitSprite.SetActive(true);
            dialogueController.ShortCircuitText(true);
            batteryAnimator.SetBool("isShaking", true);
        }
        else if (batteryAnimator != null)
        {
            batteryAnimator.SetBool("isShaking", false);
        }
        RunElectricity();
        if (allPaths.Count > 0) // need to cycle through paths once more to actually power them
        {

            foreach (List<String> path in allPaths)
            {
                if (!shortCircuit)
                {
                    foreach (String id in path)
                    {
                        idToNode[id].SendPower(electricity);
                    }
                }
            }
        }
        bool levelCompleted = false;
        switch (currentState) // COMPLETING LEVEL!
        {
            case WonGameStates.L0A:
                if (idToNode["Bulb"].electricity > 0)
                {
                    levelCompleted = true;
                    NodeSelect[] nodes = FindObjectsOfType<NodeSelect>(false);
                    foreach (NodeSelect node in nodes)
                    {
                        node.gameObject.tag = "Untagged";
                    }
                    dialogueController.BeatLevelText();
                    SoundManager.Instance.PlaySound("LevelComplete");
                    GameObject skip = stateToObj[currentState].transform.Find("SkipTutButton").gameObject;
                    skip.tag = "Untagged";
                    SpriteRenderer skipSprite = skip.transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>();
                    skipSprite.color = new Color32(111, 111, 111, 255);
                    stateToObj[currentState].transform.Find("TutorialHands").gameObject.SetActive(false);
                    StartCoroutine(CompleteLevelTut(false));
                }
                break;
            case WonGameStates.L0B:
                if (idToNode["Motor"].electricity > 0)
                {
                    levelCompleted = true;
                    NodeSelect[] nodes = FindObjectsOfType<NodeSelect>(false);
                    foreach (NodeSelect node in nodes)
                    {
                        node.gameObject.tag = "Untagged";
                    }
                    dialogueController.BeatLevelText();
                    SoundManager.Instance.PlaySound("LevelComplete");
                    stateToObj[currentState].transform.Find("TutorialHands").gameObject.SetActive(false);
                    StartCoroutine(CompleteLevelTut(true));
                }
                break;
            case WonGameStates.L1:
                if (idToNode["Motor"].electricity > 0 && idToNode["BulbR"].electricity > 0)
                {
                    levelCompleted = true;
                    BeatLevel();
                    StartCoroutine(Rocket.Instance.WonCompleteLvl(0));
                }
                break;
            case WonGameStates.L2:
                if (idToNode["Bulb"].electricity > 0 && idToNode["Motor"].electricity > 0)
                {
                    levelCompleted = true;
                    BeatLevel();
                    StartCoroutine(Rocket.Instance.WonCompleteLvl(1));
                }
                break;
            case WonGameStates.L3:
                if (idToNode["Bulb"].electricity > 0 && idToNode["Bulb"].electricity < 100 && idToNode["Motor"].electricity > 0)
                {
                    levelCompleted = true;
                    BeatLevel();
                    StartCoroutine(Rocket.Instance.WonCompleteLvl(2));
                }
                break;
            case WonGameStates.L4:
                if (idToNode["BulbL"].electricity > 0 && idToNode["BulbR"].electricity > 0 && idToNode["Motor"].electricity > 0
                    && idToNode["BulbL"].electricity < 100 && idToNode["BulbR"].electricity < 100 && idToNode["Motor"].electricity < 100)
                {
                    levelCompleted = true;
                    BeatLevel();
                    StartCoroutine(Rocket.Instance.WonCompleteLvl(3));
                }
                break;
        }

        if (!levelCompleted && !shortCircuit && dialogueController.shortCircuitTxtActive)
        {
            dialogueController.ShortCircuitText(false);
        }
    }

    private void RunElectricity()
    {

        foreach (Coroutine electricityVFXCoroutine in electricityVFXCoroutines)
        {
            if (electricityVFXCoroutine != null)
            {
                StopCoroutine(electricityVFXCoroutine);
            }
        }
        ClearVFX();
        if (allPaths.Count > 0) // need to cycle through paths once more to actually power them
        {

            foreach (List<String> path in allPaths)
            {
                //counter++;
                connectCircuit(allPaths.IndexOf(path));
                Debug.Log(allPaths.Count);
            }
        }
    }

    private IEnumerator CompleteLevel()
    {
        yield return new WaitForSeconds(6f);
        buttonsCompleteLvl.SetActive(true);
        Rocket.Instance.ShowRocket(true);
    }

    private IEnumerator CompleteLevelTut(bool isFinal)
    {
        yield return new WaitForSeconds(6f);
        if (isFinal)
        {
            stateToObj[currentState].transform.Find("NextLvlButton").gameObject.SetActive(true);
        }
        else
        {
            SwitchState(WonGameStates.L0B);
        }
    }

    // recursive helper for FindAllPaths
    private void RunPowerUtil(String curr, HashSet<String> visited, List<String> currPath)
    {
        if (curr == "END") // path complete
        {
            bool checkAlternate = false;
            // check if it shares point with previous path
            for (int i = 0; i < allPaths.Count; i++)
            {

                List<String> l = allPaths[i];
                foreach (String currNode in currPath)
                {
                    // if different sub paths to same node
                    if (l.Contains(currNode))
                    {

                        String start = FindSubsetStart(currPath, l, currNode);
                        List<String> currSubset = currPath.GetRange(currPath.IndexOf(start), currPath.IndexOf(currNode) - currPath.IndexOf(start) + 1);
                        List<String> otherSubset = l.GetRange(l.IndexOf(start), l.IndexOf(currNode) - l.IndexOf(start) + 1);

                        if (!ComparePaths(currSubset, otherSubset))
                        {
                            // Debug.Log("!" + String.Join(", ", currSubset) + " | " + String.Join(", ", otherSubset) + " = " + GetPathResistance(currSubset) + ", " + GetPathResistance(otherSubset));
                            int currResistance = GetPathResistance(currSubset);
                            int otherResistance = GetPathResistance(otherSubset);

                            if (otherResistance != 0 && currResistance == 0)
                            {
                                allPaths.Remove(l);
                            }
                            else if (otherResistance == 0 && currResistance != 0)
                            {
                                checkAlternate = true;
                            }

                            // if (otherResistance == 0)
                            // {
                            //     if (currResistance == 0)
                            //     {

                            //         allPaths.Add(currPath.ConvertAll(new Converter<string, string>(x => x)));
                            //     }
                            //     return;
                            // }
                            // else
                            // {
                            //     if (currResistance == 0)
                            //     {
                            //         // Debug.Log(String.Join(", ", l));
                            //         allPaths.Remove(l);
                            //     }
                            // }
                        }
                    }
                }
            }
            if (!checkAlternate)
            {
                allPaths.Add(currPath.ConvertAll(new Converter<string, string>(x => x)));
            }
            return;
        }

        visited.Add(curr);

        foreach (String next in idToNode[curr].connectedTo)
        {
            if (!visited.Contains(next))
            {
                currPath.Add(next);
                RunPowerUtil(next, visited, currPath);
                currPath.Remove(next);
            }
        }
        visited.Remove(curr);
    }

    String FindSubsetStart(List<String> path1, List<String> path2, String subsetEnd)
    {
        if (subsetEnd == "START")
        {
            return subsetEnd;
        }
        int indexOfEnd = path2.IndexOf(subsetEnd);
        for (int i = path1.IndexOf(subsetEnd) - 1; i >= 0; i--)
        {
            String start = path1[i];
            if (path2.Contains(start) && path2.IndexOf(start) <= indexOfEnd)
            {
                return start;
            }
        }
        return subsetEnd;
    }

    // returns true if paths are the same, false otherwise
    bool ComparePaths(List<String> path1, List<String> path2)
    {
        if (path1.Count != path2.Count)
        {
            return false;
        }

        for (int i = 0; i < path1.Count; i++)
        {
            if (path1[i] != path2[i])
            {
                return false;
            }
        }
        return true;
    }

    int GetPathResistance(List<String> path)
    {
        int resistance = 0;
        foreach (String node in path)
        {
            if (idToNode[node].Type == NodeType.Resistor)
            {
                resistance += 50;
            }
            else if (idToNode[node].Type == NodeType.Load)
            {
                resistance += 1;
            }
        }
        return resistance;
    }

    // help debug by printing out paths that RunPower returns
    private void DebugPath(List<List<String>> paths)
    {
        String s = "AllPaths: ";
        foreach (List<String> l in paths)
        {
            s += "[";
            s += string.Join(", ", l);
            s += "], ";
        }
        Debug.Log(s);
    }

    public void connectCircuit(int pathIndex)
    {
        //if (pathAndVFXtrackers.Count == 0)
        //{
        //    pathAndVFXtrackers.Add(new PathAndVFXtracker { pathIndex = 0, electricityVFX = Instantiate(electricityVFXPrefab,spawnPoint.position,spawnPoint.rotation)});
        //}
        //else
        pathAndVFXtrackers.Add(new PathAndVFXtracker { pathIndex = pathIndex, currentWP = 0, electricityVFX = Instantiate(electricityVFXPrefab, idToNode[allPaths[pathIndex][0]].gameObject.transform.position, idToNode[allPaths[pathIndex][0]].gameObject.transform.rotation) });
        electricityVFXPrefabs.Add(pathAndVFXtrackers[pathAndVFXtrackers.Count - 1].electricityVFX);
        traverse(pathAndVFXtrackers[pathAndVFXtrackers.Count - 1], Time.deltaTime);
        //}
        //connected = true;
    }

    public void traverse(PathAndVFXtracker pathAndVFXtrackerObject, float deltaTime)
    {

        if (pathAndVFXtrackerObject != null)
        {
            electricityVFXCoroutines.Add(StartCoroutine(MoveVFX(pathAndVFXtrackerObject)));
        }
        //pathAndVFXtrackerObject.electricityVFX.transform.rotation = Quaternion.Slerp(pathAndVFXtrackerObject.electricityVFX.transform.rotation, lookatWP, rotSpeed * Time.deltaTime);
        ////this.transform.LookAt(waypoints[currentWP].transform.position);
        //pathAndVFXtrackerObject.electricityVFX.transform.Translate(0f, 0f, speed * Time.deltaTime);
    }


    IEnumerator MoveVFX(PathAndVFXtracker pathAndVFXtrackerObject)
    {
        float startTime = Time.time;
        float timeSinceExtraVFX = 0;
        //while (Time.time < startTime + overTime)
        while (true)
        {
            if (idToNode[allPaths[pathAndVFXtrackerObject.pathIndex][pathAndVFXtrackerObject.currentWP]] != null)
            {
                if (Vector2.Distance(pathAndVFXtrackerObject.electricityVFX.transform.position, idToNode[allPaths[pathAndVFXtrackerObject.pathIndex][pathAndVFXtrackerObject.currentWP]].transform.position) < 3)
                {
                    pathAndVFXtrackerObject.currentWP++;
                    // Debug.Log(pathAndVFXtrackerObject.electricityVFX.GetInstanceID() + " : " + pathAndVFXtrackerObject.currentWP);
                }

                if (pathAndVFXtrackerObject.currentWP >= allPaths[pathAndVFXtrackerObject.pathIndex].Count)
                {
                    Debug.Log("is it coming here???");
                    pathAndVFXtrackerObject.currentWP = 0;
                    Destroy(pathAndVFXtrackerObject.electricityVFX);
                    yield return new WaitForSeconds(2f);
                    ClearVFX();
                    yield return new WaitForSeconds(4f);
                    RunElectricity();
                    pathAndVFXtrackers.Remove(pathAndVFXtrackerObject);
                    StopCoroutine(MoveVFX(pathAndVFXtrackerObject));
                    yield return null;
                    break;
                }
                //transform.position = Vector3.Lerp(source, target, (Time.time - startTime) / overTime);
                Quaternion lookatWP = Quaternion.LookRotation(idToNode[allPaths[pathAndVFXtrackerObject.pathIndex][pathAndVFXtrackerObject.currentWP]].transform.position - pathAndVFXtrackerObject.electricityVFX.transform.position);

                pathAndVFXtrackerObject.electricityVFX.transform.rotation = Quaternion.Slerp(pathAndVFXtrackerObject.electricityVFX.transform.rotation, lookatWP, rotSpeed * (Time.time - startTime) / overTime);
                //this.transform.LookAt(waypoints[currentWP].transform.position);
                //pathAndVFXtrackerObject.electricityVFX.transform.Translate(0f, 0f, speed * (Time.time - startTime) / overTime,Space.Self);
                //pathAndVFXtrackerObject.electricityVFX.transform.Translate(0f, 0f, speed);
                pathAndVFXtrackerObject.electricityVFX.transform.position = Vector3.MoveTowards(pathAndVFXtrackerObject.electricityVFX.transform.position, idToNode[allPaths[pathAndVFXtrackerObject.pathIndex][pathAndVFXtrackerObject.currentWP]].transform.position, speed * Time.fixedDeltaTime);
                if (allPaths.Count <= 3)
                {
                    if (timeSinceExtraVFX > 0.01f)
                    {
                        StartCoroutine(spawnExtraVFX(pathAndVFXtrackerObject.electricityVFX.transform.position, pathAndVFXtrackerObject.electricityVFX.transform.rotation));
                        timeSinceExtraVFX = 0;
                    }
                    timeSinceExtraVFX += Time.deltaTime;
                }
                yield return null;
            }
            yield return null;
        }
        //transform.position = target;
    }

    private void BeatLevel()
    {
        Debug.Log("beat level called");
        NodeSelect[] nodes = FindObjectsOfType<NodeSelect>(false);
        foreach (NodeSelect node in nodes)
        {
            node.gameObject.tag = "Untagged";
        }
        backButton.tag = "Untagged";
        Transform hint = stateToObj[currentState].transform.Find("HintButton");
        if (hint != null)
        {
            hint.gameObject.tag = "Untagged";
        }
        dialogueController.BeatLevelText();
        SoundManager.Instance.PlaySound("LevelComplete");
        StartCoroutine("CompleteLevel");
    }

    public void SwitchState(WonGameStates newState)
    {
        connectionCount = 0;
        selectedFirst = null;
        LineRenderer[] foundElems = FindObjectsOfType<LineRenderer>(false);
        foreach (LineRenderer line in foundElems)
        {
            Destroy(line.gameObject);
        }
        stateToObj[currentState].SetActive(false);
        currentState = newState;
        stateToObj[currentState].SetActive(true);
        ClearVFX();
        shortCircuitSprite.SetActive(false);

        dialogueController.NewLevel(newState);

        NodeSelect[] newNodes = FindObjectsOfType<NodeSelect>(false);
        Debug.Log("switch state called 2");
        foreach (NodeSelect node in newNodes)
        {
            node.gameObject.tag = "Interactable";
        }
        Transform hint = stateToObj[currentState].transform.Find("HintButton");
        if (hint != null)
        {
            hint.gameObject.tag = "Interactable";
        }

        backButton.tag = "Interactable";
        ResetPaths();
        if (newState != WonGameStates.LSelect)
        {
            InitActiveLevel();
        }
        else
        {
            // load in past completion data, if any
            for (int i = 0; i < Rocket.Instance.wonLvlsComplete.Length; i++)
            {
                if (Rocket.Instance.wonLvlsComplete[i])
                {
                    lvlSelectButtons[i].SpriteComplete(true);
                }
            }
        }

        // init pre-existing lines - TODO try to rework this so its less hard coded
        switch (newState)
        {
            case WonGameStates.L0B:
                InitLine(idToNode["NodeA"].GetComponent<Node>(), idToNode["NodeB"].GetComponent<Node>());
                connectionCount = 1;
                break;
            case WonGameStates.L1:
                InitLine(idToNode["NodeA"].GetComponent<Node>(), idToNode["NodeB"].GetComponent<Node>());
                connectionCount = 1;
                break;
            case WonGameStates.L3:
                InitLine(idToNode["NodeA"].GetComponent<Node>(), idToNode["NodeB"].GetComponent<Node>());
                InitLine(idToNode["NodeD"].GetComponent<Node>(), idToNode["NodeF"].GetComponent<Node>());
                connectionCount = 2;
                break;
            case WonGameStates.L4:
                InitLine(idToNode["NodeA"].GetComponent<Node>(), idToNode["NodeB"].GetComponent<Node>());
                InitLine(idToNode["NodeD"].GetComponent<Node>(), idToNode["NodeE"].GetComponent<Node>());
                connectionCount = 2;
                break;
        }
    }

    IEnumerator spawnExtraVFX(Vector3 position, Quaternion rotation)
    {
        extraVFXPrefabs.Add(GameObject.Instantiate(extraVFXPrefab, position, rotation));
        yield return null;
    }

    void InitLine(Node node1, Node node2)
    {
        GameObject lineRendObj = Instantiate(lineCreatorPrefab, stateToObj[currentState].transform);
        LineRenderer lineRend = lineRendObj.GetComponent<LineRenderer>();
        lineRend.SetPosition(0, new Vector3(node1.gameObject.transform.position.x, node1.gameObject.transform.position.y, 1f));
        lineRend.SetPosition(1, new Vector3(node2.gameObject.transform.position.x, node2.gameObject.transform.position.y, 1f));
        lineRenderers[node1.id + "_" + node2.id] = lineRendObj;
    }

    public void setSpeed(float speedValue)
    {
        speed = speedValue;
    }

    private void ResetPaths()
    {
        allPaths.Clear();
    }

    private void ClearVFX()
    {
        foreach (GameObject electicityVFXPrefabInst in electricityVFXPrefabs)
        {
            Destroy(electicityVFXPrefabInst);
        }
        foreach (GameObject extraVFX in extraVFXPrefabs)
        {
            Destroy(extraVFX);
        }
    }
}
