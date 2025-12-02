// See https://aka.ms/new-console-template for more information
using Inheritance;

    public class Program
    {
        static void Main(string[] args)
        {

            // Person
            Person person = new Person
            {
                FirstName = "Gigson",
                MiddleName = "M",
                LastName = "Aquino",
                Address = "Sawmill",
                Birthday = new DateTime(2006, 8, 4)
            };
            Console.WriteLine("Person:");
            person.DisplayInfo();
            Console.WriteLine("- - - -");

            // Student
            Student student = new Student
            {
                FirstName = "Tricia",
                MiddleName = "Mae",
                LastName = "Pescasiosa",
                Address = "Ilo-ilo, Janiuay",
                Birthday = new DateTime(2007, 3, 13),
                StudentID = "S123",
                GradeLevel = "10"
            };
            Console.WriteLine("Student:");
            student.DisplayInfo();
            Console.WriteLine("- - - -");

            // Teacher
            Teacher teacher = new Teacher
            {
                FirstName = "Burit",
                MiddleName = "Ming",
                LastName = "Brown",
                Address = "789 Maple Rd",
                Birthday = new DateTime(1980, 2, 10),
                EmployeeID = "T001",
                Subject = "Mathematics"
            };
            Console.WriteLine("Teacher:");
            teacher.DisplayInfo();
            Console.WriteLine("- - - -");

            // Ai Generated Code Below This Line

            // HighSchoolStudent
            HighSchoolStudent highSchoolStudent = new HighSchoolStudent
            {
                FirstName = "Lucy",
                MiddleName = "Anne",
                LastName = "White",
                Address = "321 Oak St",
                Birthday = new DateTime(2006, 9, 5),
                StudentID = "HS456",
                GradeLevel = "11",
                SchoolName = "Lincoln High School"
            };
            Console.WriteLine("High School Student:");
            highSchoolStudent.DisplayInfo();
            Console.WriteLine("- - - -");

            // CollegeStudent
            CollegeStudent collegeStudent = new CollegeStudent
            {
                FirstName = "David",
                MiddleName = "Paul",
                LastName = "Lee",
                Address = "654 Pine St",
                Birthday = new DateTime(2003, 3, 12),
                StudentID = "C789",
                GradeLevel = "Sophomore",
                UniversityName = "Metro University"
            };
            Console.WriteLine("College Student:");
            collegeStudent.DisplayInfo();
            Console.WriteLine("- - - -");
            /*
                // Example for HighSchoolTeacher
                HighSchoolTeacher highSchoolTeacher = new HighSchoolTeacher
                {
                    FirstName = "Example",
                    MiddleName = "HighSchool",
                    LastName = "Teacher",
                    Address = "Example Address",
                    Birthday = new DateTime(1985, 1, 1),
                    EmployeeID = "HT001",
                    Subject = "Science",
                    SchoolName = "Lincoln High School"
                };
                Console.WriteLine("High School Teacher:");
                highSchoolTeacher.DisplayInfo();
                Console.WriteLine("- - - -");

                // Example for CollegeTeacher
                CollegeTeacher collegeTeacher = new CollegeTeacher
                {
                    FirstName = "Example",
                    MiddleName = "College",
                    LastName = "Teacher",
                    Address = "Example Address",
                    Birthday = new DateTime(1980, 1, 1),
                    EmployeeID = "CT001",
                    Subject = "Physics",
                    UniversityName = "Metro University"
                };
                Console.WriteLine("College Teacher:");
                collegeTeacher.DisplayInfo();
            */
        }
    }
