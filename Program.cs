using UserManagementAPI.Models;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// قائمة بالمستخدمين (بيانات تجريبية)
var users = new List<User>
{
    new User { Id = 1, Name = "Alice", Age = 25 },
    new User { Id = 2, Name = "Bob", Age = 30 }
};

// GET: كل المستخدمين
app.MapGet("/users", () => users);

// GET: مستخدم واحد حسب الـ ID
app.MapGet("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(user => user.Id == id);
    return user is null ? Results.NotFound() : Results.Ok(user);
});

// POST: إضافة مستخدم
app.MapPost("/users", (User newUser) =>
{
    newUser.Id = users.Count > 0 ? users.Max(user => user.Id) + 1 : 1;
    users.Add(newUser);
    return Results.Created($"/users/{newUser.Id}", newUser);
});

// PUT: تحديث مستخدم
app.MapPut("/users/{id}", (int id, User updated) =>
{
    var user = users.FirstOrDefault(user => user.Id == id);
    if (user is null)
    {
        return Results.NotFound();
    }

    user.Name = updated.Name;
    user.Age = updated.Age;
    return Results.Ok(user);
});

// DELETE: حذف مستخدم
app.MapDelete("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(user => user.Id == id);
    if (user is null)
    {
        return Results.NotFound();
    }

    users.Remove(user);
    return Results.NoContent();
});

app.Run();