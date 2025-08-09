using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CanvasCardScript : MonoBehaviour
{
    public GameObject CardName;
    public GameObject CardCost;
    public GameObject CardArt;
    public GameObject CardDescription;

    public void RenameCard(string NameOfCard)
    {
        TextMeshPro TempTextMesh = CardName.GetComponent<TextMeshPro>();
        TempTextMesh.text = NameOfCard; 
    }
    public void ChangeCardDescription(string NewCardDescription)
    {
        TextMeshPro TempTextMesh = CardDescription.GetComponent<TextMeshPro>();
        TempTextMesh.text = NewCardDescription;
    }
    public void ChangeCardCost(string NewCardCost)
    {
        TextMeshPro TempTextMesh = CardCost.GetComponent<TextMeshPro>();
        TempTextMesh.text = NewCardCost;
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
