using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityDetail
{
    public class Company
    {
        private String name;
        private String contact;
        private String description;
        private String location;

        public Company(String name, String contact, String description, String location)
        {
            this.name = name;
            this.contact = contact;
            this.description = description;
            this.location = location;
        }

        public String CompanyName
        {
            get
            {
                return this.name;
            }
            set
            {
                this.name = value;
            }
        }
        public String CompanyContact
        {
            get
            {
                return this.contact;
            }
            set
            {
                this.contact = value;
            }
        }
        public String CompanyDescription
        {
            get
            {
                return this.description;
            }
            set
            {
                this.description = value;
            }
        }
        public String CompanyLocation
        {
            get
            {
                return this.location;
            }
            set
            {
                this.location = value;
            }
        }
    }
}
