


using System;

namespace My_first_assignment
{
    public  class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee
            {
                FullName = "Yadhier Eduardo",
                lastname = "Rosario",
                Age = 18,
                id_card = "001-0000000-0",
                EmployeeId = "EMP-001",
                Position = "Developer",
                Salary = 55000
            };

            Student student = new Student
            {
                FullName = "Ana",
                lastname = "Perez",
                Age = 20,
                id_card = "002-0000000-0",
                Career = "Software Development",
                StudentId = "ST-100",
                GPA = 3.8,
                Semester = 4
            };

            formerStudent former = new formerStudent
            {
                FullName = "Carlos",
                lastname = "Gomez",
                Age = 25,
                id_card = "003-0000000-0",
                career = "Networking",
                GraduationYear = 2023
            };

            Teacher teacher = new Teacher
            {
                FullName = "Maria",
                lastname = "Lopez",
                Age = 40,
                id_card = "004-0000000-0",
                EmployeeId = "EMP-002",
                Subject = "Programming",
                TeachingHours = 25
            };

            Administrative admin = new Administrative
            {
                FullName = "Luis",
                lastname = "Martinez",
                Age = 35,
                id_card = "005-0000000-0",
                EmployeeId = "EMP-003",
                Department = "Finance",
                OfficeNumber = "A-12"
            };

            Administrator administrator = new Administrator
            {
                FullName = "Pedro",
                lastname = "Ramirez",
                Age = 50,
                id_card = "006-0000000-0",
                EmployeeId = "EMP-004",
                Subject = "Management",
                ResponsibilityLevel = "High",
                ContractType = "Full-Time"
            };

            Professorcs professor = new Professorcs
            {
                FullName = "Jose",
                lastname = "Fernandez",
                Age = 45,
                id_card = "007-0000000-0",
                EmployeeId = "EMP-005",
                subject = "Databases",
                salary = 65000,
                YearsExperience = 15
            };

          
            PrintMember(emp);
            PrintMember(student);
            PrintMember(former);
            PrintMember(teacher);
            PrintMember(admin);
            PrintMember(administrator);
            PrintMember(professor);
        }

        static void PrintMember(CommunityMember m)
        {
            Console.WriteLine("\n-----------------------------");
            Console.WriteLine($"{m.FullName} {m.lastname}");
            Console.WriteLine($"Edad: {m.Age}");
            Console.WriteLine($"ID/Cédula: {m.id_card}");
        }
    }
}








