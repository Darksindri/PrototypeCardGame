using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCharacter : MonoBehaviour
{
    public int EnemyMaxLifePoints;
    public int EnemyCurrentLifePoints;
    public int EnemySwingStrength;
    public int EnemyMovementSpeed;
    public int EnemySlashingDefense;
    public int EnemyPiercingDefense;
    public int EnemyBluntDefense;
    public int EnemyFireDefense;
    public int EnemyMagicDefense;
    public int EnemyHolyDefense;
    public int EnemyDarkDefense;
    public int EnemyPoisonResist = 100;
    public int EnemyBleedResist = 100;
    public int CurrentBleedBuildup = 0;
    public int CurrentPoisonBuildup = 0;
    private int HowManyAttacksMin;
    private int HowManyAttacksMax;
    private float DeathAnimationTimer;
    public bool EnemyLookingLeft;
    // public RigidBody2D EnemyRigidbody;
    // public BoxCollider2D AttackHitbox;

    private void CalculateDamage(int DamageRecived, int DamageBlocked)
    {

    }

    public void TakeDamage()
    {
        return;
    }

    private void EnemyDeath()
    {
        if (EnemyCurrentLifePoints <= 0)
        {
            // Death Animation should play and Gameobject should get deleted after that. Meanwhile Hitboxes should get Deleted.
            Debug.Log("Death not Set yet.");
            // Play Death Animation
            // Delete Enemy from Scene
            // Wait for how ever long DeathAnimationTimer and Delete this Gameobject afterwards.
        }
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
