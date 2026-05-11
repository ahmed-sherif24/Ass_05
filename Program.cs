
using System.Security.Cryptography.X509Certificates;

namespace Ass_05

{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Q1:
            //Console.WriteLine("choose the number of the day (1-7) ");
            //int dayNumber = int.Parse(Console.ReadLine());
            //Console.WriteLine($"Day :  (DaysOfWeek) dayNumber");

            //var exs = dayNumber switch
            //{
            //    1 => "It is Weekend",
            //    7 => "It is Weekend",
            //    _=> "It is Work day"
            //};
            //Console.WriteLine(exs);
            #endregion

            #region Q2:

            //Console.WriteLine("enter the size f the array ");
            //int size = int.Parse(Console.ReadLine());
            //int[] Numbers = new int[size];


            //for (int i = 0; i < size; i++)
            //{
            //    Console.WriteLine($"enter the number[{i}]");
            //    int x = int.Parse(Console.ReadLine());
            //    Numbers[i] = x;
            //}
            //double avg = Numbers.Sum() / size;

            //Console.WriteLine($" the sum of the numbers =  {Numbers.Sum()}");
            //Console.WriteLine($" the avg of the numbers =  {avg}");
            //Console.WriteLine($" the max of the numbers =  {Numbers.Max()}");
            //Console.WriteLine($" the min of the numbers =  {Numbers.Min()}");
            //Console.WriteLine("the reverse of numbers : ");
            //for (int i = size - 1; i >= 0;i--)
            //{
            //    Console.WriteLine(Numbers[i]);
            //}

            #endregion

            #region Q3:

            //int[,] grades = new int[3, 4]; 

            //for (int i = 0;i<3;i++)
            //{
            //    int score = 0;
            //    float avg = 0;
            //    Console.WriteLine($"enter the grade of student {i+1}");
            //    for  (int j = 0;j<4;j++)
            //    {
            //        Console.WriteLine($"enter grade {j+1}");
            //        score = int.Parse( Console.ReadLine() );
            //        grades[i,j] = score;
            //        avg += score;
            //    }
            //    Console.WriteLine($"average of student {i+1} = {avg/4}");
            //}
            //float sum = 0;
            //foreach (int i in grades)
            //{
            //    sum += i;
            //}
            //Console.WriteLine($"the overall averal for the class = {sum/12}");
            #endregion

            #region Q4:

            //double Calculator(double x, double y, char op)
            //{
            //    try
            //    {
            //        double result = op switch
            //        {
            //            '+' => x + y,
            //            '-' => x - y,
            //            '*' => x * y,
            //            '/' => y!=0? x/y : throw new DivideByZeroException(),
            //            _ => 0

            //        };
            //        return result;

            //    }

            //    catch (Exception ex) 
            //    {
            //        Console.WriteLine(ex.Message);
            //        return 0;
            //    }


            //}
            //Console.WriteLine("enter the frist number ");
            //double x = double.Parse(Console.ReadLine());
            //Console.WriteLine("enter the second number ");
            //double y = double.Parse(Console.ReadLine());

            //Console.WriteLine("enter the operation (+,-,*,/) ");
            //char op = char.Parse(Console.ReadLine());
            //double result = Calculator(x, y, op);
            //Console.WriteLine($"{x} {op} {y} = {result}");


            #endregion

            #region Q5:
            //void CalculateCircle(double radius, out double area, out double circumference)
            //{
            //    area = Math.Pow(radius, 2) * Math.PI;
            //    circumference = radius * 2 * Math.PI;

            //}

            //Console.WriteLine("enter the radius : ");
            //double raduis = double.Parse(Console.ReadLine());
            //CalculateCircle(raduis, out double area, out double circumference);
            //Console.WriteLine($"the area = {area:f2}");
            //Console.WriteLine($"the circumference = {circumference:f2}");
            #endregion






        }
    }
}
