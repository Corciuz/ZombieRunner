using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class WeaponZoom : MonoBehaviour
{
     Camera fpscamera;
    [SerializeField] float zoomedoutFow=60f;
    [SerializeField] float zoomedinFow=20f;
    [SerializeField] float zoomedInSens=0.5f;
    [SerializeField] float zoomedOutSens=2f;
    bool zoomed=false;
    RigidbodyFirstPersonController fpscontroller;
     void Awake() {
       fpscamera=GetComponentInParent<Camera>(); 
       fpscontroller=GetComponentInParent<RigidbodyFirstPersonController>();
    }
    private void OnDisable() {
        zoomedOut();
    }

     void Update() {
        if(Input.GetMouseButtonDown(1)){
if(zoomed==false)
            {
                zoomedIn();
            }
            else
            {
                zoomedOut();
            }
        }
    }

    private void zoomedOut()
    {
        zoomed = false;
        fpscamera.fieldOfView = zoomedoutFow;
        fpscontroller.mouseLook.XSensitivity = zoomedOutSens;
        fpscontroller.mouseLook.YSensitivity = zoomedOutSens;
    }

    private void zoomedIn()
    {
        zoomed = true;
        fpscamera.fieldOfView = zoomedinFow;
        fpscontroller.mouseLook.XSensitivity = zoomedInSens;
        fpscontroller.mouseLook.YSensitivity = zoomedInSens;
    }
}
