using Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Tests.Fixtures;

public sealed record SeededData(
    Category Electronics,
    Category Books,
    Product Laptop,
    Product Phone,
    Product Novel,
    User Sara);

public static class TestData
{
    public const string StrongPassword = "Gx7#pLq!92vZ";
    public const string WeakPassword = "123";

    public static SeededData Seed(StoreExContext db)
    {
        var electronics = new Category { CategoryName = "Electronics" };
        var books = new Category { CategoryName = "Books" };

        var laptop = new Product { ProductName = "Laptop", Description = "Fast laptop", Price = 3000, Category = electronics };
        var phone = new Product { ProductName = "Phone", Description = "Smart phone", Price = 1500, Category = electronics };
        var novel = new Product { ProductName = "Novel", Description = "Paper book", Price = 50, Category = books };

        var sara = new User { Name = "Sara", LastName = "Cohen", Email = "sara@test.com", Password = StrongPassword };

        db.AddRange(electronics, books, laptop, phone, novel, sara);
        db.SaveChanges();

        return new SeededData(electronics, books, laptop, phone, novel, sara);
    }

    public static void Clear(StoreExContext db)
    {
        db.OrderItems.ExecuteDelete();
        db.Orders.ExecuteDelete();
        db.Products.ExecuteDelete();
        db.Categories.ExecuteDelete();
        db.Users.ExecuteDelete();
        db.ChangeTracker.Clear();
    }
}
