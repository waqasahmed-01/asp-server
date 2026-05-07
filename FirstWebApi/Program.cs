var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// In memory list
var users = new List<User>
{
    new User { Id = 1, Name = "Waqas" },
    new User { Id = 2, Name = "Aamir" },
    new User { Id = 3, Name = "Sheraz" }
};

string myName = "Waqas Ahmed";

app.MapGet("/", () => "Hello World!");

app.MapGet("/api/hello", () => "Hello, my name is " + myName);

app.MapGet("/api/add", (int a, int b) =>
{
    int sum = a + b;
    return $"The total sum is: {sum}";

});

//Crud Opeartions
//Get all users.
app.MapGet("/api/users", () => users);

//Get with id or index.
app.MapGet("/api/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);  // find by Id

    if (user == null)
        return Results.NotFound("User with given ID was not found");

    return Results.Ok(user);
});

//Post
app.MapPost("/api/users", (User user) =>
{
    if (user.Id <= 0)
        return Results.BadRequest("Id must be greater than 0");

    if (string.IsNullOrEmpty(user.Name))
        return Results.BadRequest("Name is required");

    if (user.Name.Length < 3)
        return Results.BadRequest("Name must be at least 3 characters");

    // Check if user with same Id already exists
    var existingUser = users.FirstOrDefault(u => u.Id == user.Id);
    if (existingUser != null)
        return Results.BadRequest("User with this Id already exists");

    users.Add(user);
    return Results.Created($"/users/{user.Id}", user);
});

//Update - PUT
app.MapPut("/api/users/{id}", (int id, User updateUser) =>
{
    //First validate the req body
    if (string.IsNullOrEmpty(updateUser.Name))
        return Results.BadRequest("Name is required");

    if (updateUser.Name.Length < 3)
        return Results.BadRequest("Name must be at least 3 characters");

    //Find user.
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null)
        return Results.NotFound("User with given ID was not found");

    //Return updated user
    user.Name = updateUser.Name;
    return Results.Ok(user);
});

// Delete.
app.MapDelete("/api/users/{id}", (int id) =>
{
    //Find user.
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null)
        return Results.NotFound("User with given ID was not found");

    //Remove
    users.Remove(user);
    return Results.Ok("User deleted successfully " + user.Name);
});

app.Run();

class User
{
    [Required]
    public int Id { get; set; }
    [Required]
    [MinLength(3)]
    public string? Name { get; set; }
}