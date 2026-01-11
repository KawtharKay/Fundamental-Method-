// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
// METHOD
// Question 1
// void PrintName(string name)
// {
//     Console.WriteLine($"Hello, {name}");
// }
// PrintName("Peter!");

// // Question 2
// int GetMax(int a, int b)
// {
//     if (a > b)
//     {
//         return a;
//     }
//     return b;
// }

// // Question 3
// string PrintNameOfLastDigit(int digit)
// {
//     int lastDigit = digit % 10;
//     lastDigit
// }

// Question 4
// int GetNumberOfTimesANumberOccured(int[] numbers, int num)
// {
//     int count = 0;
//     foreach (var number in numbers)
//     {
//         if (number == num)
//         {
//             count ++;
//         }
//     }
//     return count;
// }
// int[] numberss = {2, 4, 4, 8, 4, 3, 9, 5, 6, 7,};
// int numm = 4;
// int result = GetNumberOfTimesANumberOccured(numberss, numm);
// Console.WriteLine(result);

// Question 5
// bool CheckGreaterElement(int[] numbers, int num)
// {
//     for (int i = 0; i < numbers.Length; i++)
//     {
//         if(num > numbers[i] && num > num - 1)
//         {
//             return true;
//         }
//     }
//     return false;
// }
// int[] numbers = {3, 4, 2, 6, 5, 7};
// int number = 1;
// Console.WriteLine(CheckGreaterElement(numbers, number));

// Question 7
void PrintDigitInReversedOrder(int digits)
{
    while (digits >= 0)
    {
        int modulos = digits % 10;
        digits /= 10;
    }
}
PrintDigitInReversedOrder(512);