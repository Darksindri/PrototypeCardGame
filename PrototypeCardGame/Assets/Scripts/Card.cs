using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Card : MonoBehaviour
{
    public int CardID;
    public int CardManaCost;
    public int CardActionCost;
    public int HandIndex;
    public int CardPostitionModifier;
    public int CardDamageRaw;
    public int CardDamageMultiplier;
    public int CardDamage;
    public float CardDiscardWait = 2f;
    public string CardName;
    public string CardType;
    public string CardRarity;
    public string CardDescription;
    public int CardActionPointCost;
    public bool CardIsPlayable;
    public bool CardHasBeenPlayed;
    public Decks Deck;
    public PlayerStats PlayerStats;





    private void OnDraw()
    {
        Debug.Log("OnDraw not set.");
    }
    private void OnDiscard()
    {
        Debug.Log("OnDiscard not Set.");
    }
    private void Action()
    {
        Debug.Log("Action not Set.");
    }
}
