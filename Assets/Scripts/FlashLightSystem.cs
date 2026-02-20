using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashLightSystem : MonoBehaviour
{
    [SerializeField]float lightdecay=1f;
    [SerializeField]float Angledecay=1f;
    [SerializeField]float minAngle=10f;
    [SerializeField]Light mylight;
   
    private void Update() {
        decreaceLightAngle();
        decreaseLightIntencity();
    }
    public void RestoreAngle(float RestoreAngle){
    mylight.spotAngle=RestoreAngle;
    }
    public void restoreIntencity(float restoreInten){
    mylight.intensity=restoreInten;
    }

    private void decreaseLightIntencity()
    {
        
        mylight.intensity-=lightdecay*Time.deltaTime;
    }

    private void decreaceLightAngle()
    {
        if(mylight.spotAngle>=minAngle){
mylight.spotAngle-=Angledecay*Time.deltaTime;
        }else{
            return;
        }
    
        
    }
}
