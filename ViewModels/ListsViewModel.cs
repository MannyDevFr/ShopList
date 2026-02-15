using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Models;
using ShopList.Services;

namespace ShopList.ViewModels;

[QueryProperty(nameof(RefreshNeeded), "Refresh")]
public partial class ListsViewModel : ObservableObject
{
    private readonly IDataService _dataService;

    [ObservableProperty]
    private ObservableCollection<ShoppingList> lists = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private bool refreshNeeded;

    public ListsViewModel(IDataService dataService)
    {
        _dataService = dataService;
    }

    partial void OnRefreshNeededChanged(bool value)
    {
        if (value) _ = LoadListsAsync();
    }

    [RelayCommand]
    public async Task LoadListsAsync()
    {
        if (IsLoading) return;
        IsLoading = true;
        try
        {
            var items = await _dataService.GetAllListsAsync();
            Lists = new ObservableCollection<ShoppingList>(items);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddListAsync()
    {
        await Shell.Current.GoToAsync("AddEditList");
    }

    [RelayCommand]
    private async Task EditListAsync(ShoppingList list)
    {
        if (list == null) return;
        await Shell.Current.GoToAsync("AddEditList", new Dictionary<string, object> { ["List"] = list });
    }

    [RelayCommand]
    private async Task OpenListAsync(ShoppingList list)
    {
        if (list == null) return;
        await Shell.Current.GoToAsync("ListDetail", new Dictionary<string, object> { ["List"] = list });
    }

    [RelayCommand]
    private async Task DeleteListAsync(ShoppingList list)
    {
        if (list == null) return;
        var confirm = await Shell.Current.DisplayAlert(
            ShopList.Helpers.LocalizationHelper.Delete,
            ShopList.Helpers.LocalizationHelper.DeleteListConfirm,
            ShopList.Helpers.LocalizationHelper.Delete,
            ShopList.Helpers.LocalizationHelper.Cancel);
        if (confirm)
        {
            await _dataService.DeleteListAsync(list);
            Lists.Remove(list);
        }
    }
}
