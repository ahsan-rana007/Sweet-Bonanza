using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData
{
    public static float win;
    public static float bet;
    public static float credit;
    public static int firstTimeCheck;

    public static void setWin(float given)
    {
        PlayerPrefs.SetFloat("Win", given);
    }
    public static float getWin()
    {
        return PlayerPrefs.GetFloat("Win");
    }


    public static void setBet(float given)
    {
        PlayerPrefs.SetFloat("Bet", given);
    }
    public static float getBet()
    {
        return PlayerPrefs.GetFloat("Bet");
    }


    public static void setCredit(float given)
    {
        PlayerPrefs.SetFloat("Credit", given);
    }
    public static float getCredit()
    {
        return PlayerPrefs.GetFloat("Credit");
    }



    public static void setFirstCheck(int given)
    {
        PlayerPrefs.SetInt("firstCheck", given);
    }
    public static int getFirstCheck()
    {
        return PlayerPrefs.GetInt("firstCheck");
    }
}
