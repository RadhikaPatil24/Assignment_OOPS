using Librar;

internal class LibraryManagement
{
    private static void Main(string[] args)
    {

        Library library = new Library();

        library.AddBook(new Book(1, "Clean Code", "Robert C. Martin"));
        library.AddBook(new Book(2, "Pragmatic Programmer", "Andrew Hunt"));

        Member member = new Member(1, "Alice");
        library.AddMember(member);


        while (true)
        {
            Console.WriteLine("\n1. Borrow Book\n2. Return Book\n3. Exit");
            Console.Write("Select an option: ");
            string option = Console.ReadLine();

            if (option == "1")
            {
                Console.Write("Enter book title to borrow: ");
                string title = Console.ReadLine();
                Book bookToBorrow = library.FindBookByTitle(title);
                if (bookToBorrow != null)
                {
                    member.BorrowBook(bookToBorrow);
                }
                else
                {
                    Console.WriteLine("Book not found.");
                }
            }
            else if (option == "2")
            {
                Console.Write("Enter book title to return: ");
                string title = Console.ReadLine();
                Book bookToReturn = library.FindBookByTitle(title);
                if (bookToReturn != null)
                {
                    member.ReturnBook(bookToReturn);
                }
                else
                {
                    Console.WriteLine("Book not found.");
                }
            }
            else if (option == "3")
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }
        }
    }
}