using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Librar;

namespace Librar
{
    public class Member
    {
        private int id;
        private string name;
        private List<Book> borrowedBooks;

        public int Id { get { return id; } set { id = value; } }
        public string Name { get { return name; } set { name = value; } }
        public List<Book> BorrowedBooks { get { return borrowedBooks; } }

        public Member(int id, string name)
        {
            this.id = id;
            this.name = name;
            this.borrowedBooks = new List<Book>();
        }

        public void BorrowBook(Book book)
        {
            if (book.IsAvailable)
            {
                borrowedBooks.Add(book);
                book.IsAvailable = false;
                Console.WriteLine($"{book.Title} borrowed successfully.");
            }
            else
            {
                Console.WriteLine("Book not available.");
            }
        }

        public void ReturnBook(Book book)
        {
            if (borrowedBooks.Contains(book))
            {
                borrowedBooks.Remove(book);
                book.IsAvailable = true;
                Console.WriteLine($"{book.Title} returned successfully.");
            }
            else
            {
                Console.WriteLine("You did not borrow this book.");
            }
        }
    }
}