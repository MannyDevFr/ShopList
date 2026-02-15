using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Models;
using ShopList.Services;

namespace ShopList.ViewModels;

[QueryProperty(nameof(List), "List")]
[QueryProperty(nameof(Item), "Item")]
public partial class AddEditItemViewModel : ObservableObject
{
    private readonly IDataService _dataService;

    [ObservableProperty]
    private ShoppingList? list;

    [ObservableProperty]
    private ShoppingListItem? item;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private int quantity = 1;

    [ObservableProperty]
    private string quantityText = "1";

    [ObservableProperty]
    private bool isEditing;

    public AddEditItemViewModel(IDataService dataService)
    {
        _dataService = dataService;
    }

    partial void OnListChanged(ShoppingList? value)
    {
        if (value != null && Item == null) Name = string.Empty;
    }

    partial void OnItemChanged(ShoppingListItem? value)
    {
        IsEditing = value != null;
        if (value != null)
        {
            Name = value.Name;
            Quantity = value.Quantity;
            QuantityText = value.Quantity.ToString();
        }
        else
        {
            QuantityText = "1";
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (List == null || string.IsNullOrWhiteSpace(Name))
        {
            await Shell.Current.DisplayAlert("", ShopList.Helpers.LocalizationHelper.ItemName + "?", "OK");
            return;
        }

        var qty = int.TryParse(QuantityText, out var n) ? Math.Max(1, n) : 1;

        if (Item != null)
        {
            Item.Name = Name.Trim();
            Item.Quantity = qty;
            await _dataService.UpdateItemAsync(Item);
        }
        else
        {
            var newItem = new ShoppingListItem
            {
                ListId = List.Id,
                Name = Name.Trim(),
                Quantity = qty
            };
            await _dataService.AddItemAsync(newItem);
        }

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
