
#region Task 1

Console.WriteLine();
Console.WriteLine("-------------------- Task 1 --------------------");
Console.WriteLine();

int[] arr = new int[10];
Random random = new Random();
for (int i = 0; i < arr.Length; i++)
{
    arr[i] = random.Next(1, 100);
    Console.Write(arr[i] + " ");
}
Console.WriteLine();

int countEven = 0;
int countOdd = 0;
int countUnic = 0;

for (int i = 0; i < arr.Length; i++)
{
    if (arr[i] % 2 == 0)
    {
        countEven += 1;
    }
    if (arr[i] % 2 != 0)
    {
        countOdd += 1;
    }
}
bool isUnic = true;
for (int i = 0; i < arr.Length; i++)
{
    for (int j = i + 1; j < arr.Length; j++)
    {
        if (arr[i] == arr[j])
        {
            isUnic = false;
            // break;
        }
    }
    if (isUnic)
    {
        countUnic++;
    }

}
Console.WriteLine($"Count even: {countEven}");
Console.WriteLine($"Count odd: {countOdd}");
Console.WriteLine($"Count unic: {countUnic}");
Console.WriteLine();


#endregion
#region Task 2

Console.WriteLine("-------------------- Task 2 --------------------");
Console.WriteLine();
int[] arr2 = new int[20];
Random random2 = new Random();
for (int i = 0; i < arr2.Length; i++)
{
    arr2[i] = random2.Next(1, 100);
    Console.Write(arr2[i] + " ");
}
Console.WriteLine();

int count = 0;
Console.Write("Enter number: ");
int num = int.Parse(Console.ReadLine()!);

for (int i = 0; i < arr2.Length; i++)
{
    if (arr2[i] < num)
    {
        count += 1;
    }
}
Console.WriteLine($"Count of numbers less than {num}: {count}");

Console.WriteLine();

#endregion
#region Task 3

Console.WriteLine("-------------------- Task 3 --------------------");
Console.WriteLine();
int[] A = new int[5];
Random random3 = new Random();
for (int i = 0; i < A.Length; i++)
{
    Console.Write($"Enter number {i + 1}: ");
    A[i] = int.Parse(Console.ReadLine()!);
}
Console.WriteLine();
Console.WriteLine("One dimension array: ");
Console.WriteLine();
for (int i = 0; i < A.Length; i++)
{
    Console.Write(A[i] + " ");
}
int A_product = 1;
int A_sum_even = 0;
Console.WriteLine();
Console.WriteLine();
Console.WriteLine($"Max element --> {A.Max()}");
Console.WriteLine($"Min element --> {A.Min()}");
Console.WriteLine($"Sum element --> {A.Sum()}");
for (int i = 0; i < A.Length; i++)
{
    A_product *= A[i];
} Console.WriteLine($"Product element --> {A_product}");
for (int i = 0; i < A.Length; i++)
{
    if (A[i] % 2 == 0)
    {
        A_sum_even += A[i];
    }
} Console.WriteLine($"Sum even element --> {A_sum_even}");
Console.WriteLine();


double[,] B = new double[3, 4];
Random random4 = new Random();
Console.WriteLine("Two dimension array: ");
Console.WriteLine();
for (int i = 0; i < B.GetLength(0); i++)
{
    for (int j = 0; j < B.GetLength(1); j++)
    {
        B[i, j] = Math.Round((random.Next(50, 100) + random.NextDouble()), 2);
        Console.Write(B[i, j] + " ");
    }
    Console.WriteLine();
}
Console.WriteLine();
int B_product = 1;
double max = B[0, 0];
double min = B[0, 0];
double B_sum_odd = 0;
foreach (double item in B)
{
    if (item > max) max = item;
}Console.WriteLine($"Max element --> {max}");
foreach (double item in B)
{
    if (item < min) min = item;
}Console.WriteLine($"Min element --> {min}");
for (int i = 0; i < B.GetLength(0); i++)
{
    for (int j = 0; j < B.GetLength(1); j++)
    {
        B_product *= (int)B[i, j];
    }
}
Console.WriteLine($"Product element --> {B_product}");
for (int i = 0; i < B.GetLength(0); i++)
{
    for (int j = 1; j < B.GetLength(1); j++)
    {
        if (j % 2 != 0)
        {
            B_sum_odd += B[i, j];
        }
    }
}Console.WriteLine($"Sum odd columns --> {B_sum_odd}");
Console.WriteLine();

#endregion
#region Task 4

Console.WriteLine("-------------------- Task 4 --------------------");
Console.WriteLine();

int[,] array = new int[5, 5];
Random random5 = new Random();
for (int i = 0; i < array.GetLength(0); i++)
{
    for (int j = 0; j < array.GetLength(1); j++)
    {
        array[i, j] = random5.Next(-100, 100);
        Console.Write(array[i, j] + " ");
    }
    Console.WriteLine();
}
Console.WriteLine();

int minimum = array[0, 0];
int maximum = array[0, 0];
int minPos = 0;
int maxPos = 0;

int index = 0;
foreach (int item in array)
{
    if (item < minimum)
    {
        minimum = item;
        minPos = index;
    }
    if (item > maximum)
    {
        maximum = item;
        maxPos = index;
    }
    index++;
}

int start = Math.Min(minPos, maxPos);
int end = Math.Max(minPos, maxPos);

int sum = 0;
index = 0;
foreach (int item in array)
{
    if (index > start && index < end)
    {
        sum += item;
    }
    index++;
}

Console.WriteLine($"Min element --> {minimum}");
Console.WriteLine($"Max element --> {maximum}");
Console.WriteLine($"Sum between --> {sum}");
Console.WriteLine();
#endregion
#region Task 5

Console.WriteLine("-------------------- Task 5 --------------------");
Console.WriteLine();

int[] array1 = new int[30];
Random random6 = new Random();
for (int i = 0; i < array1.Length; i++)
{
    array1[i] = random6.Next(1, 100);
    Console.Write(array1[i] + " ");
}
Console.WriteLine();
Console.WriteLine();
int count_5 = 0;
int minimal = array1.Min();
for (int i = 0; i < array1.Length; i++)
{
    if (minimal - 5 == array1[i] || minimal + 5 == array1[i])
    {
        count_5 += 1;
    }
}
Console.WriteLine($"Count of elements that differ by 5 from the minimum: {count_5}");
Console.WriteLine();
Console.WriteLine("------------------------------------------------");
Console.WriteLine();
Console.WriteLine();

#endregion