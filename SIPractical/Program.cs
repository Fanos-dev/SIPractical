using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIPractical
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book2> b = new List<Book2>();

            TransferBooksFromDB(b);
            SortBooks(b);
            PrintBooks(b);

            //Add 2 prescribed books to only the list
            PrescribedBook pb1 = new PrescribedBook(101, "Learn C#", "Programming", 250, 15, "C# Programming", "ABC University");
            PrescribedBook pb2 = new PrescribedBook(102, "Advanced Database Systems", "Database", 400, 8, "Database Management", "XYZ University");

            b.Add(pb1);
            b.Add(pb2);
            Console.WriteLine("\nAfter adding prescribed books to the list:\n");
            SortBooks(b);
            PrintBooks(b);

            //IncreasePrice(b);
            //Console.WriteLine("\nAfter increasing price of books with QOH < 10:\n");
            //PrintBooks(b);

            ////Add 2 new book to the database
            //Book2 newBook = new Book2() { Title = "Python", Type = "Programming", Cost = 300, QOH = 12 };
            //Book2 anotherNewBook = new Book2() { Title = "Visio Design Tools", Type = "Database Design", Cost = 100, QOH = 25 };
            //AddBookToDB(newBook);
            //AddBookToDB(anotherNewBook);

            //Console.WriteLine("\nAfter adding new books:\n");

            //PrintBooks(b);
        }

        static void PrintBooks(List<Book2> b)
        {
            //Add a heading with formatting spaces
            Console.WriteLine($"{"ID",-5} {"Title",-30} {"Type",-15} {"Cost",-10} {"QOH",-5} {"Course", -20} {"University", -20}");

            foreach (Book2 book in b)
            {
                book.ShowBookDetails();
            }
        }

        static void TransferBooksFromDB(List<Book2> b)
        {
            b.Clear();
            using (BookEntities be = new BookEntities())
            {
                var booksFromDB = be.Book2.ToList();
                b.AddRange(booksFromDB);
            }
        }

        static void SortBooks(List<Book2> b)
        {
            b.Sort();
        }

        //Add book to DB
        static void AddBookToDB(Book2 book)
        {
            using (BookEntities be = new BookEntities())
            {
                be.Book2.Add(book);
                be.SaveChanges();
            }
        }

        //Increase the price of all books in the list where the quantity on hand of those books is less than 10. The price should be increased by 10%.
        static void IncreasePrice(List<Book2> b)
        {
            foreach (Book2 book in b)
            {
                if (book.QOH < 10)
                {
                    book.Cost = book.Cost * 1.1m; // Increase price by 10%
                }
            }
            using (BookEntities be = new BookEntities())
            {
                foreach (Book2 book in b)
                {
                    var bookInDB = be.Book2.Find(book.ID);
                    if (bookInDB != null)
                    {
                        bookInDB.Cost = book.Cost;
                    }
                }
                be.SaveChanges();
            }
        }
    }
}
