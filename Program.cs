using System;
using UniversityManagement.Models;

namespace UniversityManagement
{
    class Program
    {
        static void Main()
        {
            Student s1 = new Student("Rohan", 20, "abc@gmail.com", 12345, "DBMS");
            s1.displayInfo();
            s1.Study();

            List<UniversityMember> members = new List<UniversityMember>();
            members.Add(new Student("Alice", 20, "alice@uni.com", 101, "DSA"));
            members.Add(new Professor("Dr. Bob", 45, "bob@uni.com", 1012, "Computer Science"));

            foreach (var member in members)
            {
                member.WelcomeMsg();
                Console.WriteLine($"Role: {member.GetRole()}");
            }

        }

    }
}