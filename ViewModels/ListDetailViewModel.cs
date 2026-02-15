using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Models;
using ShopList.Services;

namespace ShopList.ViewModels;

[QueryProperty(nameof(List), "List")]
public partial class ListDetailViewModel : ObservableObject
{
    private readonly IDataService _dataService;

    [ObservableProperty]
    private ShoppingList? list;

    [ObservableProperty]
    private ObservableCollection<ShoppingListItem> items = [];

    [ObservableProperty]
    private bool isLoading;

    public ListDetailViewModel(IDataService dataService)
    {
        _dataService = dataService;
    }

    partial void OnListChanged(ShoppingList? value)
    {
        if (value != null) _ = LoadItemsAsync();
    }

    [RelayCommand]
    public async Task LoadItemsAsync()
    {
        if (List == null || IsLoading) return;
        IsLoading = true;
        try
        {
            var list = await _dataService.GetItemsByListIdAsync(List.Id);
            Items = new ObservableCollection<ShoppingListItem>(list);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddItemAsync()
    {
        if (List == null) return;
        await Shell.Current.GoToAsync("AddEditItem", new Dictionary<string, object> { ["List"] = List });
    }

    [RelayCommand]
    private async Task EditItemAsync(ShoppingListItem item)
    {
        if (item == null || List == null) return;
        await Shell.Current.GoToAsync("AddEditItem", new Dictionary<string, object> { ["List"] = List, ["Item"] = item });
    }

    [RelayCommand]
    private async Task ToggleItemAsync(ShoppingListItem item)
    {
        if (item == null) return;
        item.IsChecked = !item.IsChecked;
        await _dataService.UpdateItemAsync(item);
    }

    [RelayCommand]
    private async Task DeleteItemAsync(ShoppingListItem item)
    {
        if (item == null) return;
        var confirm = await Shell.Current.DisplayAlert(
            ShopList.Helpers.LocalizationHelper.Delete,
            ShopList.Helpers.LocalizationHelper.DeleteItemConfirm,
            ShopList.Helpers.LocalizationHelper.Delete,
            ShopList.Helpers.LocalizationHelper.Cancel);
        if (confirm)
        {
            await _dataService.DeleteItemAsync(item);
            Items.Remove(item);
        }
    }
}
