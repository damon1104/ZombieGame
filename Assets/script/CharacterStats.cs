using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CharacterStats : MonoBehaviour
{
    [SerializeField] protected int health;
    [SerializeField] protected int MaxHealth;
 

// To this:
    [SerializeField] public bool isDead;

   
   
    private void Start()
    {
        InitVariables();
    }

    
    
    public virtual void CheckHealth()
    {
        if (health <= 0)
        {
           health = 0;
           Die();
                   }
        if (health > MaxHealth)
        {
            health = MaxHealth;
        }
      
    }


    public virtual void Die()
    {
       
        isDead = true;
       
    }


    public virtual void SetHealthTo(int healthToSetTo)
    {
        health = healthToSetTo;
        CheckHealth();
    }

    public void TakeDamage(int damage)
    {
        
        int healthAfterDamage = health - damage;
        SetHealthTo(healthAfterDamage);
    }

    public void Heal(int heal)
    {
        int healthAfterHeal = health + heal;
        SetHealthTo(healthAfterHeal);
    }

    public virtual void InitVariables()
    {
       MaxHealth = 100;
       SetHealthTo(MaxHealth);
       isDead = false;
    }
}
