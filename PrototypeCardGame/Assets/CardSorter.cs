using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.UI;

public class CardSorter : MonoBehaviour
{
    private GridLayoutGroup GridLayoutGroup;
    private GameObject CardGrid;
    private int CardsInHand;
    private int SpacingAdder = -4;
    public List<GameObject> Cards;

    private void Awake()
    {
        GridLayoutGroup = GetComponent<GridLayoutGroup>();
    }

    public void UpdateCardOverlap()
    {
        GridLayoutGroup.spacing = new Vector2 (-4,0);
        SpacingAdder = -4;
        for (int i = 0;i < CardsInHand; i++)
        {
            SpacingAdder -= 3;
        }
        GridLayoutGroup.spacing = new Vector2 (SpacingAdder,0);
    }
    public void CountCardsInHand()
    {
        CardsInHand = 0;
        for(int i=0; i<Cards.Count;i++)
        {
            GameObject card = Cards[i];
                if (Cards[i].activeSelf == true)
            {
                CardsInHand++;
            }
        }
    }
    public void RenameCard(string NewCardName,int i)
    {
        Cards[i].GetComponent<CanvasCardScript>().RenameCard(NewCardName);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CountCardsInHand();
        UpdateCardOverlap();
    }
}
