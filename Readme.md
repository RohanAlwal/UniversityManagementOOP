# University Management System - OOP in C#

A simple yet robust **University Management System** project demonstrating **all four pillars of Object-Oriented Programming (OOP)** in C#:  
**Encapsulation, Inheritance, Abstraction, and Polymorphism**.

---

## 🏗 Project Structure

UniversityManagementSystem/
├─ Models/
│ ├─ UniversityMember.cs # Abstract base class
│ ├─ Person.cs # Base Person class
│ ├─ Student.cs # Student class inheriting Person
│ └─ Professor.cs # Professor class inheriting Person
├─ Program.cs # Main program to test functionality
└─ UniversityManagementApp.csproj


---

## ⚡ Features Implemented

### 1. **Encapsulation**
- Fields like `Name`, `Age`, and `Email` are private in `Person`.  
- Controlled access via **properties with validation** ensures proper data management.  

Example:
```csharp
public string Name
{
    get { return name; }
    set { if (!string.IsNullOrEmpty(value)) name = value; }
}

2. Abstraction

UniversityMember is an abstract class.

Abstract method GetRole() forces all derived classes to provide their own implementation.

Shared method ShowWelcomeMessage() demonstrates reusable functionality.

3. Inheritance

Person inherits from UniversityMember.

Student and Professor inherit from Person.

Subclasses extend functionality with unique properties (StudentId, Department) while reusing Person’s logic.

4. Polymorphism

Abstract method GetRole() is overridden in Person, Student, and Professor.

Using a List<UniversityMember>, the correct method executes dynamically depending on the runtime type.

List<UniversityMember> members = new List<UniversityMember>
{
    new Student("Alice", 20, "alice@uni.com", "S101"),
    new Professor("Dr. Bob", 45, "bob@uni.com", "Computer Science")
};

foreach (var member in members)
{
    member.ShowWelcomeMessage();
    member.DisplayInfo();
    member.Evaluate();
}

5. Controlled Access Methods

DisplayInfo() and Evaluate() are abstract in UniversityMember and implemented in all derived classes.

🛠 Technology Stack

Language: C#

Framework: .NET 7 / .NET 6 (Console App)

IDE: Visual Studio Code (or Visual Studio)




Strong demonstration of OOP pillars in a real-world scenario.

Controlled access to data using Encapsulation.

Flexible and reusable code using Abstraction & Inheritance.

Dynamic behavior using Polymorphism with base class references.


Author: Rohan Alwal
Date: 2025-09-16