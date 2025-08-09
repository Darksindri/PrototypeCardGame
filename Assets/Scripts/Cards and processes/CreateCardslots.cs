using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CreateCardslots : MonoBehaviour
 {
    public Transform[] CardSlotsPrefab;
    public Decks Deck;
    public GameObject PrefabCard;

    public void CreateCardSlot(int index)
    { 
        if (PrefabCard != null)
        {
            GameObject newCardSlot = Instantiate(PrefabCard, CardSlotsPrefab[index]); 
        }
    }
    public void DeleteCardSlot()
    {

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
