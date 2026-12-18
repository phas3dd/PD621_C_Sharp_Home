#region Task 1
Console.WriteLine("It's easy to win forgiveness for being wrong;");
Console.WriteLine("being right is what gets you into real trouble.");
Console.WriteLine("Bjarne Stroustrup");
#endregion
#region Task 2
Console.Write("Enter number 1: ");
int a = int.Parse(Console.ReadLine());

Console.Write("Enter number 2: ");
int b = int.Parse(Console.ReadLine());

Console.Write("Enter number 3: ");
int c = int.Parse(Console.ReadLine());

Console.Write("Enter number 4: ");
int d = int.Parse(Console.ReadLine());

Console.Write("Enter number 5: ");
int e = int.Parse(Console.ReadLine());

int sum = a + b + c + d + e;
int max = Math.Max(Math.Max(Math.Max(Math.Max(a, b), c), d), e);
int min = Math.Min(Math.Min(Math.Min(Math.Min(a, b), c), d), e);
long product = a * b * c * d * e;

Console.WriteLine($"Sum: {sum}");
Console.WriteLine($"Maximum: {max}");
Console.WriteLine($"Minimum: {min}");
Console.WriteLine($"Product: {product}");
#endregion
#region Task 3
Console.Write("Enter a six-digit number: ");
int number = int.Parse(Console.ReadLine());

int reversed = 0;

while (number > 0)
{
    int digit = number % 10;
    reversed = reversed * 10 + digit;
    number = number / 10;
}

Console.WriteLine($"Reversed number: {reversed}");
#endregion
#region Task 4
Console.Write("Enter the start of the range: ");
int pos1 = int.Parse(Console.ReadLine());

Console.Write("Enter the end of the range: ");
int pos2 = int.Parse(Console.ReadLine());

int x = 0;
int y = 1;

while (x <= pos2)
{
    if (x >= pos1)
    {
        Console.Write($"{x} ");
    }

    int next = x + y;
    x = y;
    y = next;
}
#endregion
#region Task 5
Console.Write("Enter number 1: ");
int num1 = int.Parse(Console.ReadLine());

Console.Write("Enter number 2: ");
int num2 = int.Parse(Console.ReadLine());

for (int i = num1; i <= num2; i++)
{
    for (int j = 0; j < i; j++)
    {
        Console.Write(i + " ");
    }

    Console.WriteLine();
}
#endregion
#region Task 6
Console.Write("Enter the length of the line: ");
int length = int.Parse(Console.ReadLine());

Console.Write("Enter the fill character: ");
char symbol = char.Parse(Console.ReadLine());

Console.Write("Enter the direction (1 - horizontal, 2 - vertical): ");
int direction = int.Parse(Console.ReadLine());

for (int i = 0; i < length; i++)
{
    Console.Write(symbol);

    if (direction == 1)
    {
    }
    else if (direction == 2)
    {
        Console.WriteLine();
    }
}
#endregion