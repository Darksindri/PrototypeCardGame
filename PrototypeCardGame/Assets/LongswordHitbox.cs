using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LongswordHitbox : MonoBehaviour
{
    public BoxCollider2D AttackHitbox;
    public float HitboxActivateTimer = 0.2f;
    public float HitboxDeactivateTimer = 0.2f;
    private bool LookingRight;


    public void DoAttack(float SwordLength, float SwordWidth, float PosX, float PosY)
    {
        AttackHitbox.transform.localScale = new Vector2(SwordLength, SwordWidth);
        AttackHitbox.transform.localPosition = new Vector2(PosX, PosY);
        Invoke("ActivateHitbox", HitboxActivateTimer);
        Invoke("DeactivateHitbox", HitboxDeactivateTimer);
    }
    public void ActivateHitbox()
    {
        AttackHitbox.gameObject.SetActive(true);
    }
    public void DeactivateHitbox()
    {
        AttackHitbox.gameObject.SetActive(false);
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
