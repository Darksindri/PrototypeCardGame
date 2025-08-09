using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LongSwords : Weapon
{
    public int LongswordSlashingDevider = 1;
    public int LongswordPierceDevider = 2;
    public int LongswordBluntDevider = 4;
    public int LongswordFireDevider = 5;
    public int LongswordMagicDevider = 2;
    public float LongswordHolyDevider = 4;
    public int LongswordDarkDevider = 3;
    public int LongswordSwingStrength = 5;



    public void CalculateSlashDamageLongsword()
    {
        CalculateAllBonuses();
        WeaponSlashingDamage = RawWeaponSlashingDamage * DexterityBonus * StrengthBonus;
        WeaponSlashingDamage /= LongswordSlashingDevider;
    }
    public void CalculatePiercingDamageLongsword()
    {
        CalculateAllBonuses();
        WeaponPiercingDamage = RawWeaponPiercingDamage * DexterityBonus;
        WeaponPiercingDamage /= LongswordPierceDevider;
    }
    public void CalculateBluntDamageLongsword()
    {
        CalculateAllBonuses();
        WeaponBluntDamage = RawWeaponBluntDamage * StrengthBonus;
        WeaponBluntDamage /= LongswordBluntDevider;
    }
    public void CalculateFireDamageLongsword()
    {
        CalculateAllBonuses();
        WeaponFireDamage = RawWeaponFireDamage * StrengthBonus * DexterityBonus * IntelligenceBonus * FaithBonus;
        WeaponFireDamage /= LongswordFireDevider;
    }
    public void CalculateMagicDamageLongsword()
    {
        CalculateAllBonuses();
        WeaponMagicDamage = RawWeaponMagicDamage * IntelligenceBonus;
        WeaponMagicDamage /= LongswordMagicDevider;
    }
    public void CalculateHolyDamageLongsword()
    {
        CalculateAllBonuses();
        WeaponHolyDamage = RawWeaponHolyDamage * FaithBonus;
        if (WeaponHolyDamage != 0 && FaithBonus != 0) WeaponHolyDamage /= FaithBonus;
    }
    public void CalculateDarkDamageLongsword()
    {
        CalculateAllBonuses();
        WeaponDarkDamage = RawWeaponDarkDamage * IntelligenceBonus * FaithBonus;
        WeaponDarkDamage /= LongswordDarkDevider;
    }
    public void CalculateAllDamageLongsword()
    {
        CalculateSlashDamageLongsword();
        CalculatePiercingDamageLongsword();
        CalculateBluntDamageLongsword();
        CalculateMagicDamageLongsword();
        CalculateHolyDamageLongsword();
        CalculateDarkDamageLongsword();
        CalculateFireDamageLongsword();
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
