using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inheritance;

namespace Inheritance
{
    public class Person
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public DateTimeOffset Birthday { get; set; }
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {FirstName} {MiddleName} {LastName}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Birthday: {Birthday.ToString("yyyy-MM-dd")}");
        }
    }
}
public class Student : Person

{

    public string StudentID { get; set; }
    public string GradeLevel { get; set; }
    public void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Student ID: {StudentID}");
        Console.WriteLine($"Grade Level: {GradeLevel}");
    }
}

public class Teacher : Person

{

    public string EmployeeID { get; set; }
    public string Subject { get; set; }
    public void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Employee ID: {EmployeeID}");
        Console.WriteLine($"Subject: {Subject}");
    }
}

public class HighSchoolStudent : Student

{

    public string SchoolName { get; set; }
    public void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"School Name: {SchoolName}");
    }
}
