using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigmant05.Question02
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        public bool AuthenticateUser(string username, string password)
        {
            return username == "Ahmed_Admin" && password == "12345";
        }

        public bool AuthorizeUser(string username, string rols) {


            return username == "Ahmed_Admin" && rols == "delete";
        }
    }
}
