using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
public class PlayerHUD : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   [SerializeField] private ProgressBar healthBar;

   public void UpdateHealthBar(int currentHealth, int maxHealth)
   {
       healthBar.SetValues(currentHealth,maxHealth);
   }
}
