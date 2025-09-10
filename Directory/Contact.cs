using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Directory
{
    class Contact
    {
        private string name;
        private string phone;
        private string email;
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

    public Contact(string name, string phone, string email)
    {
        Name = name;
        Phone = phone;
        Email = email;
    }
}
}
