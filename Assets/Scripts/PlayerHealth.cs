using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float PlayerHealt=80f;
    
    

    public void TakeDamage(float Damage){
        PlayerHealt-=Damage;
        if(PlayerHealt<=0){
        Debug.Log("your dead");
        GetComponent<DeeathHandler>().handlerdeath();
        }

    }
}
