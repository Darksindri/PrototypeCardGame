using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteelLongSwordStats : LongSwords
{
    public new void UpdateToCurrentWeapon()
    {
        WeaponType = "Longsword";
        BaseWeaponName = "Steel Longsword";
        WeaponDescription = "This sword was forged by a blacksmith who knows how to do his job right. It's very durable and Sharp but nothing Special.";
        WeaponRarity = "Common";
        IsTwoHanded = false;
        WeaponID = 1;
        WeaponSwingStrength = PlayerStats.PlayerStrength * LongswordSwingStrength;
        BaseWeaponDexterityScaling = 5;
        BaseWeaponStrengthScaling = 4;
        BaseWeaponIntelligenceScaling = 0;
        BaseWeaponFaithScaling = 0;
        RawWeaponSlashingDamage = 5;
        RawWeaponPiercingDamage = 5;
        RawWeaponBluntDamage = 5;
        RawWeaponFireDamage = 0;
        RawWeaponMagicDamage = 0;
        RawWeaponHolyDamage = 0;
        RawWeaponDarkDamage = 0;
        WeaponUpgradeLevel = 0;
        WeaponStrengthRequirement = 8;
        WeaponDexterityRequirement = 10;
        WeaponIntelligenceRequirement = 0;
        WeaponFaithRequirement = 0;
        ItemPurchaseCost = 100;
        WeaponActionPointCostModifier = 5;
        ItemWeight = 1.5f;






        WeaponUpgrade(1, 2, 0, 0);
        TranslateWeaponScalingToString();
        CalculateAllDamageLongsword();
        //Inventory.CurrentWeapon = this;
    }








    void Start()
    {
        PlayerStats = global::PlayerStats.instance;
        
        WeaponType = "Longsword";
        BaseWeaponName = "Steel Longsword";
        WeaponDescription = "A normal Steel Longsword with a fuller. This sword was forged by a blacksmith who knows how to do his job right. It's very durable and Sharp but nothing Special.";
        WeaponRarity = "Common";
        IsTwoHanded = false;
        WeaponID = 1;
        WeaponSwingStrength = PlayerStats.PlayerStrength * LongswordSwingStrength;
        BaseWeaponDexterityScaling = 5;
        BaseWeaponStrengthScaling = 4;
        BaseWeaponIntelligenceScaling = 0;
        BaseWeaponFaithScaling = 0;
        RawWeaponSlashingDamage = 5;
        RawWeaponPiercingDamage = 5;
        RawWeaponBluntDamage = 5;
        RawWeaponFireDamage = 0;
        RawWeaponMagicDamage = 0;
        RawWeaponHolyDamage = 0;
        RawWeaponDarkDamage = 0;
        WeaponUpgradeLevel = 0;
        WeaponStrengthRequirement = 8;
        WeaponDexterityRequirement = 10;
        WeaponIntelligenceRequirement = 0;
        WeaponFaithRequirement = 0;
        ItemPurchaseCost = 100;
        WeaponActionPointCostModifier = 5;
        ItemWeight = 1.5f;




        WeaponUpgrade(1,2,0,0);
        TranslateWeaponScalingToString();
        CalculateAllDamageLongsword();
        UpdateToCurrentWeapon();
    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
