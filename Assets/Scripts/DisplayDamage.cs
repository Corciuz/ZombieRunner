using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayDamage : MonoBehaviour
{
    [SerializeField] Canvas Impact;
    [SerializeField] float impactTime=0.3f;
    void Start()
    {
        Impact.enabled=false;
        
        
    }
    public void Showdamage(){
        StartCoroutine(Showsplatter());
    }
    IEnumerator Showsplatter(){
        Impact.enabled=true;
yield return new WaitForSeconds(impactTime);
Impact.enabled=false;
    }

    
}
