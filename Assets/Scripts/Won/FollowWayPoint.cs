using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class FollowWayPoint : MonoBehaviour
{
    [SerializeField]
    private GameObject electricityVFXPrefab;
    [SerializeField]
    private Transform spawnPoint;
    [System.Serializable]
    public class Paths
    {
        public GameObject path;
        //[NonSerialized]
        public List<GameObject> wayp;
    }
    [Header("Add paths here:")]
    public List<Paths> paths;
    private bool connected = true;
    private int currentPath = 1;
    //int currentWP = 0;

    [Header("Properties:")]
    public float speed = 10.0f;
    public float rotSpeed = 1.0f;
    // Start is called before the first frame update

    public class PathAndVFXtracker
    {
        public int pathIndex;
        public int currentWP;
        public GameObject electricityVFX;
    }

    public List<PathAndVFXtracker> pathAndVFXtrackers = new List<PathAndVFXtracker>();
    void Start()
    {
        for (int i = 0; i < paths.Count; i++)
        {
            paths[i].wayp = new List<GameObject>();
            for (int j = 0; j < paths[i].path.transform.childCount; j++)
            {
                Debug.Log(paths[i].path.transform.childCount);
                paths[i].wayp.Add(paths[i].path.transform.GetChild(j).gameObject);
            }
        }

        connectCircuit(0);
        connectCircuit(1);
    }

    // Update is called once per frame
    void Update()
    {
        if (connected)
        {
            for (int i = 0; i < pathAndVFXtrackers.Count; i++)
            {
                traverse(pathAndVFXtrackers[i], Time.deltaTime);
            }

        }
    }

    //public void setCurrentPath(int index)
    //{
    //    currentPath = index;
    //}

    public void traverse(PathAndVFXtracker pathAndVFXtrackerObject, float deltaTime)
    {
        if (Vector2.Distance(pathAndVFXtrackerObject.electricityVFX.transform.position, paths[pathAndVFXtrackerObject.pathIndex].wayp[pathAndVFXtrackerObject.currentWP].transform.position) < 3)
        {
            pathAndVFXtrackerObject.currentWP++;
            Debug.Log(pathAndVFXtrackerObject.electricityVFX.GetInstanceID() + " : " + pathAndVFXtrackerObject.currentWP);
        }

        if (pathAndVFXtrackerObject.currentWP >= paths[pathAndVFXtrackerObject.pathIndex].wayp.Count)
        {
            Debug.Log("is it coming here???");
            pathAndVFXtrackerObject.currentWP = 0;
            Destroy(pathAndVFXtrackerObject.electricityVFX);
            pathAndVFXtrackers.Remove(pathAndVFXtrackerObject);
        }

        Quaternion lookatWP = Quaternion.LookRotation(paths[pathAndVFXtrackerObject.pathIndex].wayp[pathAndVFXtrackerObject.currentWP].transform.position - pathAndVFXtrackerObject.electricityVFX.transform.position);
        pathAndVFXtrackerObject.electricityVFX.transform.rotation = Quaternion.Slerp(pathAndVFXtrackerObject.electricityVFX.transform.rotation, lookatWP, rotSpeed * deltaTime);
        //this.transform.LookAt(waypoints[currentWP].transform.position);
        pathAndVFXtrackerObject.electricityVFX.transform.Translate(0f, 0f, speed * deltaTime);
    }

    public void connectCircuit(int pathIndex)
    {
        //if (pathAndVFXtrackers.Count == 0)
        //{
        //    pathAndVFXtrackers.Add(new PathAndVFXtracker { pathIndex = 0, electricityVFX = Instantiate(electricityVFXPrefab,spawnPoint.position,spawnPoint.rotation)});
        //}
        //else
        //{
        pathAndVFXtrackers.Add(new PathAndVFXtracker { pathIndex = pathIndex, currentWP = 0, electricityVFX = Instantiate(electricityVFXPrefab, spawnPoint.position, spawnPoint.rotation) });
        //}
        connected = true;
    }

    public void getPaths(List<List<string>> paths)
    {

    }
}
