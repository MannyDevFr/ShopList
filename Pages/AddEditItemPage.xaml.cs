using ShopList.ViewModels;

namespace ShopList.Pages;

public partial class AddEditItemPage : ContentPage
{
    public AddEditItemPage() : this(MauiProgram.ServiceProvider!.GetRequiredService<AddEditItemViewModel>()) { }

    public AddEditItemPage(AddEditItemViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Title = (BindingContext as AddEditItemViewModel)?.IsEditing == true
            ? ShopList.Helpers.LocalizationHelper.EditItem
            : ShopList.Helpers.LocalizationHelper.AddItem;
    }
}
