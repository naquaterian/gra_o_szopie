using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

//trzeba bedzie wrzucac wszystkie recipe do assets->resources->crafting_recipes

public class CraftingUI : MonoBehaviour
{
    [Header("Logika gry")]
    [SerializeField] private SimpleInventory inventory;

    [Header("Lista receptur (lewa strona)")]
    [SerializeField] private Transform recipeListContent;
    [SerializeField] private GameObject recipeButtonPrefab;

    [Header("Panel szczegółów (prawa strona)")]
    [SerializeField] private TextMeshProUGUI resultNameText;
    [SerializeField] private Transform ingredientsContainer;
    [SerializeField] private GameObject ingredientRowPrefab;
    [SerializeField] private Button craftButton;

    private CraftingSystem crsys;
    private CraftingRecipe selectedRecipe;
    private List<CraftingRecipe> listarecipe;

    private void Awake()
    {
        crsys = new CraftingSystem(inventory);
        listarecipe = new List<CraftingRecipe>(Resources.LoadAll<CraftingRecipe>("crafting_recipes"));
    }

    private void Start()
    {
        PopulateRecipeList();
        craftButton.onClick.AddListener(OnCraftClicked);

        if (listarecipe != null && listarecipe.Count > 0)
        {
            SelectRecipe(listarecipe[0]);
        }
    }

    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.OnChanged += RefreshUI;
        }

        RefreshUI();
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnChanged -= RefreshUI;
        }
    }

    private void PopulateRecipeList()
    {
        foreach (Transform child in recipeListContent)
        {
            Destroy(child.gameObject);
        }

        if (listarecipe == null) return;

        foreach (var recipe in listarecipe)
        {
            GameObject btnObj = Instantiate(recipeButtonPrefab, recipeListContent);
            btnObj.GetComponentInChildren<TextMeshProUGUI>().text = recipe.ResultItem.itemName;

            CraftingRecipe current = recipe;
            btnObj.GetComponent<Button>().onClick.AddListener(() => SelectRecipe(current));
        }
    }

    public void SelectRecipe(CraftingRecipe recipe)
    {
        if (recipe == null) return;

        selectedRecipe = recipe;
        resultNameText.text = $"Wynik: {recipe.ResultItem.itemName} (x{recipe.resultAmount})";

        foreach (Transform child in ingredientsContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (var ingredient in recipe.RequiredItems)
        {
            GameObject row = Instantiate(ingredientRowPrefab, ingredientsContainer);
            int owned = inventory.GetAmount(ingredient.Item);

            Image iconImage = row.GetComponentInChildren<Image>();
            if (iconImage != null)
            {
                iconImage.sprite = ingredient.Item.icon;
            }

            TextMeshProUGUI text = row.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                text.text = $"{ingredient.Item.itemName}: {owned} / {ingredient.Amount}";
                text.color = owned >= ingredient.Amount ? Color.white : Color.red;
            }
        }

        craftButton.interactable = crsys.CanCraft(recipe);
    }

    private void OnCraftClicked()
    {
        if (selectedRecipe == null) return;

        if (crsys.Craft(selectedRecipe))
        {
            RefreshUI();
        }
    }

    private void RefreshUI()
    {
        if (selectedRecipe != null && crsys != null)
        {
            SelectRecipe(selectedRecipe);
        }
    }
}
