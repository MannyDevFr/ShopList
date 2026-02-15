using ShopList.ViewModels;

namespace ShopList.Pages;

public partial class ListDetailPage : ContentPage
{
    public ListDetailPage() : this(MauiProgram.ServiceProvider!.GetRequiredService<ListDetailViewModel>()) { }

    public ListDetailPage(ListDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ListDetailViewModel vm && vm.List != null)
            Title = vm.List.Name;
    }
}
