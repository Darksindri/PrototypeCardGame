using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This Class is used to Define Everything a Weapon could need. Types of weapons or specific weapons will Inherit the Attributes that are written down. Many of the functions
// are mainly sued to calculate a specific Damage modifier that is then Processed by a card to calculate an exact amount of Damage in PlayerDamageOutput to be handed to the Enemy 
// for processing and calculating the Damage.
// This Class also posesses the means to Update Card's cost, descriptions etc. on the fly.

public class Weapon : Item
{
    public string WeaponType;
    public string BaseWeaponName;
    public string WeaponName;
    public string WeaponDescription;
    public string WeaponRarity;
    public string WeaponDexterityScalingString;
    public string WeaponStrengthScalingString;
    public string WeaponIntelligenceScalingString;
    public string WeaponFaithScalingString;
    public int WeaponID;
    public int WeaponSwingStrength;
    public int WeaponBleedApply;
    public int WeaponIceApply;
    public int WeaponPoisonApply;
    public int WeaponDexterityRequirement;
    public int WeaponStrengthRequirement;
    public int WeaponIntelligenceRequirement;
    public int WeaponFaithRequirement;
    public int WeaponUpgradeLevel;
    public int WeaponActionPointCostModifier;
    public int WeaponDexterityScaling;
    public int WeaponStrengthScaling;
    public int WeaponIntelligenceScaling;
    public int WeaponFaithScaling;
    public int BaseWeaponDexterityScaling;
    public int BaseWeaponStrengthScaling;
    public int BaseWeaponIntelligenceScaling;
    public int BaseWeaponFaithScaling;
    public int RawWeaponSlashingDamage;
    public int RawWeaponPiercingDamage;
    public int RawWeaponBluntDamage;
    public int RawWeaponFireDamage;
    public int RawWeaponMagicDamage;
    public int RawWeaponHolyDamage;
    public int RawWeaponDarkDamage;
    public int WeaponSlashingDamage;
    public int WeaponPiercingDamage;
    public int WeaponBluntDamage;
    public int WeaponFireDamage;
    public int WeaponMagicDamage;
    public int WeaponHolyDamage;
    public int WeaponDarkDamage;
    public bool IsEquiped;
    public bool IsEquipable;
    public bool IsTwoHanded;
    public int StrengthBonus;
    public int DexterityBonus;
    public int IntelligenceBonus;
    public int FaithBonus;
    public PlayerStats PlayerStats;
    public Inventory Inventory;



    public void CalculateStrengthBonus()
    {
        StrengthBonus = WeaponStrengthScaling * PlayerStats.PlayerStrength;
    }
    public void CalculateDexterityBonus()
    {
        DexterityBonus = WeaponDexterityScaling * PlayerStats.PlayerDexterity;
    }
    public void CalculateIntelligenceBonus()
    {
        IntelligenceBonus = WeaponIntelligenceScaling * PlayerStats.PlayerIntelligence;
    }
    public void CalculateFaithBonus()
    {
        FaithBonus = WeaponFaithRequirement * PlayerStats.PlayerFaith;
    }
    public void CalculateAllBonuses()
    {
        CalculateDexterityBonus();
        CalculateIntelligenceBonus();
        CalculateStrengthBonus();
        CalculateFaithBonus();
    }
    public void CheckIfEquipable()
    {
        if (WeaponDexterityRequirement <= PlayerStats.PlayerDexterity && WeaponStrengthRequirement <= PlayerStats.PlayerStrength && WeaponIntelligenceRequirement <= PlayerStats.PlayerIntelligence && WeaponFaithRequirement <= PlayerStats.PlayerFaith)
        {
            IsEquipable = true;
        }
        else
        {
            IsEquipable = false;
        }
    }
    private void TranslateWeaponDexterityScalingToString()
    {
        if (WeaponDexterityScaling >= 10 )
        {
            WeaponDexterityScalingString = "S";
        }
        if (WeaponDexterityScaling >= 8)
        {
            WeaponDexterityScalingString = "A";
        }
        if (WeaponDexterityScaling >= 6)
        {
            WeaponDexterityScalingString = "B";
        }
        if (WeaponDexterityScaling >= 4)
        {
            WeaponDexterityScalingString = "C";
        }
        if (WeaponDexterityScaling >= 2)
        {
            WeaponDexterityScalingString = "D";
        }
        else
        {
            WeaponDexterityScalingString = "F";
        }
    }
    private void TranslateWeaponStrengthScalingToString()
    {
        if (WeaponStrengthScaling >= 10)
        {
            WeaponStrengthScalingString = "S";
        }
        if (WeaponStrengthScaling >= 8)
        {
            WeaponStrengthScalingString = "A";
        }
        if (WeaponStrengthScaling >= 6)
        {
            WeaponStrengthScalingString = "B";
        }
        if (WeaponStrengthScaling >= 4)
        {
            WeaponStrengthScalingString = "C";
        }
        if (WeaponStrengthScaling >= 2)
        {
            WeaponStrengthScalingString = "D";
        }
        else
        {
            WeaponStrengthScalingString = "F"; 
        }
    }
    private void TranslateWeaponIntelligenceScalinToString()
    {
        if (WeaponIntelligenceScaling >= 10)
        {
            WeaponIntelligenceScalingString = "S";
        }
        if (WeaponIntelligenceScaling >= 8)
        {
            WeaponIntelligenceScalingString = "A";
        }
        if (WeaponIntelligenceScaling >= 6)
        {
            WeaponIntelligenceScalingString = "B";
        }
        if (WeaponIntelligenceScaling >= 4)
        {
            WeaponIntelligenceScalingString = "C";
        }
        if (WeaponIntelligenceScaling >= 2)
        {
            WeaponIntelligenceScalingString = "D";
        }
        else
        {
            WeaponIntelligenceScalingString = "F";
        }
    }
    private void TranslateWeaponFaithScalingToString()
    {
        if (WeaponFaithScaling >= 10)
        {
            WeaponFaithScalingString = "S";
        }
        if (WeaponFaithScaling >= 8)
        {
            WeaponFaithScalingString = "A";
        }
        if (WeaponFaithScaling >= 6)
        {
            WeaponFaithScalingString = "B";
        }
        if (WeaponFaithScaling >= 4)
        {
            WeaponFaithScalingString = "C";
        }
        if (WeaponFaithScaling >= 2)
        {
            WeaponFaithScalingString = "D";
        }
        else
        {
            WeaponFaithScalingString = "F";
        }
    }
    public void TranslateWeaponScalingToString()
    {
        TranslateWeaponStrengthScalingToString();
        TranslateWeaponDexterityScalingToString();
        TranslateWeaponIntelligenceScalinToString();
        TranslateWeaponFaithScalingToString();
    }
    public void UpdateToCurrentWeapon()
    {
    }
   
    public void WeaponUpgrade(int StrengthScalingUpgrade, int DexteritryScalingUpgrade, int IntelligenceScalingUpgrade, int FaithScalingupgrade)
    {

        for (int i = WeaponUpgradeLevel; i > 0; i--)
        {
            WeaponStrengthScaling = StrengthScalingUpgrade + BaseWeaponStrengthScaling;
            WeaponDexterityScaling = DexteritryScalingUpgrade + BaseWeaponDexterityScaling;
            WeaponIntelligenceScaling = IntelligenceScalingUpgrade + BaseWeaponIntelligenceScaling;
            WeaponFaithScaling = FaithScalingupgrade + BaseWeaponFaithScaling;
            int UpgradeCounter = 0;
            UpgradeCounter++;
            WeaponName = BaseWeaponName +"+"+ UpgradeCounter; 
        }
        TranslateWeaponScalingToString();
        return;
    }



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
