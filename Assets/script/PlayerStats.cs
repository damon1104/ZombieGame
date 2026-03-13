using UnityEngine;

public class PlayerStats: CharacterStats
{
    private PlayerHUD playerHUD;
    private void Start()
    {
       GetReferences();
    }
    private void GetReferences()
    {
        playerHUD = GetComponent<PlayerHUD>();
        
    }
    public override void CheckHealth()
    {
        base.CheckHealth();
        playerHUD.UpdateHealthBar(health, MaxHealth);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(10);
        }
    }
}
