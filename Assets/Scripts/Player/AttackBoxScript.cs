using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackBoxScript : MonoBehaviour
{
    private BoxCollider2D PlayerAttackHitBox;
    private float PlayerAttackBoxHeight;
    private float PlayerAttackBoxWidth;
    private float PlayerAttackBoxOffsetX;
    private float PlayerAttackBoxOffsetY;
    private float PlayerAttackBoxDuration;
    


    private void UpdateHitbox(float Height, float Width, float OffsetX, float OffsetY)
    {
        PlayerAttackHitBox.size.Set(Height, Width);
        PlayerAttackHitBox.offset.Set(OffsetX, OffsetY);
        PlayerAttackHitBox.isTrigger = true;
    }
    IEnumerator PlayerAttackBoxActivation(float timer)
    {
        PlayerAttackHitBox.enabled = true;
        yield return new WaitForSeconds(timer);
        PlayerAttackHitBox.enabled = false;
     } 

    public void PlayerAttackBoxActivation(float Height,float Width,float OffsetX, float OffsetY, float timer)
    {
        PlayerAttackBoxHeight = Height;
        PlayerAttackBoxWidth = Width;
        PlayerAttackBoxOffsetX = OffsetX;
        PlayerAttackBoxOffsetY = OffsetY;
        UpdateHitbox (PlayerAttackBoxHeight, PlayerAttackBoxWidth, PlayerAttackBoxOffsetX, PlayerAttackBoxOffsetY);
        PlayerAttackBoxActivation(timer);
        return;
    }

    public void AttackBoxTrigger(Collider2D Enemy)
    {
        EnemyCharacter HitEnemy = Enemy.GetComponent<EnemyCharacter>();
        if (HitEnemy != null)
        {
            //HitEnemy.TakeDamage();
            return;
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
