using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public int CurrentWeaponSlashingDamage;
    public int CurrentWeaponPiercingDamage;
    public int CurrentWeaponBluntDamage;
    public int CurrentWeaponFireDamage;
    public int CurrentWeaponMagicDamage;
    public int CurrentWeaponHolyDamage;
    public int CurrentWeaponDarkDamage;
    public int CurrentWeaponBleedBuildup;
    public int CurrentWeaponPoisonBuldup;
    public Weapon CurrentWeapon;
    //public Shield CurrentShield;
    //public HeadWear CurrentHeadwear;
    //public BodyWear CurrentBodyWear;
    //public HandWear CurrentHandWear;
    //public LegWear CurrentLegWear;
    //public Accessory CurrentAccessory1;
    //public Acessory CurrentAccessory2;


    public void GetWeaponStats()
    {
        CurrentWeaponSlashingDamage = CurrentWeapon.WeaponSlashingDamage;
        CurrentWeaponPiercingDamage = CurrentWeapon.WeaponPiercingDamage;
        CurrentWeaponBluntDamage = CurrentWeapon.WeaponBluntDamage;
        CurrentWeaponFireDamage = CurrentWeapon.WeaponFireDamage;
        CurrentWeaponMagicDamage = CurrentWeapon.WeaponMagicDamage;
        CurrentWeaponHolyDamage = CurrentWeapon.WeaponHolyDamage;
        CurrentWeaponDarkDamage = CurrentWeapon.WeaponDarkDamage;
        CurrentWeaponBleedBuildup = CurrentWeapon.WeaponBleedApply;
        CurrentWeaponPoisonBuldup = CurrentWeapon.WeaponPoisonApply;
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
