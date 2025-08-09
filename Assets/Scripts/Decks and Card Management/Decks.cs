using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Decks : MonoBehaviour
{
    public Text MoveDeckSize;
    public Text AttackDeckSize;
    public Text DefenseDeckSize;
    public Text SpellDeckSize;
    public Card[] AvailableCardSlots;
    public Transform[] CardSlots;
    public List<MoveCard> MoveDeck = new List<MoveCard>();
    public List<AttackCard> AttackDeck = new List<AttackCard>();
    public List<DefenseCard> DefenseDeck = new List<DefenseCard>();
    public List<SpellCard> SpellDeck = new List<SpellCard>();
    public List<Card> DiscardPile = new List<Card>();
    public GameObject EmptyCard;
    public PlayerStats PlayerStats;
    public CardSorter CardSorter;


    public void DrawMoveCard()
    {
        if (MoveDeck.Count >= 1) 
        {
            MoveCard RandMoveCard = MoveDeck[Random.Range(0, MoveDeck.Count)];
            
            for(int i = 0; i < AvailableCardSlots.Length; i++)
            {
                if (CardSorter.Cards[i] == null)
                {
                    CardSorter.Cards[i].SetActive(true);
                    CardSorter.RenameCard(RandMoveCard.CardName, i);
                }
            }
        }
    }
    public void DrawAttackCard()
    {
        if (AttackDeck.Count >= 1)
        {
            AttackCard RandAttackCard = AttackDeck[Random.Range(0, AttackDeck.Count)];

            for (int i = 0; i< AvailableCardSlots.Length;i++)
            {
                if (AvailableCardSlots[i] == null)
                {
                    RandAttackCard.gameObject.SetActive(true);
                    RandAttackCard.HandIndex = i;
                    Vector3 pos = CardSlots[i].position;
                    RandAttackCard.transform.position = new Vector3(pos.x, pos.y, pos.z);
                    RandAttackCard.CardHasBeenPlayed = false;
                    AvailableCardSlots[i] = RandAttackCard;
                    AttackDeck.Remove(RandAttackCard);
                    return;
                }
            }
        }
    }
    public void DrawDefenseCard()
    {
        if (DefenseDeck.Count >= 1)
        {
            DefenseCard RandDefenseCard = DefenseDeck[Random.Range(0, DefenseDeck.Count)];

            for (int i = 0; i< AvailableCardSlots.Length; i++)
            {
                if (AvailableCardSlots[i] == null)
                {
                    RandDefenseCard.gameObject.SetActive(true);
                    RandDefenseCard.HandIndex = i;
                    Vector3 pos = CardSlots[i].position;
                    RandDefenseCard.transform.position = new Vector3(pos.x, pos.y, pos.z);
                    RandDefenseCard.CardHasBeenPlayed = false;
                    AvailableCardSlots[i] = RandDefenseCard;
                    DefenseDeck.Remove(RandDefenseCard);
                    return;
                }
            }
        }
    }
    public void DrawSpellCard()
    {
        if(SpellDeck.Count >= 1)
        {
            SpellCard RandSpellCard = SpellDeck[Random.Range(0, SpellDeck.Count)];
            for(int i = 0;i< AvailableCardSlots.Length; i++)
            {
                if (!AvailableCardSlots[i])
                {
                    RandSpellCard.gameObject.SetActive(true);
                    RandSpellCard.HandIndex = i;
                    Vector3 pos = CardSlots[i].position;
                    RandSpellCard.transform.position = new Vector3(pos.x, pos.y, pos.z);
                    RandSpellCard.CardHasBeenPlayed = false;
                    AvailableCardSlots[i] = RandSpellCard;
                    SpellDeck.Remove(RandSpellCard);
                    return;
                }
            }
        }
    }
    public void OnNewRound()
    {
        int MoveCardCount = PlayerStats.MoveDrawCounter;
        int AttackCardCount = PlayerStats.AttackDrawCounter;
        int BlockCardCount = PlayerStats.BlockDrawCounter;
        int SpellCardCount = PlayerStats.SpellDrawCounter;
        for(int i = 0; i< MoveCardCount; i++)
        {
            DrawMoveCard();
        }
        for (int i = 0; i < AttackCardCount; i++)
        {
            DrawAttackCard();
        }
        for (int i = 0; i < BlockCardCount; i++)
        {
            DrawDefenseCard();
        }
        for (int i = 0; i < SpellCardCount; i++)
        {
            DrawSpellCard();
        }
    }
    public void UpdateDeckSize()
    {
        // AttackDeckSize.text = AttackDeck.Count.ToString();
        // MoveDeckSize.text = MoveDeck.Count.ToString();
        // DefenseDeckSize.text = DefenseDeck.Count.ToString();
        // SpellDeckSize.text = SpellDeck.Count.ToString();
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
