using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float HitPoints=100f;
    bool IsDead=false;
    public bool Isdead(){
        return IsDead;
    }
    public void TakeDamage(float Damage){
        BroadcastMessage("OnDamageTaken");
        HitPoints-=Damage;
        if(HitPoints<=0)
        {
            Die();
        }

    }

    private void Die()
    {
        if(IsDead){
        return;
        }
        IsDead=true;
        GetComponent<Animator>().SetTrigger("dead");
    }
}
