

#region Task1

var num = int.Parse(Console.ReadLine()!);


if (num % 5 == 0)
{
    Console.WriteLine("Divids");
}
else
{
    Console.WriteLine("Does not divide");
}

#endregion



#region Task2

var num1 = int.Parse(Console.ReadLine()!);
var num2 = int.Parse(Console.ReadLine()!);
var operatorString = Console.ReadLine()!;

if (operatorString == "/" || operatorString == "-")
{
    if (num2 == 0 || num1 == 0)
    {
        Console.WriteLine("Cannot divide by zero");
    }
    else
    {
        var highest = Math.Max(num1, num2);
        var lowest = Math.Min(num1, num2);

        if (operatorString == "/")
        {
            Console.WriteLine(highest / lowest);
        }
        else
        {
            Console.WriteLine(highest - lowest);
        }
    }


}
else
{
    if (operatorString == "+")
    {
        Console.WriteLine(num1 + num2);
    }
    else if (operatorString == "*")
    {
        Console.WriteLine(num1 * num2);
    }
    else
    {
        Console.WriteLine("Invalid operator");
    }
}

#endregion


#region Task3

var num3 = 10;
var num4 = 20;  

var numTemp = num3;
num3 = num4;
num4 = numTemp;

#endregion


#region Task4

var numToMultiply = int.Parse(Console.ReadLine()!);

foreach (var i in Enumerable.Range(1, 10))
{
    Console.WriteLine($"{numToMultiply} * {i} = {numToMultiply * i}");
}

#endregion

#region Task5

var numToEvenSqueare = int.Parse(Console.ReadLine()!);

for (var i = 1; i <= numToEvenSqueare; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i * i);
    }
}

#endregion