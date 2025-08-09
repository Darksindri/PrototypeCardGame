using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackCard : Card
{
    private int DamageStrengthModifier;
    private int DamageDexterityModifier;

    private void CalculateCardDamage()
    {
        Debug.Log("Damage Calculation not set.");
    }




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
