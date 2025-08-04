
using Library_EF;
using Library_EF.Classes;
using Library_EF.Entities;
using Microsoft.EntityFrameworkCore;

var connection = new DbContextOptionsBuilder<LibraryContext>()
    .UseNpgsql("Host=localhost;Port=5432;Database=LibraryDB;Username=postgres;Password=postgres")
    .Options;


//CREATE
/*using (var db = new LibraryContext(connection))
{
    try
    {
        var authors = new[]
        {
          new Author {Id=1, Name="Leo Tolstoy"},
          new Author {Id=2, Name="Fyodor Dostoevsky"},
          new Author {Id=3, Name="Anton Chekhov"}
        };
        db.Authors.AddRange(authors);

        var genres = new[]
        {
            new Genre {Id=1, Name="Drama"},
            new Genre {Id=2, Name="Novel"},
            new Genre {Id=3, Name="Short Story"}
        };
        db.Genres.AddRange(genres);

        var books = new[] {
            new Book {Id=1, Title="War and Peace", PublicationYear=1869, Author=authors.FirstOrDefault(a => a.Id==1), Genre=genres.FirstOrDefault(g => g.Id==2)},
            new Book {Id=2, Title="Anna Karenina", PublicationYear=1877, Author=authors.FirstOrDefault(a => a.Id==1), Genre=genres.FirstOrDefault(g => g.Id==2)},
            new Book {Id=3, Title="The Death of Ivan Ilyich", PublicationYear=1886, Author=authors.FirstOrDefault(a => a.Id==1), Genre=genres.FirstOrDefault(g => g.Id==1)},
            new Book {Id=4, Title="Crime and Punishment", PublicationYear=1866, Author=authors.FirstOrDefault(a => a.Id==2), Genre=genres.FirstOrDefault(g => g.Id==2)},
            new Book {Id=5, Title="The Brothers Karamazov", PublicationYear=1880, Author=authors.FirstOrDefault(a => a.Id==2), Genre=genres.FirstOrDefault(g => g.Id==2)},
            new Book {Id=6, Title="The Idiot", PublicationYear=1869, Author=authors.FirstOrDefault(a => a.Id==3), Genre=genres.FirstOrDefault(g => g.Id==2)},
            new Book {Id=7, Title="The Lady with the Dog", PublicationYear=1899, Author=authors.FirstOrDefault(a => a.Id==3), Genre=genres.FirstOrDefault(g => g.Id==3)},
            new Book {Id=8, Title="Uncle Vanya", PublicationYear=1898, Author=authors.FirstOrDefault(a => a.Id==3), Genre=genres.FirstOrDefault(g => g.Id==1)},
            new Book {Id=9, Title="Three Sisters", PublicationYear=1901, Author=authors.FirstOrDefault(a => a.Id==3), Genre=genres.FirstOrDefault(g => g.Id==1)}
        };
        db.Books.AddRange(books);

        db.SaveChanges();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка при сохранении: " + ex.Message);
        Console.WriteLine("Inner exception: " + ex.InnerException?.Message);
    }
}*/

//READ
/*using (var db = new LibraryContext(connection))
{
    try
    {
        var books = db.Books.AsNoTracking().Include(a => a.Author).Include(g => g.Genre).ToList(); 

        foreach (var book in books)
        {
            Console.WriteLine($"{book.Id} {book.Title} {book.Author.Name} {book.Genre.Name}");
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка при сохранении: " + ex.Message);
        Console.WriteLine("Inner exception: " + ex.InnerException?.Message);
    }
}*/

//UPDATE
/*using (var db = new LibraryContext(connection))
{
    try
    {
        var updateDrama = db.Genres.Where(i => i.Name == "Drama");
        if (updateDrama.Any())
        {
            foreach (var item in updateDrama)
            {
                item.Name=item.Name.ToUpper();
            }
            db.SaveChanges();
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка при сохранении: " + ex.Message);
        Console.WriteLine("Inner exception: " + ex.InnerException?.Message);
    }
}*/

//DELETE
/*using (var db = new LibraryContext(connection))
{
    try
    {
        var book = db.Books.Where(b => b.Id == 9).First();
        db.Books.Remove(book);
        db.SaveChanges();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка при сохранении: " + ex.Message);
        Console.WriteLine("Inner exception: " + ex.InnerException?.Message);
    }
}*/

//pagination
/*using (var db = new LibraryContext(connection))
{
    try
    {
        int curentPage = 2;
        int sizePage = 3;

        var books = db.Books.AsNoTracking().Select(a => new {a.PublicationYear, a.Title}).OrderByDescending(a => a.PublicationYear).Skip((curentPage-1)*sizePage).Take(sizePage).ToList(); 

        foreach (var book in books)
        {
            Console.WriteLine($"{book.PublicationYear} {book.Title}");
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка при сохранении: " + ex.Message);
        Console.WriteLine("Inner exception: " + ex.InnerException?.Message);
    }
}*/

                                                        //Transaction
/*using (var db = new LibraryContext(connection))
{
    using var transaction = db.Database.BeginTransaction();
    try
    {
        var newAuthor = new Author() { Id = 4, Name = "Pushkin" };
        db.Authors.Add(newAuthor);
        db.SaveChanges();

        var newGenre = new Genre() { Id = 4, Name = "Roman" };
        db.Genres.Add(newGenre);
        db.SaveChanges();

        var newBook = new Book() { Id=10, Title = "Kapitanskaya Doch", Genre = newGenre, Author=newAuthor, PublicationYear=1800 };
        db.Books.Add(newBook);
        db.SaveChanges();

        transaction.Commit();
        Console.WriteLine("Данные успешно внесены в базу");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка при сохранении: " + ex.Message);
        transaction.Rollback();
    }

}
*/


   //                                                 pattern repository
using (var db = new LibraryContext(connection))
{
    try
    {
        var rep = new LibraryRepository<Book>(db);
        var book = rep.GetById(10);
        rep.Delete(book);
        Console.WriteLine($"{book.Title} успешно удалён из базы");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка: " + ex.Message);
        Console.WriteLine("Inner exception: " + ex.InnerException?.Message);
    }
}


