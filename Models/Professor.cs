using System;

namespace UniversityManagement.Models
{
    class Professor : Person
    {
        private int employeeId;
        private string department;

        public Professor(string name, int age, string email, int employeeId, string Department) : base(name, age, email)
        {
            this.department = department;
            this.employeeId = employeeId;
        }

        public void Teach()
        {
            System.Console.WriteLine($"Professor {name} is teaching in {department}");
        }

        public override void displayInfo()
        {
            base.displayInfo();
            System.Console.WriteLine($"EmployeeId: {employeeId}, Dept: {department}");
        }

        public override string GetRole()
        {
            return "Professor";
        }

        public void Evaluate()
        {
            Console.WriteLine($"Professor {name} is Evaluating Students.");
        }
    }
}