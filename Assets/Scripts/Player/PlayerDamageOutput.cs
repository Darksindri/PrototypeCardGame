using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageInfo : MonoBehaviour
{
    private int FinalSlashingDamage;
    private int FinalPiercingDamage;
    private int FinalBluntDamage;
    private int FinalFireDamage;
    private int FinalMagicDamage;
    private int FinalHolyDamage;
    private int FinalDarkDamage;
    private int SlashingDamage;
    private int PiercingDamage;
    private int BluntDamage;
    private int MagicDamage;
    private int HolyDamage;
    private int DarkDamage;
    private int FireDamage;
    private Inventory CurrentInventory;
    private AttackCard CurrentAttackCard;



    private void CalculateFinalSlashingDamage()
    {
        SlashingDamage = 0;
        CurrentInventory.CurrentWeaponSlashingDamage = SlashingDamage;
        CurrentAttackCard.CurrentAttackCard.SlashingDamage += SlashingDamage;
        FinalSlashingDamage = SlashingDamage;
    }
    private void CalculateFinalPiercingDamage() 
    { 
        PiercingDamage = 0;
        CurrentInventory.CurrentWeaponPiercingDamage = PiercingDamage;
        CurrentAttackCard.CurrentAttackCard.PiercingDamage += PiercingDamage;
        FinalPiercingDamage = PiercingDamage;
    }
    private void CalculateFinalBluntDamage()
    {
        BluntDamage = 0;
        CurrentInventory.CurrentWeaponBluntDamage = BluntDamage;
        CurrentAttackCard.CurrentAttackCard.BluntDamage += BluntDamage;
        FinalBluntDamage = BluntDamage;
    }
    private void CalculateFinalFireDamage()
    {
        FireDamage = 0;
        CurrentInventory.CurrentWeaponFireDamage = BluntDamage;
        CurrentAttackCard.CurrentAttackCard.FireDamage += FireDamage;
        FinalFireDamage = FireDamage;
    }
    private void CalculateFinalMagicDamage()
    {
        MagicDamage = 0;
        CurrentInventory.CurrentWeaponMagicDamage = MagicDamage;
        CurrentAttackCard.CurrentAttackCard.MagicDamage += MagicDamage;
        FinalMagicDamage = MagicDamage;
    }
    private void CalculateFinalHolyDamage()
    {
        HolyDamage = 0;
        CurrentInventory.CurrentWeaponHolyDamage = HolyDamage;
        CurrentAttackCard.CurrentAttackCard.HolyDamage += HolyDamage;
        FinalHolyDamage = HolyDamage;
    }
    private void CalculateFinalDarkDamage()
    {
        DarkDamage = 0;
        CurrentInventory.CurrentWeaponDarkDamage = DarkDamage;
        CurrentAttackCard.CurrentAttackCard.DarkDamage += DarkDamage;
        FinalDarkDamage = DarkDamage;
    }
    private void CalculateAllDamage()
    {
        CalculateFinalSlashingDamage();
        CalculateFinalFireDamage();
        CalculateFinalMagicDamage();
        CalculateFinalHolyDamage(); 
        CalculateFinalDarkDamage();
        CalculateFinalBluntDamage();
        CalculateFinalPiercingDamage();
    }



    public int TransmitDamageNumbers()
    {
        CalculateAllDamage();
        return FinalSlashingDamage;
        return FinalPiercingDamage;
        return FinalBluntDamage;
        return FinalFireDamage;
        return FinalMagicDamage;
        return FinalHolyDamage;
        return FinalDarkDamage;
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
