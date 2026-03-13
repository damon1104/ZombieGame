using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
public class ZombieController : MonoBehaviour
{
    [SerializeField] private float stoppingDistance =3;
    private float timeoflastattack=0;

     private UnityEngine.AI.NavMeshAgent agent=null;
    private Animator anim=null;
    private ZombieStats stats=null;

    [SerializeField] private Transform target=null;

    private void Start()
    {
       GetReferences();
    }

    private void Update()
    {
        MoveToTarget();
    }

    private void MoveToTarget()
    {
        agent.SetDestination(target.position);
        anim.SetFloat("Speed", 1f , 0.3f, Time.deltaTime);
        RotateToTarget();

        float distanceToTarget = Vector3.Distance(transform.position, target.position);
        if (distanceToTarget <= agent.stoppingDistance)
        {
            anim.SetFloat("Speed", 0f);
            if(Time.time >= timeoflastattack+stats.attackSpeed)
            {
               
                timeoflastattack = Time.time;
                CharacterStats targetStats = target.GetComponent<CharacterStats>();
                AttackTarget(targetStats);
            }
            
        }

    }
     

    private void AttackTarget(CharacterStats statsToDamage)
    {
       
        anim.SetTrigger("attack");
         stats.DealDamage(statsToDamage);
    } 

    private void RotateToTarget()
    {
     Vector3 direction = target.position - transform.position;
     Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);
     transform.rotation=rotation;   
    }

    private void GetReferences()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        anim = GetComponent<Animator>();
        stats = GetComponent<ZombieStats>();
    }
}
