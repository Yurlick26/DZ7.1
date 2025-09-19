//Task 1

Random rand = new Random();
int[] arr = new int[10];


for (int i = 0; i < arr.Length; i++)
{
    arr[i] = rand.Next(-10, 11);
}


Console.WriteLine("Elements with even indices:");
for (int i = 0; i < arr.Length; i += 2)
{
    Console.WriteLine($"arr[{i}] = {arr[i]}");
}


//Task 2 

//int[,] table = new int[9, 9];

//for (int i = 0; i < 9; i++)
//{
//    for (int j = 0; j < 9; j++)
//    {
//        table[i, j] = (i + 1) * (j + 1);
//        Console.Write(table[i, j] + "\t");
//    }
//    Console.WriteLine();
//}

//Task 3 

//int[,] table = new int[9, 9];

//for (int i = 0; i < 9; i++)
//{
//    for (int j = 0; j < 9; j++)
//    {
//        table[i, j] = (i + 1) * (j + 1);
//        Console.Write(table[i, j] + "\t");
//    }
//    Console.WriteLine();
//}

//Task 5

//enum Days { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

//class Program2
//{
//    static void Main()
//    {
//        Console.Write("Enter the number of days: ");
//        int days = int.Parse(Console.ReadLine());

//        Days result = (Days)(days % 7); 
//        Console.WriteLine(result);
//    }
//}


