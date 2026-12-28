using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class User: BaseEntity
    {
        private string username;
        private string password;
        private Person person;

        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }
        public Person Person { get => person; set => person = value; }

    }
    
   
}
