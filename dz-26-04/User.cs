using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_26_04
{
    public class User
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public int Age { get; set; }

        public User(string lastName, string firstName, string middleName, int age)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
            Age = age;
        }

        public string GetFullName()
        {
            return $"{LastName} {FirstName} {MiddleName}";
        }

        public override string ToString()
        {
            return $"User: {GetFullName()}, Age: {Age}";
        }
    }

}
