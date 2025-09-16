using System;

namespace UniversityManagement.Models
{
    public class Student : Person, IEvaluatable
    {
        private int studentId;
        private string course;

        public Student(string name, int age, string email, int studentId, string course) : base(name, age, email)
        {
            this.studentId = studentId;
            this.course = course;
        }

        public void Study()
        {
            System.Console.WriteLine($"Student {name} is studying {course}");
        }

        public override void displayInfo()
        {
            base.displayInfo();
            System.Console.WriteLine($"Studentid: {studentId}, course: {course}");
        }

        public override string GetRole()
        {
            return "Student";
        }

        public void Evaluate()
        {
            Console.WriteLine($"Student {name} is being evaluated.");
        }
    }
}