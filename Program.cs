using Microsoft.EntityFrameworkCore;
using ToDoAPI.Endpoints;
using Microsoft.OpenApi;
using ToDoAPI.Data;
using ToDoAPI.Services;


var builder = WebApplication.CreateBuilder(args);

// --- 1. 註冊服務 (DI Container) ---

// 設定 Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My Todo API", Version = "v1" });
});

// 設定 EF Core 與 MSSQL 連線
// 注意："DefaultConnection" 對應 appsettings.json 中的設定
builder.Services.AddDbContext<TodoDb>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        )
    );

builder.Services.AddScoped<ITodoService, TodoService>();

var app = builder.Build();

// --- 2. 設定 HTTP Request Pipeline (Middleware) ---

// 開啟 Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 3. 註冊路由
// 呼叫我們剛剛寫的擴充方法
app.MapTodoEndpoints();

// 自動遷移
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TodoDb>();
    db.Database.Migrate();
}

app.Run();
