using EFUsersTask.Data;
using EFUsersTask.Models;

using var db = new AppDbContext();
db.Users.Add(new User { Name = "Lara" });
db.SaveChanges();

Console.WriteLine("User added successfully");
