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
            this.companyName = name;
            this.companyContact = contact;
            this.companyDescription = description;
            this.companyLocation = location;
        }

        public String CompanyName
        {
            get
            {
                return this.companyName;
            }
            set
            {
                this.companyName = value;
            }
        }
        public String CompanyContact
        {
            get
            {
                return this.companyContact;
            }
            set
            {
                this.companyContact = value;
            }
        }
        public String CompanyDescription
        {
            get
            {
                return this.companyDescription;
            }
            set
            {
                this.companyDescription = value;
            }
        }
        public String CompanyLocation
        {
            get
            {
                return this.CompanyLocation;
            }
            set
            {
                this.companyDescription = value;
            }
        }
    }
}
