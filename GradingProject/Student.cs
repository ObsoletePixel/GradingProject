namespace GradingProject;

public class Student
{
    //Parameters
    public string Name { get; set; }
    public int ID { get; set; }
    public List<double> Grades { get; } = new List<double>();


    // Constructor
    public Student(string name, int id)
    {
        Name = name;
        ID = id;
    }

    // Functions
    //For a single grade
    public void AddGrade(double assignmentGrade)
    {
        Grades.Add(assignmentGrade);
    }

    //For multiple grades
    public void AddGrade(params double[] gradesList)
    {
        Grades.AddRange(gradesList);
    }
    
    //To calculate average
    public double AverageGrade()
    {
        double workingGradeTotal = 0;
        for (int i = 0; i < Grades.Count; i++)
        {
            workingGradeTotal += Grades[i];
        }
        var finalGradeTotal = Grades.Count > 0 ? Math.Round(workingGradeTotal / Grades.Count, 3) : workingGradeTotal;
        return finalGradeTotal;
    }
}