float average;
float totalGrades = 0;
float num = 0;
float div = 0;
float grade = 0;
float coef = 0;

Console.WriteLine("Average Calculator V1.0 Made by Error_7");

while(grade!=-1)
{
    num++;
    Console.WriteLine($"Enter the grade n°{num} (type -1 to stop) :");
    grade = float.Parse(Console.ReadLine());
    if (grade!=-1)
    {
        Console.WriteLine();
        Console.WriteLine($"Enter the coefficient for grade n°{num} :");
        coef = float.Parse(Console.ReadLine());

        grade = grade * coef;
        totalGrades = totalGrades + grade;
        div = div + coef;
        average = totalGrades / div;

        Console.WriteLine();
        Console.WriteLine($"For now, the average is : {average}/20");
        Console.WriteLine();
    } else
    {
        num--;
        Console.WriteLine();
    }
}

average = totalGrades / div;
Console.WriteLine($"There is a total of {num} grades, with an average of {average}/20");
Console.WriteLine("Press a key to close this window...");
Console.ReadKey();