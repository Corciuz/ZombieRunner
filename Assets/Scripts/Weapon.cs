using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    Camera fpCamera;
    Ammo AmmoSlot;
    [SerializeField] float TimeBetweenShots=0.5f;
    [SerializeField] float Range=100f;
    [SerializeField] float Damage=30f;
    [SerializeField]ParticleSystem muzlleflash;
    
    [SerializeField]GameObject HitEffect;
    [SerializeField]AmmoType AmmoType;
    [SerializeField]TextMeshProUGUI ammoText;
    bool canShoot=true;
    void Awake() {
       fpCamera=GetComponentInParent<Camera>();
       AmmoSlot=GetComponentInParent<Ammo>();
       
    }
    private void OnEnable() {
        canShoot=true;
    }
    void Update()
    {
        displayAmmo();
        if(Input.GetMouseButtonDown(0)&&canShoot==true){
            
            StartCoroutine(Shoot());
             
            
            
        }
    }
   void displayAmmo(){
int currentammo=AmmoSlot.getCurrentAmmo(AmmoType);
ammoText.text=currentammo.ToString();

    }
    IEnumerator Shoot()
    {
        canShoot=false;
        if(AmmoSlot.getCurrentAmmo(AmmoType)>0){
PlayMuzzleFlash();
        ProcessRayCasting();
       
        AmmoSlot.reduceCurretnAmmo(AmmoType);
        }else{
            Debug.Log("no ammo left");
        }
yield return new WaitForSeconds(TimeBetweenShots);
        canShoot=true;
    
    }

    private void PlayMuzzleFlash()
    {
        muzlleflash.Play();
          GetComponentInChildren<Animator>().SetTrigger("Fire");
        
    }

    private void ProcessRayCasting()
    {
        RaycastHit hit;
        if (Physics.Raycast(fpCamera.transform.position, fpCamera.transform.forward, out hit, Range))
        {
            CreatHitImpact(hit);
            EnemyHealth target = hit.transform.GetComponent<EnemyHealth>();
            if (target == null)
            {
                return;
            }
            target.TakeDamage(Damage);
        }
        else
        {
            return;
        }
    }

    private void CreatHitImpact(RaycastHit hit)
    {
      GameObject impact=  Instantiate(HitEffect,hit.point,Quaternion.LookRotation(hit.normal));
      Destroy(impact,.1f);
    }
}
