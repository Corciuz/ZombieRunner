using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
    [SerializeField]float RestoreAngle=40f;
    [SerializeField]float restoreInten=10f;
    private void OnTriggerEnter(Collider other) {
        if(other.gameObject.tag=="Player"){
            other.GetComponentInChildren<FlashLightSystem>().restoreIntencity(restoreInten);
            other.GetComponentInChildren<FlashLightSystem>().RestoreAngle(RestoreAngle);
            Destroy(gameObject);
        }
    }
}
