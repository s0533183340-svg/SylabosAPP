using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace LibraryApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            using var ctx = new LibraryContext();
            if (ctx.Database.EnsureCreated())
            {
                Console.WriteLine("DB has been created successfully.");
            }
            else
            {
                Console.WriteLine("DB already exists.");
            }

            var cat1 = new Category { CategoryName = "הלכה", FloorNumber = 1 };
            var cat2 = new Category { CategoryName = "גמרא", FloorNumber = 2 };
            var cat3 = new Category { CategoryName = "מחשבה", FloorNumber = 3 };

            ctx.Categories.AddRange(cat1, cat2, cat3);

            var book1 = new Book { Title = "שולחן ערוך", Author = "רבי יוסף קארו", Category = cat1 };
            var book2 = new Book { Title = "ברכות", Author = "תלמוד בבלי", Category = cat2 };
            var book3 = new Book { Title = "מסילת ישרים", Author = "רמח\"ל", Category = cat3 };

            ctx.Books.AddRange(book1, book2, book3);

            var chapter1 = new Chapter { Name = "סימן א - דיני השכמת הבוקר", ParentBook = book1 };
            var chapter2 = new Chapter { Name = "פרק ראשון - מאימתי", ParentBook = book2 };
            var chapter3 = new Chapter { Name = "פרק א - בתירוץ העניין", ParentBook = book3 };

            ctx.Chapters.AddRange(chapter1, chapter2, chapter3);
            ctx.SaveChanges();

            Console.WriteLine("3 rows added successfully to each table!");

            printBookWithDetails(ctx, "הלכה");
        }

        public static void DeleteBook(Book? b = null, int bookId = 0)
        {
            if (b == null && bookId == 0)
            {
                Console.WriteLine("חובה לשלוח לפחות פרמטר אחד (אובייקט או מזהה).");
                return;
            }

            int idToDelete = 0;
            if (bookId != 0)
            {
                idToDelete = bookId;
            }
            else if (b != null)
            {
                idToDelete = b.BookId;
            }

            try
            {
                using LibraryContext ctx = new();
                var entity = ctx.Books.Find(idToDelete);
                if (entity != null)
                {
                    ctx.Books.Remove(entity);
                    ctx.SaveChanges();
                    Console.WriteLine("הספר נמחק בהצלחה.");
                }
                else
                {
                    Console.WriteLine("הספר לא נמצא במסד הנתונים.");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"שגיאה במחיקה: {e.Message}");
            }
        }

        public static void AddBooks(Book book)
        {
            try
            {
                using LibraryContext ctx = new();
                ctx.Books.Add(book);
                int rows = ctx.SaveChanges();
                Console.WriteLine($"{rows} lines modified");
            }
            catch (InvalidDataException ie)
            {
                Console.WriteLine($"error:{ie.Message}{ie.Data.Count}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error:{e.Message}");
            }
        }

        public static void addBookFromConsole()
        {
            Console.WriteLine("הכנס שם ספר");
            string title = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("הכנס שם מחבר");
            string author = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("הכנס מספר עמודים");
            if (!int.TryParse(Console.ReadLine(), out int pageCount))
            {
                Console.WriteLine("מספר עמודים לא תקין");
                return;
            }

            Console.WriteLine("הכנס מספר קטגוריה");
            if (int.TryParse(Console.ReadLine(), out int categoryId))
            {
                try
                {
                    using LibraryContext ctx = new();
                    var newBook = new Book
                    {
                        Title = title,
                        Author = author,
                        PageCount = pageCount,
                        CategoryId = categoryId
                    };
                    ctx.Books.Add(newBook);
                    int rows = ctx.SaveChanges();
                    Console.WriteLine($"{rows} rows modified");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"שגיאה בהוספת הספר: {e.Message}");
                }
            }
            else
            {
                Console.WriteLine("מזהה קטגוריה לא תקין.");
            }
        }

        public static void printBookWithDetails(LibraryContext ctx, string categoryName)
        {
            var books = ctx.Books
                .Include(b => b.Category)
                .Include(b => b.Chapters)
                .Where(b => b.Category != null && b.Category.CategoryName == categoryName)
                .ToList();

            foreach (var book in books)
            {
                int chaptersCount = book.Chapters?.Count ?? 0;
                Console.WriteLine($"ספר: {book.Title} | קטגוריה: {book.Category?.CategoryName} | מספר פרקים: {chaptersCount}");

                if (book.Chapters != null)
                {
                    foreach (var chapter in book.Chapters)
                    {
                        Console.WriteLine($"   - פרק: {chapter.Name}");
                    }
                }
            }
        }
    }
}