namespace StriverDSASheetWithCSharp;

public class Lecture3
{
    public void studentGrade(int marks)
    {
        if (marks >= 90)
        {
            Console.WriteLine("Grade A");
        }
        else if (marks >= 70)
        {
            Console.WriteLine("Grade B");
        }
        else if (marks >= 50)
        {
            Console.WriteLine("Grade C");            
        }
        else if (marks >= 35)
        {
            Console.WriteLine("Grade D");
        }
        else
        {
            Console.WriteLine("Fail");
        }
    }
    public void RunProgram()
    {
        Console.WriteLine("Enter your Marks: ");
        int marks = int.Parse(Console.ReadLine());
        this.studentGrade(marks);
    }
}