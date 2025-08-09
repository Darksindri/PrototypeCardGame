using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slash : AttackCard
{
    public Inventory Inventory;

    private void OnDraw()
    {
        Debug.Log("You've drawn Slash.");
    }
    private void Action()
    {
        Debug.Log("You've played Slash.");
    }
    private void CalculateCardDamage()
    {
        CardDamage = CardDamageRaw * CardDamageMultiplier;
        CardDamage += Inventory.CurrentWeapon.WeaponSlashingDamage;
    }

    private void Start()
    {
        CardID = 1;
        CardName = "Slash";
        CardManaCost = 0;
        CardActionCost = 5;
        CardType = "Attack card";
        CardRarity = "Common";
        CardDescription = "You Swipe in front of you dealing  CardDamage.ToString Slashing Damage.";
        CardDamageRaw = 10;
        CardDamageMultiplier = 5;

    }
}
