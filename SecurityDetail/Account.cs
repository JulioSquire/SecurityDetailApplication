using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityDetail
{
    public class Account
    {
        public enum Role { Admin, Client, Personnel };

        private String Username;
        private String Password;
        private Role role;
    }

    internal class Account
    {

    }
}
