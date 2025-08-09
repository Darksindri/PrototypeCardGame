using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class DoMovements : MonoBehaviour
{
    public List<int> CardMemory;
    public MoveScript Movement;
    public int ListCounter = 0;
    public Rigidbody2D Rigidbody;
    public float JumpWait = 0.5f;
    public float MoveWait = 0.5f;
    private bool RoundDisabler;
    private int JumpCounter;
    private int MoveLeftCounter;
    private int MoveRightCounter;



    public void SaveCard(int CardID)
    {
        CardMemory.Add(CardID);
    }

    public void JumpCard()
    {
        SaveCard(1);
    }

    public void MoveLeftCard()
    {
        SaveCard(2);
    }

    public void MoveRightCard()
    {
        SaveCard(3);
    }

    IEnumerator Fade(List<int> CurrentList)
    {
        RoundDisabler = true;
        for (int i = 0; i < CurrentList.Count; i++)
        {
            if (CurrentList[i] == 1) {
                Movement.Jump();
                yield return new WaitForSeconds(JumpWait); // Zeit anpassen!
            }
            if (CurrentList[i] == 2)
            {
                Movement.MoveLeft();
                yield return new WaitForSeconds(MoveWait);
            }
            if (CurrentList[i] == 3)
            {
                Movement.MoveRight();
                yield return new WaitForSeconds(MoveWait);
            }
        }
        RoundDisabler = false;
    }

    public void ActivateCard()
    {
        if(RoundDisabler)
        {
            return;
        }
        List<int> currentMemory = new List<int>();
        for (int i = 0; i < CardMemory.Count; i++)
        {
            currentMemory.Add(CardMemory[i]);
       }
        StartCoroutine(Fade(currentMemory));
        CardMemory.Clear();
    }


    void Start()
    {
        CardMemory = new List<int>();
        
    }

    void Update()
    {
        ListCounter = CardMemory.Count;
    }
}