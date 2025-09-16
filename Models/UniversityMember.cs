using System;

namespace UniversityManagement.Models
{
    public abstract class UniversityMember
    {
        public abstract string GetRole();

        public void WelcomeMsg()
        {
            System.Console.WriteLine($"welcome to the University, {GetRole()}");
        }
    }
}