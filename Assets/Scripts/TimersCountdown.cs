using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class TimersCountdown : MonoBehaviour
{
    public Text lapTime;
    public Text startCountdown;
    public float Speed = 15f;


    
    
    public float totalLapTime;
    public float totalCountdownTime;
    public static bool canMove = false;
    
   
    // Start is called before the first frame update
    void Start()
    {

        
       
    }

    // Update is called once per frame
    void Update()
    {
        if (totalCountdownTime <= 0)
        {
            totalLapTime -= Time.deltaTime;
            Destroy(startCountdown);
            canMove = true;

        }
        else
        {
            canMove = false;
            
        }
        startCountdown.text = Mathf.Round(totalCountdownTime).ToString();
        lapTime.text = Mathf.Round(totalLapTime).ToString();


       

        if (totalCountdownTime > 0) 
        {
            totalCountdownTime -= Time.deltaTime;

        }

        if (totalLapTime <=0)
        {
            print("Time is up!");
        }
        
    }
}


