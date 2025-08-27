namespace StriverDSASheetWithCSharp.Lecture_4___Basic_Maths;

public class Lecture4_1
{
    public int CountDigit(int n)
    {
        if (n == 0)
            return 1;
        
        int count = 0;
        while (n > 0)
        {
            n = n / 10;
            count++;
        }

        return count;
    }

    public void RunProgram()
    {
        Console.Write("Enter a positive number: ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine("Count of Digits: "+CountDigit(n));
    }
}