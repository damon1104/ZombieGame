using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ProgressBar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  private int baseValue;
  private int maxvalue;
  [SerializeField] private Image fill;
  [SerializeField] private TMP_Text amount;

public void SetValues(int _baseValue, int _maxvalue)
{
    baseValue = _baseValue;
    maxvalue = _maxvalue;
    amount.text = baseValue.ToString();;
    CalculateFillAmount();
}
private void CalculateFillAmount()
{
    float fillAmount = (float)baseValue / maxvalue;
    fill.fillAmount = fillAmount;
}

   

}