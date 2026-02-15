using ShopList.ViewModels;
using ShopList.Services;

namespace ShopList.Pages;

public partial class ListsPage : ContentPage
{
    public ListsPage() : this(MauiProgram.ServiceProvider!.GetRequiredService<ListsViewModel>()) { }

    public ListsPage(ListsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as ListsViewModel)?.LoadListsCommand.Execute(null);
    }
}
