using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(FruitManager))]


public class FruitManagerUI : MonoBehaviour
{
    [Header("Element")]
    [SerializeField] private TextMeshProUGUI nextFruitText;
    [SerializeField] private Image nextFruitImage;
    private FruitManager fruitManager;
    
    // Start is called before the first frame update
    void Start()
    {
        fruitManager = GetComponent<FruitManager>();
    }

    // Update is called once per frame
    void Update()
    {
        nextFruitText.text = fruitManager.GetNextFruitName();
        nextFruitImage.sprite = fruitManager.GetNextFruitImage();
    }
}
