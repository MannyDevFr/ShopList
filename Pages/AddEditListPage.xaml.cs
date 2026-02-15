using ShopList.ViewModels;

namespace ShopList.Pages;

public partial class AddEditListPage : ContentPage
{
    public AddEditListPage() : this(MauiProgram.ServiceProvider!.GetRequiredService<AddEditListViewModel>()) { }

    public AddEditListPage(AddEditListViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Title = (BindingContext as AddEditListViewModel)?.IsEditing == true
            ? ShopList.Helpers.LocalizationHelper.EditList
            : ShopList.Helpers.LocalizationHelper.AddList;
    }
}
