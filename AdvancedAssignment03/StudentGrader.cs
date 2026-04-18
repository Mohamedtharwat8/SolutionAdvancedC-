namespace Advanced_C__Session_3;

internal class StudentGrader
{
    /*
        Exercise 1: Student Grade Manager
            1. Create a program that manages student grades using One Of Collections
            2. Create a Collection with these grades: 85, 92, 78, 95, 88, 70, 100, 65
            3. Print the collection, Count, first and last grade
            4. Sort the grades ascending, then print
            5. Get the first grade above 90
            6. Get all grades below 75 (failing grades)
            7. Remove all failing grades (below 75)
            8. Check if any grade equals 100
            9. Create a List<string> where each grade becomes "Grade: X"

    */


    List<int> grades = [85, 92, 78, 95, 88, 70, 100, 65];

    public int Count => grades.Count;

    public StudentGrader()
    {
        DisplayGraderProperties();
    }

    public StudentGrader(params int[] values)
    {
        grades.AddRange(values);
        DisplayGraderProperties();
    }


    public void DisplayGrades()
    {
        Console.WriteLine("Student Grades:");
        foreach (var grade in grades)
        {
            Console.WriteLine(grade);
        }
    }

    public void GetFirstGrade()
    {
            Console.WriteLine($"First Grade: {grades[0]}");
    }

    public void GetLastGrade()
    {
        Console.WriteLine($"Last Grade: {grades[^1]}");
    }

    public void SortGradesAscending()
    {
        grades.Sort();
        Console.WriteLine("Grades sorted in ascending order:");
        DisplayGrades();
    }

    public void FirstGradeAbove(int threshold)
    {
        var grade = grades.FirstOrDefault(g => g > threshold);
        
        if (grade != 0)
        {
            Console.WriteLine($"First grade above {threshold}: {grade}");
        }
        else
        {
            Console.WriteLine($"No grades above {threshold} found.");
        }
    }

    public void GetAllFailingGrades(int passingGrade)
    {
        var failingGrades = grades.Where(g => g < passingGrade).ToList();
        
        if (failingGrades.Count > 0)
        {
            Console.WriteLine($"Failing grades (below {passingGrade}):");
            foreach (var grade in failingGrades)
            {
                Console.WriteLine(grade);
            }
        }
        else
        {
            Console.WriteLine($"No failing grades below {passingGrade} found.");
        }
    }

    public void RemoveAllFailingGrades(int passingGrade)
    {
        grades.RemoveAll(g => g < passingGrade);
        Console.WriteLine($"All failing grades below {passingGrade} have been removed.");
        DisplayGrades();
    }


    public void GradeChecker()
    {
        Console.WriteLine("are there grades that = 100?");
        if (grades.Contains(100))
        {
            Console.WriteLine("Yes, there are grades that equal 100.");
        }
        else
        {
            Console.WriteLine("No, there are no grades that equal 100.");
        }
    }

    public void DisplayGradesWithString()
    {
        List<string> gradeStrings = [];
        foreach (var grade in grades)
        {
            gradeStrings.Add("Grade = " + grade);
        }
    }

    public void DisplayGraderProperties()
    {
        DisplayGrades();
        Console.WriteLine("==============================");
        GetFirstGrade();
        Console.WriteLine("==============================");
        Console.WriteLine(Count);
        Console.WriteLine("==============================");
        GetLastGrade();
        Console.WriteLine("==============================");
        SortGradesAscending();
        Console.WriteLine("==============================");
        FirstGradeAbove(90);
        Console.WriteLine("==============================");
        GetAllFailingGrades(75);
        Console.WriteLine("==============================");
        RemoveAllFailingGrades(75);
        Console.WriteLine("==============================");
        GradeChecker();
        Console.WriteLine("==============================");
        DisplayGradesWithString();
    }
}
