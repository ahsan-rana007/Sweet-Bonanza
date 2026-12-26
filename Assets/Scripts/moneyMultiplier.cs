using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class moneyMultiplier : MonoBehaviour
{
    public static moneyMultiplier instance;
    public float[] moneyMultiple1 = new float[10];
    public float[] moneyMultiple2 = new float[10];
    public float[] moneyMultiple3 = new float[10];
    public float[] nullArray = new float[10];
    public List<GameObject> AllButtons = new List<GameObject>();
    public float totalAmount;
    public float currentBetAmount;
    public TextMeshProUGUI winningAmountUI;
    public TextMeshProUGUI bettingAmountUI;
    public TextMeshProUGUI creditAmountUI;
    public  int startLevel = 9;
    public  int restLevel = 11;

    public float[] arrayReturn(int value)
    {
        if(value == 9)
        {
            return moneyMultiple1;
        }
        else if(value ==10 || value == 11)
        {
            return moneyMultiple2;
        }
        else if(value >= 12)
        {
            return moneyMultiple3;
        }
        return nullArray;
    }

    private void Awake()
    {

        GameData.win = 0;

        GameData.firstTimeCheck = GameData.getFirstCheck();
        if(GameData.firstTimeCheck == 0)
        {
            GameData.firstTimeCheck = 1;

            GameData.setFirstCheck(GameData.firstTimeCheck);
            GameData.firstTimeCheck = GameData.getFirstCheck();

            GameData.setCredit(100000);
            GameData.credit = GameData.getCredit();

            GameData.setBet(2);
            GameData.bet = GameData.getBet();
        }
        else
        {
            GameData.credit = GameData.getCredit();
            GameData.bet = GameData.getBet();
        }
        instance = this;
    }

    private void Update()
    {
        winningAmountUI.text = GameData.win.ToString();
        bettingAmountUI.text = GameData.bet.ToString();
        creditAmountUI.text = GameData.credit.ToString();
    }

    public void increaseBet()
    {
        if(GameData.credit>0)
        {
            if(GameData.bet>1 && GameData.bet<1000)
            {
                GameData.bet++;
            }
            
        }
    }

    public void decreaseBet()
    {
        if(GameData.credit >0)
        {
            if(GameData.bet <1000 && GameData.bet>0)
            GameData.bet--;
        }
    }
}
