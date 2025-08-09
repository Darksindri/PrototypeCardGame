using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats instance;
    
    public int PlayerLevel = 1;
    public int PlayerVitality = 20;
    public int PlayerSpeed = 0;
    public int PlayerStrength = 20;
    public int PlayerDexterity = 0;
    public int PlayerIntelligence = 0;
    public int PlayerFaith = 0;
    public int PlayerMaxHealth;
    public int PlayerCurrentHealth;
    public int PlayerHealthModifier;
    public int PlayerMaxMana;
    public int PlayerManaModifier;
    public int PlayerCurrentMana;
    public int PlayerMaxActionPoints;
    public int PlayerActionPointModifier;
    public int PlayerCurrentActionPoints;
    public int PlayerMoney;
    public int AttackDrawCounter;
    public int BlockDrawCounter;
    public int MoveDrawCounter;
    public int SpellDrawCounter;
    public int AttackDrawThreshhold = 5;
    public int BlockDrawThreshhold = 5;
    public int SpellDrawThreshhold = 5;
    public int MoveDrawThreshhold = 5;
    public int StartingBlockDrawCounter = 0;
    public int StartingMoveDrawCounter = 2;
    public int StartingSpellDrawCounter = 2;
    public int StartingAttackDrawCounter = 2;
    public int PlayerArmorValue;
    public int PlayerBlockValue;
    public float PlayerMaxCarryWeight;
    public float PlayerCurrentCarryWeight;
    public float PlayerStartingCarryWeight;
    public float PlayerMaxEquipLoad;
    public float PlayerCurrentEquipLoad;

    private void Awake() => instance = this;


    public void UpdateAttackDrawCounter()
    {
        AttackDrawCounter = StartingAttackDrawCounter;
        int TempStrengthCounter = PlayerStrength;
        int TempDexterityCounter = PlayerDexterity;

        for(int i = TempStrengthCounter + TempDexterityCounter; i >= AttackDrawThreshhold; i-=AttackDrawThreshhold)
        {
            AttackDrawCounter++;
        }
        return;
    }
    public void UpdateBlockDrawCounter()
    {
        BlockDrawCounter = StartingBlockDrawCounter;
        int TempVitCounter = PlayerVitality;
        for(int i = TempVitCounter; i >= BlockDrawThreshhold; i -= BlockDrawThreshhold)
        {
            BlockDrawCounter++;
        }
        Debug.Log("You can now draw " + BlockDrawCounter + " Block Cards.");
        return;
    }
    public void UpdateSpellDrawCounter()
    {
        SpellDrawCounter = StartingSpellDrawCounter;
        int TempIntCounter = PlayerIntelligence;
        for (int i = TempIntCounter; i >= SpellDrawThreshhold; i -= SpellDrawThreshhold)
        {
            SpellDrawCounter++;
        }
        return;
    }
    public void UpdateMoveDrawCounter()
    {
        MoveDrawCounter = StartingMoveDrawCounter;
        int TempMoveCounter = PlayerSpeed;
        for (int i = TempMoveCounter; i >= MoveDrawThreshhold; i -= MoveDrawThreshhold)
        {
            MoveDrawCounter++;
        }
        return;
    }
   public void UpdatePlayerMaxHealth()
    {
        PlayerMaxHealth = PlayerVitality * PlayerHealthModifier;
    }
    public void UpdatePlayerMaxMana()
    {
        PlayerMaxMana = PlayerIntelligence * PlayerManaModifier;
    }
    public void UpdatePlayerActionPoints()
    {
        PlayerMaxActionPoints = PlayerSpeed * PlayerActionPointModifier;
    }
    public void UpdateAllStats()
    {
        UpdateAttackDrawCounter();
        UpdateSpellDrawCounter();
        UpdateMoveDrawCounter();
        UpdateBlockDrawCounter();
        UpdatePlayerMaxHealth();
        UpdatePlayerMaxMana(); 
        UpdatePlayerActionPoints();
    }
    public void CheckPlayerDeath()
    {
        if (PlayerCurrentHealth <= 0)
        {
            // Player Should Die
            return;
        }
    }
    public void PlayerDamage(int DamageTaken)
    {
        PlayerCurrentHealth -= DamageTaken;
        CheckPlayerDeath();
    }









    // Start is called before the first frame update
    void Start()
    {
        UpdateAllStats();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
