using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackCard : Card
{
    public int SlashingDamage;
    public int PiercingDamage;
    public int BluntDamage;
    public int MagicDamage;
    public int FireDamage;
    public int HolyDamage;
    public int DarkDamage;
    public AttackCard CurrentAttackCard; 




    private void OnMouseDown()
    {
        if (CardHasBeenPlayed == false)
        {
            transform.position = Vector3.up * CardPostitionModifier;
            CardHasBeenPlayed = true;
            Deck.AvailableCardSlots[HandIndex] = null;
            Invoke("MoveToDiscardPile", CardDiscardWait);
        }
    }
    void MoveToDiscardPile()
    {
        Deck.DiscardPile.Add(this);
        gameObject.SetActive(false);
    }
















   private void Start()
    {
    }

    void Update()
    {
        
    }
}
