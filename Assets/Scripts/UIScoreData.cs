using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIScoreData : MonoBehaviour
{
    public GameObject player;
    public GameObject startPlatform;
    public float distance;
    public float maxDistance = 0;
    public float time;
    public Boolean startTimer;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI timeText;

    // Update is called once per frame
    void Update(){
        CalculateDistance();
        UpdateHUD();
    }

    private void CalculateDistance(){
        distance = player.transform.position.z - startPlatform.transform.position.z;
        distance -= 2; //small fix for rn, idk why count is always at 2 when starting the game
    }

    private void UpdateHUD(){
        if (startTimer){
            time += Time.deltaTime;
        }
        if (distance <= 0){
            distanceText.text = "0";
        }else if (distance >= maxDistance){
            distanceText.text = distance.ToString("0");
            maxDistance = distance;
        }
        
        timeText.text = time.ToString("0.00");

    }

    public void StartStopTimer(){
        startTimer ^= true;
    }
}
