
using Library_EF;
using Library_EF.Entities;
using Microsoft.EntityFrameworkCore;

var connection = new DbContextOptionsBuilder<LibraryContext>()
    .UseNpgsql("Host=localhost;Port=5432;Database=LibraryDB;Username=postgres;Password=postgres")
    .Options;

using (var db = new LibraryContext(connection))
{
    try
    {
        var authors = new[]
        {
          new Author {Id=1, Name="Ivanov"},
          new Author {Id=2, Name="Petrov"}
        };

        db.Authors.AddRange(authors);

        db.SaveChanges();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка при сохранении: " + ex.Message);
        Console.WriteLine("Inner exception: " + ex.InnerException?.Message);
    }
}

