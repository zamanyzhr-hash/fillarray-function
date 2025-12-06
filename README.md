📌 Random Array Generator — C# Application

✔ Overview

This C# console application generates an integer array and fills it with random values using a dedicated method.
The application demonstrates:

Recursion

Method structure

Use of Random.Next()

Clean and organized code design



---

🔧 Features

Creates an integer array with a fixed size

Fills the array using a recursive method

Prints all array elements using another recursive method

No loops are used inside the Main method

Simple and readable structure



---

📘 How It Works

1. The program creates an integer array with a specific length.


2. FillArrayRandom() assigns a random number to each element using recursion.


3. PrintArray() prints all elements recursively.


4. Random values are generated using Random.Next(1, 101).




---

🧩 Code Example

using System;

class Program
{
    static Random rnd = new Random();

    static void FillArrayRandom(int[] arr, int index = 0)
    {
        if (index >= arr.Length)
            return;

        arr[index] = rnd.Next(1, 101); 
        FillArrayRandom(arr, index + 1);
    }

    static void PrintArray(int[] arr, int index = 0)
    {
        if (index >= arr.Length)
        {
            Console.WriteLine();
            return;
        }

        Console.Write(arr[index] + " ");
        PrintArray(arr, index + 1);
    }

    static void Main()
    {
        int[] numbers = new int[10];

        FillArrayRandom(numbers);
        PrintArray(numbers);
    }
}


---

▶️ How to Run

1. Copy the code into a .cs file


2. Open it in Visual Studio / VS Code / Rider


3. Build and run the project


4. The program will print 10 random values between 1 and 100




---

📝 Notes

You can change the random range by modifying rnd.Next(min, max).

This project is useful for learning recursion and method structure in C#.

No loops are used in the main function for higher code clarity.



---

If you want, I can also create a short version, a formal academic version, or a presentation-friendly version for you 😊
