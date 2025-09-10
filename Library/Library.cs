using Librar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Librar
{
    public class Library
    {
        private List<Book> books;
        private List<Member> members;

        public List<Book> Books { get { return books; } }
        public List<Member> Members { get { return members; } }

        public Library()
        {
            books = new List<Book>();
            members = new List<Member>();
        }

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public void AddMember(Member member)
        {
            members.Add(member);
        }

        public Book FindBookByTitle(string title)
        {
            foreach (var book in books)
            {
                if (book.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    return book;
                }
            }
            return null;
        }

        public Member FindMemberById(int id)
        {
            foreach (var member in members)
            {
                if (member.Id == id)
                {
                    return member;
                }
            }
            return null;
        }
    }
}