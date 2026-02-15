using System.ComponentModel;
using SQLite;

namespace ShopList.Models;

[Table("shopping_list_items")]
public class ShoppingListItem : INotifyPropertyChanged
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int ListId { get; set; }

    [MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    public int Quantity { get; set; } = 1;

    private bool _isChecked;
    public bool IsChecked
    {
        get => _isChecked;
        set { _isChecked = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsChecked))); }
    }

    public int SortOrder { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;
}
