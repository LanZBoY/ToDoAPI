using ToDoAPI.Models;

namespace ToDoAPI.Services;

public interface ITodoService
{
    Task<List<Todo>> GetAllAsync();
    Task<Todo?> GetByIdAsync(int id);

    // 回傳值可以是 Todo (成功) 或 null (失敗/被阻擋)
    Task<Todo?> CreateAsync(Todo todo);

    Task<bool> UpdateAsync(int id, Todo todo);
    Task<bool> DeleteAsync(int id);
}