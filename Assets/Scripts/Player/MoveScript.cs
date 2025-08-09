using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveScript : MonoBehaviour
{
    public Rigidbody2D ThisRigidBody;
    public float MovementSpeed;
    public float JumpHeight;
    public SpriteRenderer MySprite;
    [SerializeField] private Vector2 Vec;


        


    public void Jump()
    {
        ThisRigidBody.velocity = new Vector2(0,1) * JumpHeight;
    }
    public void MoveLeft()
    {
        if (MySprite.flipX == true)
        {
            MySprite.flipX = false;
        }
        ThisRigidBody.velocity = Vector2.left * MovementSpeed;
    }
    public void MoveRight()
    {
        if (MySprite.flipX == false)
        {
            MySprite.flipX = true;
        }
        ThisRigidBody.velocity = Vector2.right * MovementSpeed;
    }





    void Start()
    {
        MySprite.flipX = false;
        Vec = new Vector2(0,0);
    }
    





    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true)
        {
            Jump();
        }
        if (Input.GetKeyDown(KeyCode.A) == true)
        {
            MoveLeft();
        }
        if (Input.GetKeyDown(KeyCode.D) == true)
        {
            MoveRight();
        }

    }
}