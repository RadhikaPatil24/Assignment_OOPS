using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Directory
{
    class Program
    {
        static void Main()
        {
            ContactDirectory directory = new ContactDirectory();

            // Adding contacts
            directory.AddContact(new Contact("Prakash", "1234567890", "prakash@example.com"));
            directory.AddContact(new Contact("Binay", "9876543210", "binay@example.com"));
            directory.AddContact(new Contact("Sunil", "1112223333", "sunil@example.com"));
            directory.AddContact(new Contact("Aman", "4445556666", "aman@example.com"));
            directory.AddContact(new Contact("Praveen", "7778889999", "praveen@example.com"));

            // Search by prefix
            string prefix = "Pra";
            var results = directory.SearchByPrefix(prefix);

            // Output
            Console.WriteLine($"Results for search: \"{prefix}\":");
            foreach (var contact in results)
            {
                Console.WriteLine(contact.Name);
            }
        }
    }

}
