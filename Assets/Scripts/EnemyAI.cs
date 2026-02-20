using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    GameObject target;
    [SerializeField] float chaseRange=5f;
    [SerializeField] float turnspeed=5f;
    bool Isprovoked;
    NavMeshAgent NavMeshAgent;
    float DistanceToTarget=Mathf.Infinity;
    EnemyHealth EnemyHealth;
    void Start()
    {
        target=FindObjectOfType<PlayerHealth>().gameObject;
        NavMeshAgent=GetComponent<NavMeshAgent>();
        EnemyHealth=GetComponent<EnemyHealth>();
        
    }

    
    void Update()
    {
        if(EnemyHealth.Isdead()){
        enabled=false;
        NavMeshAgent.enabled=false;
        
        }else{

        
        DistanceToTarget=Vector3.Distance(target.transform.position,transform.position);
        if(Isprovoked){
            
EngageTarget();
        }else if(DistanceToTarget<=chaseRange){
            Isprovoked=true;
         
        }
        }
        
        
    }
    public void OnDamageTaken(){
        Isprovoked=true;
    }
    private void EngageTarget(){
        FaceTarget();
        if(DistanceToTarget>=NavMeshAgent.stoppingDistance){
         ChaseTarget();
        }
        if(DistanceToTarget<=NavMeshAgent.stoppingDistance){
         AttackTarget();
        }
    }
    private void ChaseTarget(){
        GetComponent<Animator>().SetBool("Atack",false);
        GetComponent<Animator>().SetTrigger("move");
        NavMeshAgent.SetDestination(target.transform.position);
    }
    private void AttackTarget(){
        GetComponent<Animator>().SetBool("Atack",true);
        
    }
    private void FaceTarget(){
    Vector3 direction=(target.transform.position-transform.position).normalized;
    Quaternion lookrotation=Quaternion.LookRotation(new Vector3(direction.x,0,direction.z));
    transform.rotation=Quaternion.Slerp(transform.rotation,lookrotation,Time.deltaTime*turnspeed);
    }
    void OnDrawGizmosSelected() {
        Gizmos.color=Color.red;
        Gizmos.DrawWireSphere(transform.position,chaseRange);
    }
}
