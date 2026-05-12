using System;
using System.Collections.Generic;

class Program
{
   
    static void BubbleSort(List<char> list)
    {
        for (int i = 0; i < list.Count - 1; i++)
        {
            for (int j = 0; j < list.Count - i - 1; j++)
            {
                if (list[j] > list[j + 1])
                {
                    char temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }
    }

    static void Main()
    {
        Console.Write("Введіть рядок: ");
        string input = Console.ReadLine();

      
        List<char> chars = new List<char>(input);

       
        BubbleSort(chars);

        Console.WriteLine("\nВідсортований рядок:");
        foreach (char c in chars)
        {
            Console.Write(c);
        }

        Console.WriteLine("\n\nСтиснення:");

       
        List<string> compressed = new List<string>();

        int count = 1;

        for (int i = 0; i < chars.Count; i++)
        {
          
            if (i < chars.Count - 1 && chars[i] == chars[i + 1])
            {
                count++;
            }
            else
            {
              
                compressed.Add(chars[i] + "" + count);
                count = 1;
            }
        }

      
        foreach (string item in compressed)
        {
            Console.Write(item);
        }

        Console.WriteLine();
    }
}