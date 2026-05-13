using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_Soul : MonoBehaviour
{
    [Header("Souls info")]
    [SerializeField] private TextMeshProUGUI currentSouls;
    [SerializeField] private float soulsAmount;
    [SerializeField] private float increaseRate = 10000;

    private int amount;
    void Start()
    {
        
    }

    void Update()
    {
        UpdateSoulsUI();
        if (Time.timeScale == 0)
            currentSouls.text = PlayerManager.Instance.GetCurrency().ToString();
    }

    private void UpdateSoulsUI()
    {
        increaseRate = (PlayerManager.Instance.GetCurrency()+1 - soulsAmount) * 4;

        if (soulsAmount < PlayerManager.Instance.GetCurrency())
            soulsAmount += Time.deltaTime * increaseRate;
        else
            soulsAmount = PlayerManager.Instance.GetCurrency();

        currentSouls.text = ((int)soulsAmount).ToString();
    }
}
