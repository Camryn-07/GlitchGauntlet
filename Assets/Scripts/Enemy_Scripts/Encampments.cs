using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CampZone2D : MonoBehaviour
{
    [SerializeField] private GameObject[] upgrades;
    private GameObject enemyPrefab;
    [SerializeField] private GameObject[] enemyInCamp;
    public GameObject circleEnemy;
    public float respawnDelay = 10f;
    private GameObject randomUpgrades;
    private System.Collections.Generic.List<Vector3> localSpawnPositions = new System.Collections.Generic.List<Vector3>();
    private bool isRespawning = false;
    [SerializeField] private GameObject warningSpawn; 
    [SerializeField] private float warningDuration = 1.5f; 
    [SerializeField] private WallTriggerer WT;
    [SerializeField] private WallTriggerer WT2;


    private void Start()
    {
        foreach (Transform child in transform)
        {
            localSpawnPositions.Add(child.localPosition);
        }
    }

    private void Update()
    {

        if (isRespawning) return;

        if (transform.childCount == 0)
        {
            isRespawning = true;
            TriggerCampCleared();
        }
    }
    private void TriggerCampCleared()
    {
        if(WT.summonedWall != null){
            Destroy(WT.summonedWall);
            WT.wallGraphic.SetActive(false);
        }
        if(WT2.summonedWall != null){
            Destroy(WT2.summonedWall);
            WT2.wallGraphic.SetActive(false);
        }
        if (upgrades != null && upgrades.Length > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, upgrades.Length);
            randomUpgrades = upgrades[randomIndex];

            if (randomUpgrades != null)
            {
                Instantiate(randomUpgrades, transform.position, Quaternion.identity);
            }
        }
        StartCoroutine(RespawnCampTimer());
    }
    private IEnumerator RespawnCampTimer()
    {
        float initialWait = Mathf.Max(0f, respawnDelay - warningDuration);
        yield return new WaitForSeconds(initialWait);

        List<GameObject> activeWarnings = new List<GameObject>();

        if (warningSpawn != null && respawnDelay <= 5)
        {
            foreach (Vector3 localPos in localSpawnPositions)
            {
                GameObject warning = Instantiate(warningSpawn, transform);
                warning.transform.localPosition = localPos;
                activeWarnings.Add(warning);
            }
            WT.summonWarningWall();
        }

        yield return new WaitForSeconds(Mathf.Min(respawnDelay, warningDuration));

        foreach (GameObject warning in activeWarnings)
        {
            if (warning != null) Destroy(warning);
        }
            WT.desummonWarningWall();
        foreach (Vector3 localPos in localSpawnPositions)
        {
            int enemyList = UnityEngine.Random.Range(0, enemyInCamp.Length);
            enemyPrefab = enemyInCamp[enemyList];
            if (respawnDelay <= 5)
            {
                if (enemyPrefab != null)
                {
                    GameObject newEnemy = Instantiate(enemyPrefab, transform);
                    newEnemy.transform.localPosition = localPos;
                    newEnemy.GetComponent<UnityEngine.AI.NavMeshAgent>().Warp(newEnemy.transform.position);
                }
            }
        }
        isRespawning = false;
        WT.resummonWall();
        WT2.resummonWall();
    }
  
}
