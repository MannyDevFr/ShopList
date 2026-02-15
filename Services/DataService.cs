using SQLite;
using ShopList.Models;

namespace ShopList.Services;

public class DataService : IDataService
{
    private SQLiteAsyncConnection? _db;

    private async Task<SQLiteAsyncConnection> GetDbAsync()
    {
        if (_db != null) return _db;

        var path = Path.Combine(FileSystem.AppDataDirectory, "shoplist.db3");
        _db = new SQLiteAsyncConnection(path);
        await _db.CreateTableAsync<ShoppingList>();
        await _db.CreateTableAsync<ShoppingListItem>();
        return _db;
    }

    // Lists
    public async Task<IReadOnlyList<ShoppingList>> GetAllListsAsync()
    {
        var db = await GetDbAsync();
        return await db.Table<ShoppingList>().OrderByDescending(l => l.CreatedAt).ToListAsync();
    }

    public async Task<ShoppingList?> GetListByIdAsync(int id)
    {
        var db = await GetDbAsync();
        return await db.Table<ShoppingList>().FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<int> AddListAsync(ShoppingList list)
    {
        var db = await GetDbAsync();
        return await db.InsertAsync(list);
    }

    public async Task<int> UpdateListAsync(ShoppingList list)
    {
        var db = await GetDbAsync();
        return await db.UpdateAsync(list);
    }

    public async Task<int> DeleteListAsync(ShoppingList list)
    {
        var db = await GetDbAsync();
        var items = await db.Table<ShoppingListItem>().Where(i => i.ListId == list.Id).ToListAsync();
        foreach (var item in items)
            await db.DeleteAsync(item);
        return await db.DeleteAsync(list);
    }

    // Items
    public async Task<IReadOnlyList<ShoppingListItem>> GetItemsByListIdAsync(int listId)
    {
        var db = await GetDbAsync();
        return await db.Table<ShoppingListItem>().Where(i => i.ListId == listId).OrderBy(i => i.SortOrder).ThenBy(i => i.Id).ToListAsync();
    }

    public async Task<ShoppingListItem?> GetItemByIdAsync(int id)
    {
        var db = await GetDbAsync();
        return await db.Table<ShoppingListItem>().FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<int> AddItemAsync(ShoppingListItem item)
    {
        var db = await GetDbAsync();
        var items = await db.Table<ShoppingListItem>().Where(i => i.ListId == item.ListId).ToListAsync();
        var maxOrder = items.Count > 0 ? items.Max(i => i.SortOrder) : 0;
        item.SortOrder = maxOrder + 1;
        return await db.InsertAsync(item);
    }

    public async Task<int> UpdateItemAsync(ShoppingListItem item)
    {
        var db = await GetDbAsync();
        return await db.UpdateAsync(item);
    }

    public async Task<int> DeleteItemAsync(ShoppingListItem item)
    {
        var db = await GetDbAsync();
        return await db.DeleteAsync(item);
    }
}
