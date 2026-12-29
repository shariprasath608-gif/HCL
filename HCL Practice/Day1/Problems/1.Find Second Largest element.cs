using System;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] arr = Array.ConvertAll(
            Console.ReadLine().Split(' '), int.Parse);

        int? largest = null;
        int? secondLargest = null;

        for (int i = 0; i < n; i++)
        {
            if (largest == null || arr[i] > largest)
            {
                secondLargest = largest;
                largest = arr[i];
            }
            else if (arr[i] != largest &&
                     (secondLargest == null || arr[i] > secondLargest))
            {
                secondLargest = arr[i];
            }
        }

        if (secondLargest == null)
            Console.WriteLine("No second largest element");
        else
            Console.WriteLine("Second largest element: " + secondLargest);
    }
}
