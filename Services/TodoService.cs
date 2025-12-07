using Microsoft.EntityFrameworkCore;
using ToDoAPI.Data;
using ToDoAPI.Models;

namespace ToDoAPI.Services;

public class TodoService : ITodoService
{
    private readonly TodoDb _db;

    // 建構子注入 DbContext
    public TodoService(TodoDb db)
    {
        _db = db;
    }

    public async Task<List<Todo>> GetAllAsync()
    {
        return await _db.Todos.ToListAsync();
    }

    public async Task<Todo?> GetByIdAsync(int id)
    {
        return await _db.Todos.FindAsync(id);
    }

    public async Task<Todo?> CreateAsync(Todo todo)
    {
        // 🌟 商業邏輯放在這裡！
        if (todo.Name?.ToLower() == "sleep")
        {
            // 拒絕新增，回傳 null 代表失敗
            // (實務上通常會拋出 Exception 或回傳 Result Pattern，這裡先簡單處理)
            return null;
        }

        _db.Todos.Add(todo);
        await _db.SaveChangesAsync();
        return todo;
    }

    public async Task<bool> UpdateAsync(int id, Todo inputTodo)
    {
        var existingTodo = await _db.Todos.FindAsync(id);
        if (existingTodo is null) return false;

        existingTodo.Name = inputTodo.Name;
        existingTodo.IsComplete = inputTodo.IsComplete;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo is null) return false;

        _db.Todos.Remove(todo);
        await _db.SaveChangesAsync();
        return true;
    }
}