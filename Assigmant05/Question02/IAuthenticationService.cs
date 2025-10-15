using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigmant05.Question02
{
    internal interface IAuthenticationService
    {

        public bool AuthorizeUser(string username, string password);

        public bool AuthenticateUser(string username, string roles);
    }
}