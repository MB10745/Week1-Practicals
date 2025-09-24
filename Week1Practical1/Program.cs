//Question 1
/*Console.WriteLine("Please enter your name : ");
string name = Console.ReadLine();
Console.WriteLine("Please enter your age? ");
int age = Convert.ToInt32(Console.ReadLine());
int ageAfter5 = age + 5;
Console.WriteLine($"Hello {name}, you will be {ageAfter5} in 5 years");*/

//Question 2
/*Console.WriteLine("Please enter your age: ");
int age = Convert.ToInt32(Console.ReadLine());

if ((age < 0) || (age > 110)) {
    Console.WriteLine("Invalid Input!!!");
}
else if (age < 13)
{
    Console.WriteLine("Child");
}
else if (age <= 19)
{
    Console.WriteLine("Teenager");
}
else
{
    Console.WriteLine("Adult");
}*/

//Question 3
/*Console.WriteLine("Please enter an integer: ");
int userNum = Convert.ToInt32(Console.ReadLine());

if (userNum < 0)
{
    Console.WriteLine("This is a negative number");
}
else if (userNum == 0)
{
    Console.WriteLine("This is zero");
}
else
{
    Console.WriteLine("This is a positive number");
}*/

//Question 4
/*Console.WriteLine("Enter a year: ");
int year = Convert.ToInt32(Console.ReadLine());

if (year < 0)
{
    Console.WriteLine($"{year} is an invalid input!!!");
}
else if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
{
    Console.WriteLine($"{year} is a leap year");
}
else
{
    Console.WriteLine($"{year} is NOT a leap year");
}*/

//Question 5
Console.WriteLine("Enter a number: ");
int num = Convert.ToInt32(Console.ReadLine());

if (num % 2 == 0)
{
    Console.WriteLine($"The number {num} is even");
}
else
{
    Console.WriteLine($"The number {num} is odd");
}