using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Directory
{
    class ContactDirectory
    {
        private Dictionary<string, Contact> contacts;

        public ContactDirectory()
        {
            contacts = new Dictionary<string, Contact>(StringComparer.OrdinalIgnoreCase);
        }

        public void AddContact(Contact contact)
        {
            if (!contacts.ContainsKey(contact.Name))
            {
                contacts[contact.Name] = contact;
            }
            else
            {
                Console.WriteLine($"Contact '{contact.Name}' already exists.");
            }
        }

        public List<Contact> SearchByPrefix(string prefix)
        {
            List<Contact> result = new List<Contact>();
            foreach (var entry in contacts)
            {
                if (entry.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(entry.Value);
                }
            }
            return result;
        }
    }
}
