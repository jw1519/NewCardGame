using System.Collections.Generic;
using UnityEngine;
using Card;
using Character;
using Item;
using static Card.CardPack;
using System;

public class ShopManager : MonoBehaviour
{
    public static ShopManager instance;
    SetCharacterUI characterUI;

    [Header("Amounts")]
    public int maxCardPackAmount;
    public int maxItemAmount;

    [Header("Lists")]
    public List<BaseItem> items;
    public List<BaseCard> cards;

    [Header("Parent Transforms")]
    public Transform itemParent;
    public Transform cardPackParent;
    public Transform cardParent;

    public Transform continueButton;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }
    // Load all cards and items from resources folder into the lists
    private void Start()
    {
        BaseCard[] allCards = Resources.LoadAll<BaseCard>("CardSO");
        cards.AddRange(allCards);

        BaseItem[] allItems = Resources.LoadAll<BaseItem>("ItemSO");
        items.AddRange(allItems);
    }
    public void SetUpShop()
    {
        for (int i = 0; i < maxCardPackAmount; i++ )
        {
            GameObject instance = CardPackFactory.instance.CreateCardPack(GetRandomEnumValue<CardPackType>());
            instance.transform.SetParent(cardPackParent, false);
        }
        for (int i = 0; i < maxItemAmount; i++)
        {
            GameObject instance = ItemFactory.instance.CreateItem(items[UnityEngine.Random.Range(0, items.Count)]);
            instance.transform.SetParent(itemParent, false);
            instance.GetComponent<SetItemUI>().item.characterUI = AssetManager.Instance.GetAsset("Player").GetComponent<SetCharacterUI>();
        }
    }
    public CardPackType GetRandomEnumValue<Action>()
    {
        Array enumvalues = Enum.GetValues(typeof(CardPackType)); // gets all posable values for the enum
        return (CardPackType)enumvalues.GetValue(UnityEngine.Random.Range(0, enumvalues.Length)); //randomly selcts on of the actions from the enum and returns it
    }
    public void ClearShop()
    {
        foreach (Transform child in itemParent)
        {
            Destroy(child.gameObject);
        }
        foreach (Transform child in cardPackParent)
        {
            Destroy(child.gameObject);
        }
    }
    public void OpenCardPack(int amountOfCards)
    {
        for (int i = 0; i <= amountOfCards; i++)
        {
            int random = UnityEngine.Random.Range(0, cards.Count);
            GameObject instance = AssetManager.Instance.GetAsset("CardFactory").GetComponent<CardFactory>().CreateCard(cards[random]);

            instance.GetComponent<Hover>().enabled = false;
            instance.transform.SetParent(cardParent, false);
            instance.AddComponent<CardSelect>();
        }
        cardParent.gameObject.SetActive(true);
        continueButton.gameObject.SetActive(true);
    }
    public void CardSelected()
    {
        foreach (Transform child in cardParent)
        {
            Destroy(child.gameObject);
        }
        cardParent.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(false);
    }

    PlayerStatsPanel playerStatsPanel;
    public bool CanBuy(int cost)
    {
        if (characterUI == null)
        {
            characterUI = AssetManager.Instance.GetAsset("Player").GetComponent<SetCharacterUI>();
        }
        if (characterUI.character.gold >= cost)
        {
            characterUI.character.gold -= cost;
            characterUI.UpdateGoldUI();
            return true;
        }
        Debug.Log("not enough gold");
        return false;
    }
    public bool ItemCanBeBought(int cost)
    {
        if (playerStatsPanel == null)
        {
            playerStatsPanel = AssetManager.Instance.GetAsset("UIManager").GetComponent<UIManager>().GetPanel("PlayerStatsPanel").GetComponent<PlayerStatsPanel>();
        }
        if (playerStatsPanel.maxItemAmount == playerStatsPanel.itemContainer.childCount)
        {
            return false;
        }
        if (CanBuy(cost))
        {
            return true;
        }
        return false;
    }
}
