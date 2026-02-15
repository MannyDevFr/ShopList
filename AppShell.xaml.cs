using ShopList.Pages;

namespace ShopList;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute("ListDetail", typeof(ListDetailPage));
		Routing.RegisterRoute("AddEditList", typeof(AddEditListPage));
		Routing.RegisterRoute("AddEditItem", typeof(AddEditItemPage));
	}
}
