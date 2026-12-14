
using System;

class Program
{
    static void Main()
    {
        // Q1: One Dimensional Array
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices[1]);

        // Q2: Multidimensional Array
        int[,] shelfCopies = {
            { 3, 5 },
            { 1, 4 }
        };
        Console.WriteLine(shelfCopies[1, 0]);

        // Q3: Method without Parameters
        PrintWelcomeMessage();

        // Q4: Method with Parameters
        PrintBookTitle("Clean Code");

        // Q5: Passing by Value
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages); // 400

        // Q6: Passing Reference Type by Value
        double[] bookPrices = { 25.5, 40.0 };
        ApplyDiscount(bookPrices);
        Console.WriteLine(bookPrices[0]); // 20.5

        // Q7: Passing Value Type by ref
        pages = 400;
        AddBonusPagesByRef(ref pages);
        Console.WriteLine(pages); // 450

        // Q8: Passing Reference Type by ref
        ReplaceArray(ref bookPrices);
        Console.WriteLine(bookPrices.Length); // 3

        // Q9: Optional Parameters
        PrintBookInfo("Clean Code");
        PrintBookInfo("C# Basics", 250);

        // Q10: Named Arguments
        PrintBookInfo(pages: 350, title: "Programming");
    }

    // Q3 Method
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    // Q4  Method
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    // Q5 Method
    static void AddBonusPages(int pages)
    {
        pages = pages + 50;
       
    }

    // Q6 Method
    static void ApplyDiscount(double[] prices)
    {
        prices[0] = prices[0] - 5;
       
    }

    // Q7 Method
    static void AddBonusPagesByRef(ref int pages)
    {
        pages = pages + 50;
        
    }

    // Q8 Method
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    // Q9 and Q10 Method
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine($"Book title: {title}, Pages: {pages}");
    }
}
