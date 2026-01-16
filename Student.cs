using System;

namespace StudentApp
{
    // WP3: This class demonstrates Object-Oriented Programming (Encapsulation)
    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public string Grade { get; set; }

        // Constructor to initialize a new Student object
        public Student(int id, string name, string course, string grade)
        {
            ID = id;
            Name = name;
            Course = course;
            Grade = grade;
        }
    }
}
