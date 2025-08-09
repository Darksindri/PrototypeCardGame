using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefenseCard : Card
{
    private void OnMouseDown()
    {
        if (CardHasBeenPlayed == false)
        {
            transform.position = Vector3.up * CardPostitionModifier;
            CardHasBeenPlayed = true;
            Deck.AvailableCardSlots[HandIndex] = null;
            Invoke("MoveToDiscardPile", CardDiscardWait);
        }
    }
    void MoveToDiscardPile()
    {
        Deck.DiscardPile.Add(this);
        gameObject.SetActive(false);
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
