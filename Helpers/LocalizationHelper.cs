using System.Globalization;
using System.Resources;

namespace ShopList.Helpers;

public static class LocalizationHelper
{
    private static readonly ResourceManager _res = new("ShopList.Resources.Strings.AppResources", typeof(LocalizationHelper).Assembly);

    public static CultureInfo CurrentCulture { get; private set; } = CultureInfo.CurrentUICulture;

    public static void SetCulture(string cultureName)
    {
        var culture = new CultureInfo(cultureName);
        CurrentCulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }

    public static string GetString(string key)
    {
        return _res.GetString(key, CurrentCulture) ?? key;
    }

    public static string AppTitle => GetString("AppTitle");
    public static string Lists => GetString("Lists");
    public static string AddList => GetString("AddList");
    public static string EditList => GetString("EditList");
    public static string ListName => GetString("ListName");
    public static string Save => GetString("Save");
    public static string Cancel => GetString("Cancel");
    public static string Delete => GetString("Delete");
    public static string Items => GetString("Items");
    public static string AddItem => GetString("AddItem");
    public static string EditItem => GetString("EditItem");
    public static string ItemName => GetString("ItemName");
    public static string Quantity => GetString("Quantity");
    public static string NoLists => GetString("NoLists");
    public static string NoItems => GetString("NoItems");
    public static string DeleteListConfirm => GetString("DeleteListConfirm");
    public static string DeleteItemConfirm => GetString("DeleteItemConfirm");
    public static string Language => GetString("Language");
}
