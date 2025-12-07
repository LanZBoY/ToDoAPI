
using Microsoft.EntityFrameworkCore;
using ToDoAPI.Data;
using ToDoAPI.Models;
using ToDoAPI.Services;

namespace ToDoAPI.Endpoints;


public static class ToDoEnpoints
{
    public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        // 建立一個群組，所有路徑前面都會自動加上 /todoitems
        var group = app.MapGroup("/todoitems").WithTags("Todos");

        group.MapGet("/", GetAllTodos);
        group.MapGet("/{id}", GetTodoById);
        group.MapPost("/", CreateTodo);
        group.MapPut("/{id}", UpdateTodo);
        group.MapDelete("/{id}", DeleteTodo);
    }


    static async Task<IResult> GetAllTodos(ITodoService service)
    {
        var todos = await service.GetAllAsync();

        return Results.Ok(todos);
    }

    static async Task<IResult> GetTodoById(int id, ITodoService service)
    {
        var todo = await service.GetByIdAsync(id);

        return Results.Ok(todo);
    }

    static async Task<IResult> CreateTodo(Todo todo, ITodoService service)
    {
        var create = await service.CreateAsync(todo);

        if (create is null)
        {
            return Results.BadRequest("不能偷懶！名稱不能是 sleep");
        }
        return Results.Created($"/todoitems/{create.Id}", create);
    }

    static async Task<IResult> UpdateTodo(int id, Todo inputTodo, ITodoService service)
    {
        await service.UpdateAsync(id, inputTodo);
        return Results.NoContent();
    }

    static async Task<IResult> DeleteTodo(int id, ITodoService service)
    {
        await service.DeleteAsync(id);
        return Results.NotFound();
    }
}