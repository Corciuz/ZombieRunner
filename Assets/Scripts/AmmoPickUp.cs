using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoPickUp : MonoBehaviour

{
[SerializeField]int AmmoAmount=5;
[SerializeField] AmmoType AmmoType;

    private void OnTriggerEnter(Collider other) {
        if(other.gameObject.tag=="Player"){
            FindObjectOfType<Ammo>().increaseCurretnAmmo(AmmoType,AmmoAmount);
            Destroy(gameObject);
        }
    }
}
