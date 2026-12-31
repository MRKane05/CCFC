using System.Collections.Generic;
using UnityEngine;

//Basically the player has to go through points to engage with fighters and collect intel
//We'll finally have use for the waypoints!!
public class Mission_Recon : MissionConstructionBase {

    float levelStartTime = 0;

    public GameObject ReconPointPrefab;
    public Range ReconHeightRange = new Range(20, 70);

    public List<GameObject> ReconPoints;

    bool bMissionConcluding = false;

    //The root of the player aircraft. PlayerController.Instance.transform is a child of it, not the aircraft itself.
    Transform PlayerAircraftTransform
    {
        get { return PlayerController.Instance.GetComponentInParent<Actor>().transform; }
    }

    public override void DoStart()
    {
        base.DoStart();
        //GenerateMission(1f);
    }

    public void GenerateMission(float difficulty)
    {
        //In this we'd set the target number of enemy we'd be fighting against, and also the amount of support we're expected to have
        levelStartTime = Time.time;
        int targetRconPoints = Random.Range(3, 7);



        //For the moment lets just generate in a crooked line...
        Vector3 newPosition = Vector3.zero; // PlayerController.Instance.transform.position;
        float flatAngle = Random.Range(0, 360);
        Range pointDistance = new Range(30, 70);
        List<Vector3> linearReconPoints = new List<Vector3>();
        //PROBLEM: we need to make sure that these stay within a set of bounds so that we don't force the player to go outside of the play area
        for (int i = 0; i < targetRconPoints; i++)
        {
            newPosition += Quaternion.AngleAxis(flatAngle, Vector3.up) * Vector3.forward * pointDistance.GetRandom();
            linearReconPoints.Add(newPosition);
            flatAngle += Random.Range(-90, 90);
        }

        //So to keep everything within bounds I think the best way is to filter through this list and see if it can be positioned better
        float xMin = float.MaxValue;
        float xMax = float.MinValue;
        float zMin = float.MaxValue;
        float zMax = float.MinValue;

        for (int i = 0; i < linearReconPoints.Count; i++)
        {
            xMin = Mathf.Min(xMin, linearReconPoints[i].x);
            xMax = Mathf.Max(xMax, linearReconPoints[i].x);

            zMin = Mathf.Min(zMin, linearReconPoints[i].z);
            zMax = Mathf.Max(zMax, linearReconPoints[i].z);
        }

        //And now in theory we can check sizes, move everything to the middle to maintain visual cohesion etc :)
        Debug.Log("SpanX: " + (xMax - xMin) + " SpanZ: " + (zMax - zMin));  //This is always less than 100 units so well within our bounds
        float offsetX = (xMax + xMin) * 0.5f;
        float offsetZ = (zMax + zMin) * 0.5f;

        for (int i = 0; i < linearReconPoints.Count; i++)
        {
            linearReconPoints[i] = linearReconPoints[i] - new Vector3(offsetX, 0, offsetZ);
        }

        //PlayerController lives on a child of the player aircraft, so moving its transform only offsets that child.
        //Move the aircraft root (the object with the Actor/AircraftController on it) instead.
        //PlayerAircraftTransform.position = new Vector3(-offsetX, 0, -offsetZ); //Which should be the play zero, I think
        ((LevelController)LevelControllerBase.Instance).SetPlayerPosition(new Vector3(-offsetX, 0, -offsetZ), 0); //PROBLEM need to figure out heading for recon?

        ((LevelController)LevelControllerBase.Instance).AddWingmen();

        GenerateReconPoints(linearReconPoints);
    }

    void GenerateReconPoints(List<Vector3> Offsets)
    {
        float fightersProbability = 4f;
        float balloonsProbability = 6f;

        for (int i=0; i<Offsets.Count; i++)
        {
            Vector3 FinalPosition = LevelControllerBase.Instance.getTerrainHeightAtPoint(PlayerAircraftTransform.position + Offsets[i]);
            FinalPosition += Vector3.up * ReconHeightRange.GetRandom();

            GameObject newReconPoint = Instantiate(ReconPointPrefab, FinalPosition, Quaternion.identity) as GameObject;
            reconPointActor newReconActor = newReconPoint.GetComponent<reconPointActor>();

            //A few details to control the setup
            int numPhotos = Random.Range(2, 5);
            int numFighters = 0;
            if (Random.value < 1f/ fightersProbability)
            {
                numFighters = Random.Range(1, 3);
                fightersProbability += 2; //Decrease the odds of getting two lots of fighters in a row
            } else if (fightersProbability > 3)
            {
                fightersProbability -= 1;
            }


            int numBalloons = 0;
            if (Random.value < 1f/balloonsProbability)
            {
                numBalloons = Random.Range(1, 3);
                balloonsProbability += 2;
            } else if (balloonsProbability > 3)
            {
                balloonsProbability -= 1;
            }

            newReconActor.DoSetup(FinalPosition, this, numBalloons, numFighters, numPhotos, true); //For the moment we'll roll with this and lets the points set themselves up
            ReconPoints.Add(newReconPoint);
            ((LevelController)LevelControllerBase.Instance).AddReconPoint(0, newReconPoint);
        }
    }


    float clusterRange = 200f;  //I've no idea what this should be.
    float minRange = 25;
    
    public List<Vector3> AddReconPoints(int numRecon)
    {
        //So there's a couple of ways we could put a point in:
        //Cluster: where the player will have to go around all of the points and there won't be all that reason behind them
        //Line: something that can be flown through from the beginning to the end with minimal issues, and maybe the odd outlier to make things more interesting

        //Lets start with a cluster :)
        int NumPoints = 0;
        List<Vector3> newPoints = new List<Vector3>();
        int numCycles = 0;

        //Start by creating a collection of points and then apply them around the player
        while (newPoints.Count < numRecon && numCycles < 100)
        {
            numCycles++;
            Vector3 newPosition = new Vector3(Random.Range(minRange, clusterRange) * Random.value > 0.5f? 1f:-1f, 0, Random.Range(minRange, clusterRange) * Random.value > 0.5f ? 1f : -1f);
            //Make sure our points aren't too close together
            bool bCanAdd = true;
            foreach (Vector3 thisPosition in newPoints)
            {
                if (Vector3.Distance(thisPosition, newPosition) < minRange)
                {
                    bCanAdd = false;
                }
            }
            if (bCanAdd)
            {
                newPoints.Add(newPosition);
            }
        }
        return newPoints;
    }

    public override void DoUpdate()
    {
        base.DoUpdate();

        if (((LevelController)LevelControllerBase.Instance).enemyList.Count == 0 && (((LevelController)LevelControllerBase.Instance).reconPointList.Count ==0) && !bMissionConcluding)
        {
            bMissionConcluding = true;
            if (LevelChatterController.Instance)
            {
                LevelChatterController.Instance.playChatter("missioncomplete");
            }
            DelayFinishMission(true, 5f);
        }
    }
}
