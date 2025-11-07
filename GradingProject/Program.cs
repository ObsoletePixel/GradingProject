using System;
namespace GradingProject;

class Program
{
    public static void Main(string[] args)
    {
        List<Student> students = new List<Student>();

        //All Students
        Student KOlecki = new Student("Kay Olecki", 1001);
        Student JAbrams = new Student("Jake Abrams", 1002);
        Student CWeston = new Student("Chris Weston", 1003);
        Student DRidge = new Student("Dawn Ridge", 1004);
        
        //Adding to list
        students.Add(KOlecki);
        students.Add(JAbrams);
        students.Add(CWeston);
        students.Add(DRidge);

        KOlecki.AddGrade(100);
        KOlecki.AddGrade(95.3, 93.1, 98.2);
        
        JAbrams.AddGrade(87.6);
        JAbrams.AddGrade(96, 94.1, 83.9);
        
        CWeston.AddGrade(90.4);
        CWeston.AddGrade(89.2, 80, 98.3);
        
        DRidge.AddGrade(99.1);
        DRidge.AddGrade(70.3, 89.5, 97.3);

        for (int i = 0; i < students.Count(); i++)
        {
            Student currentStudent = students[i];
            Console.WriteLine($"Student Name: {currentStudent.Name}");
            Console.WriteLine($"Student ID: {currentStudent.ID}");
            Console.WriteLine($"Grades: {string.Join(", ",currentStudent.Grades)})");
            Console.WriteLine($"Class Average: {currentStudent.AverageGrade()}");
        }
    }
}