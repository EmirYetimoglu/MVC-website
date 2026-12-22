using MvcWebsite.Models;

namespace MvcWebsite.Data;

/// <summary>Adds sample rows the first time the app runs, so every page has something to show.</summary>
public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        if (!db.Departments.Any())
        {
            db.Departments.AddRange(
                new Department { DepartmentName = "Information Technology", ManagerName = "Ayşe Demir" },
                new Department { DepartmentName = "Human Resources", ManagerName = "Mehmet Yılmaz" },
                new Department { DepartmentName = "Finance", ManagerName = "Zeynep Kaya" },
                new Department { DepartmentName = "Marketing", ManagerName = "Can Öztürk" });
        }

        if (!db.InventoryItems.Any())
        {
            db.InventoryItems.AddRange(
                new InventoryItem { Name = "Claw hammer", ItemCode = "H12", Category = "Hand tools", Price = 450m, Stock = 34 },
                new InventoryItem { Name = "Screwdriver set", ItemCode = "S13", Category = "Hand tools", Price = 320m, Stock = 58 },
                new InventoryItem { Name = "Adjustable wrench", ItemCode = "W14", Category = "Hand tools", Price = 275m, Stock = 21 },
                new InventoryItem { Name = "Electric sander", ItemCode = "E15", Category = "Power tools", Price = 2350m, Stock = 7 },
                new InventoryItem { Name = "Circular power saw", ItemCode = "P16", Category = "Power tools", Price = 4890m, Stock = 4 },
                new InventoryItem { Name = "Cordless drill", ItemCode = "D17", Category = "Power tools", Price = 3150m, Stock = 12 },
                new InventoryItem { Name = "Measuring tape 5 m", ItemCode = "M18", Category = "Measuring", Price = 120m, Stock = 96 },
                new InventoryItem { Name = "Spirit level 60 cm", ItemCode = "L19", Category = "Measuring", Price = 385m, Stock = 15 },
                new InventoryItem { Name = "Safety goggles", ItemCode = "G20", Category = "Safety", Price = 145m, Stock = 0 },
                new InventoryItem { Name = "Work gloves", ItemCode = "G21", Category = "Safety", Price = 95m, Stock = 140 });
        }

        if (!db.Cars.Any())
        {
            db.Cars.AddRange(
                new Car { Brand = "Toyota", Model = "Corolla", CarType = CarType.Sedan, Year = 2021, Price = 1_150_000m },
                new Car { Brand = "Renault", Model = "Clio", CarType = CarType.Hatchback, Year = 2019, Price = 720_000m },
                new Car { Brand = "Ford", Model = "Ranger", CarType = CarType.Truck, Year = 2020, Price = 1_480_000m });
        }

        if (!db.Volunteers.Any())
        {
            db.Volunteers.AddRange(
                new Volunteer
                {
                    FullName = "Elif Şahin",
                    Email = "elif@example.com",
                    PhoneNumber = "+90 555 000 00 01",
                    DateOfBirth = new DateTime(1999, 4, 12),
                    Skills = "Programming, Design",
                    Availability = Availability.WeekendsOnly,
                    PreferredContact = ContactMethod.Email,
                    RegisteredAt = new DateTime(2024, 5, 20, 10, 30, 0)
                },
                new Volunteer
                {
                    FullName = "Burak Arslan",
                    Email = "burak@example.com",
                    PhoneNumber = "+90 555 000 00 02",
                    DateOfBirth = new DateTime(2001, 9, 3),
                    Skills = "Fundraising, Writing",
                    Availability = Availability.PartTime,
                    PreferredContact = ContactMethod.Phone,
                    RegisteredAt = new DateTime(2024, 5, 21, 14, 5, 0)
                });
        }

        db.SaveChanges();
    }
}
