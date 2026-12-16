using Unity.Netcode;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    private string username;

    //Data
    private int gamesWon;
    private int killsAsSurvivor;
    private int playersInfected;

    public PlayerData(string name)
    {
        username = name;
        gamesWon = 0;
        killsAsSurvivor = 0;
        playersInfected = 0;
    }

    public PlayerData(string name, int gameValue, int sKillsVlaue, int iKillsValue)
    {
        username = name;
        gamesWon = gameValue;
        killsAsSurvivor = sKillsVlaue;
        playersInfected = iKillsValue;
    }

    public string ReturnName()
    { 
        return username; 
    }

    public int ReturnGamesWon()
    {
        return gamesWon;
    }

    public int ReturnSKills()
    { 
        return killsAsSurvivor; 
    }

    public int ReturnIKills()
    { 
        return playersInfected; 
    }

    public void RaiseKillsAsSurvivor()
    {
        killsAsSurvivor++;
    }

    public void RaiseKillsAsInfected()
    {
        playersInfected++;
    }
}
