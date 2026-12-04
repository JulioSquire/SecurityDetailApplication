using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityDetail
{
    public class Account
    {
        public enum Roles { Admin, Client, Personnel, Void };

        private String username;
        private String password;
        private Roles role;

        public Account() 
        {
            this.role = Roles.Void;
        }

        public Account(String username, String password, Roles role) 
        {
            this.username = username;
            this.password = password;
            this.role = role;
        }

        public String Username 
        {
            get { return this.username;  }
            set { this.username = value; }
        }
        public String Password 
        {
            get { return this.password; }
            set { this.password = value; }
        }
        public Roles AccountRole
        {
            get { return this.role;  } 
            set { this.role = value; }
        }

        public static class RoleCodesSend
        {
            public static string AssignCodes(this RoleCodes status) => status switch
            {
                RoleCodes.Admin => "01013",
                RoleCodes.Client => "28745",
                RoleCodes.Personnel => "681916",
                _ => status.ToString()
            };


        }
    }
    }
}
