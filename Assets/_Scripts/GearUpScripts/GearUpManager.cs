using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = System.Random;

public class GearUpManager : MonoBehaviour
{
    [SerializeField] private ItemTier[] itemTiers;
    [SerializeField] private Button confirmButton;
    
    private readonly Random random = new ();

    private void Awake()
    {
        confirmButton.onClick.AddListener(ConfirmItems);
        foreach (ItemTier tier in itemTiers)
        {
            tier.WakeUp();
            tier.itemIndex = random.Next(0, tier.choices.Length);
            tier.UpdateUI();
        }
    }

    private void ConfirmItems()
    {
        bool allCorrect = true;
        foreach (ItemTier tier in itemTiers)
        {
            tier.ShowFeedback();
            allCorrect &= tier.IsCorrect;
        }

        if (allCorrect)
            SceneManager.LoadScene("OverWorld");
    }

    [Serializable]
    private class ItemTier
    {
        private static readonly Color ChangeColor = new Color32(94, 24, 22, 255);

        [Tooltip("This string has no particular code purpose, mostly to keep overview from the editor.")]
        public string tierTitle;
        //CORRECT ITEM IS AT INDEX 0:
        public Item[] choices;
        
        [Space(5)]
        [Header("SEPARATE VARIABLES")]
        [NonSerialized] public int itemIndex = 0;
        public TMP_Text itemTitle;
        public TMP_Text categoryTitle;
        public Image renderer;
        public Button nextButton, previousButton;
        public bool IsCorrect => itemIndex == 0;

        private string categoryName;
        private Color categoryColor;
        private bool feedbackShown;

        public void WakeUp()
        {
            categoryName = categoryTitle.text;
            categoryColor = categoryTitle.color;
            nextButton.onClick.AddListener(delegate { ChangeItem(1); });
            previousButton.onClick.AddListener(delegate { ChangeItem(-1); });
        }

        public void ShowFeedback()
        {
            feedbackShown = true;
            RefreshFeedback();
        }

        private void RefreshFeedback()
        {
            bool needsChange = feedbackShown && !IsCorrect;
            categoryTitle.text = needsChange ? categoryName + ": change" : categoryName;
            categoryTitle.color = needsChange ? ChangeColor : categoryColor;
        }

        private void ChangeItem(int indexChange)
        {
            itemIndex += indexChange;
            if (itemIndex < 0)
                itemIndex = choices.Length - 1;
            if (itemIndex >= choices.Length)
                itemIndex = 0;
            UpdateUI();
        }

        public void UpdateUI()
        {
            if (itemTitle is not null)
                itemTitle.text = choices[itemIndex].name;
            if (renderer is not null)
            {
                renderer.sprite = choices[itemIndex].sprite;
                renderer.color = renderer.sprite == null ? Color.clear : Color.white;
            }
            if (feedbackShown)
                RefreshFeedback();
        }
    }

    [Serializable]
    private class Item
    {
        public string name;
        public Sprite sprite;
    }
}
