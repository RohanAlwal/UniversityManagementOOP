using System;

namespace UniversityManagement.Models
{
    public class Person : UniversityMember
    {
        protected int age;
        protected string name;
        protected string email;

        public Person(string name, int age, string email)
        {
            this.age = age;
            this.name = name;
            this.email = email;
        }

        public virtual void displayInfo()
        {
            System.Console.WriteLine($"Name: {name}, Age: {age}, Email: {email}");
        }

        public override string GetRole()
        {
            return "Person";
        }
    }
}
