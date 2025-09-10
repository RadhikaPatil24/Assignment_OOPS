using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Librar
{
    public class Book
    {
        private int id;
        private string title;
        private string author;
        private bool isAvailable = true;

        public int Id { get { return id; } set { id = value; } }
        public string Title { get { return title; } set { title = value; } }
        public string Author { get { return author; } set { author = value; } }
        public bool IsAvailable { get { return isAvailable; } set { isAvailable = value; } }

        public Book(int id, string title, string author)
        {
            this.id = id;
            this.title = title;
            this.author = author;
        }
    }
}