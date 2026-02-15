using ShopList.Models;

namespace ShopList.Services;

public interface IDataService
{
    // Lists
    Task<IReadOnlyList<ShoppingList>> GetAllListsAsync();
    Task<ShoppingList?> GetListByIdAsync(int id);
    Task<int> AddListAsync(ShoppingList list);
    Task<int> UpdateListAsync(ShoppingList list);
    Task<int> DeleteListAsync(ShoppingList list);

    // Items
    Task<IReadOnlyList<ShoppingListItem>> GetItemsByListIdAsync(int listId);
    Task<ShoppingListItem?> GetItemByIdAsync(int id);
    Task<int> AddItemAsync(ShoppingListItem item);
    Task<int> UpdateItemAsync(ShoppingListItem item);
    Task<int> DeleteItemAsync(ShoppingListItem item);
}
