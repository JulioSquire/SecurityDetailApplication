using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityDetail
{
    public class Personnel
    {
        public int PersonnelID { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public double HeightCM { get; set; }
        public double WeightLB { get; set; }
        public string BodyType { get; set; }
        public string RelevantSkills { get; set; }
        public int YearsOfExperience { get; set; }
        public string Affiliations { get; set; } // Optional field

        public Personnel() { }

        public Personnel(string fullName, int age, double heightCM, double weightLB,
                         string bodyType, string relevantSkills, int yearsOfExperience, string affiliations)
        {
            FullName = fullName;
            Age = age;
            HeightCM = heightCM;
            WeightLB = weightLB;
            BodyType = bodyType;
            RelevantSkills = relevantSkills;
            YearsOfExperience = yearsOfExperience;
            Affiliations = affiliations;
        }
    }
}
