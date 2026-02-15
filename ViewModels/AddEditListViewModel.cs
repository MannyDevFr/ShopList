using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Models;
using ShopList.Services;

namespace ShopList.ViewModels;

[QueryProperty(nameof(List), "List")]
public partial class AddEditListViewModel : ObservableObject
{
    private readonly IDataService _dataService;

    [ObservableProperty]
    private ShoppingList? list;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private bool isEditing;

    public AddEditListViewModel(IDataService dataService)
    {
        _dataService = dataService;
    }

    partial void OnListChanged(ShoppingList? value)
    {
        IsEditing = value != null;
        Name = value?.Name ?? string.Empty;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await Shell.Current.DisplayAlert("", ShopList.Helpers.LocalizationHelper.ListName + "?", "OK");
            return;
        }

        if (List != null)
        {
            List.Name = Name.Trim();
            await _dataService.UpdateListAsync(List);
        }
        else
        {
            var newList = new ShoppingList { Name = Name.Trim() };
            await _dataService.AddListAsync(newList);
        }

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
