using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class WallTriggerer : MonoBehaviour
{
    [SerializeField] private GameObject wallToSummon;
    public bool hasSummoned;
    [SerializeField] private Vector2 wallCoordinates;
    public GameObject wallGraphic;
    [SerializeField] private GameObject wallWarningGraphic;
    [SerializeField] private float wallCDTimer;
    public bool resummonWallBool;
    [SerializeField] private bool isP1WT;
    public GameObject summonedWall;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wallWarningGraphic.SetActive(false);
        wallGraphic.SetActive(false);
        hasSummoned = false;
    }
    void Update(){
        if(wallCDTimer > 0){
            wallCDTimer -= Time.deltaTime;
            if(wallCDTimer <= 0){
                wallCDTimer = 0;
                wallGraphic.SetActive(false);
            }
        }
    }

    public void summonWall(){
        summonedWall = Instantiate(wallToSummon, wallCoordinates, transform.rotation);
        wallCDTimer = 15f;
        wallGraphic.SetActive(true);
        hasSummoned = true;
        Physics.IgnoreLayerCollision(8, 10, true);
        Physics.IgnoreLayerCollision(9, 11, true);
    }

    public void summonWarningWall(){
        wallWarningGraphic.SetActive(true);
    }
    public void desummonWarningWall(){
        wallWarningGraphic.SetActive(false);
    }
    public void resummonWall(){
        hasSummoned = false;
        Physics.IgnoreLayerCollision(8, 10, false);
        Physics.IgnoreLayerCollision(9, 11, false);
        resummonWallBool = true;
    }
    
}
