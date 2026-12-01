using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c__basics_3
{
    internal class Program
    {


        static void Main(string[] args)
        {
            #region // Question 1


            //double[] prices = { 25.5, 40.0, 33.75 };

            //Console.WriteLine(prices[1]);
            #endregion

            #region // Question 2 
            //            //Question2
            //            int[,] shelfCopies =
            //{
            //    { 3, 5 },
            //    { 1, 4 }
            //};

            //            Console.WriteLine(shelfCopies[1, 0]);

            #endregion

            #region Question 3
            //Question3



            //static void PrintWelcomeMessage()
            //{
            //    Console.WriteLine("Welcome to the Library!");

            //}
            #endregion

            #region Question 4
            //Question 4

            //    PrintBookTitle("Clean Code");



            //}

            //static void PrintBookTitle(string title)
            //{
            //    Console.WriteLine("Book title: " + title);


            #endregion

            #region  Question 5
            //Question 5
            //    int pages = 400;

            //    AddBonusPages(pages);

            //    Console.WriteLine(pages);

            //}
            //static void AddBonusPages(int pages)
            //{
            //    pages = pages + 50;

            //}
            #endregion

            #region Question 6
            //Question 6
            //    double[] discountPrices = { 25.5, 40.0 };

            //    ApplyDiscount(discountPrices);

            //    Console.WriteLine(discountPrices[0]);



            //}
            //static void ApplyDiscount(double[] prices)
            //{
            //    prices[0] = prices[0] - 5;
            //}
            #endregion

            #region   Question 7
            //Question 7

            //int pages = 400;

            //    AddBonusPagesByRef(ref pages);

            //    Console.WriteLine(pages);


            //}

            //static void AddBonusPagesByRef(ref int pages)
            //{
            //    pages = pages + 50;
            //}

            #endregion

            #region  question 8
            // question 8
            //    ReplaceArray(ref discountPrices);

            //    Console.WriteLine(discountPrices.Length);



            //}

            //static void ReplaceArray(ref double[] prices)
            //{
            //    prices = new double[] { 10.0, 12.5, 15.0 };
            //}

            #endregion

            //    double bookPrice;

            //    bool found = TryGetPrice("Clean Code", out bookPrice);

            //    if (found)
            //    {
            //        Console.WriteLine(bookPrice);
            //    }

            //}
            //#region question 9
            //// question 9
            //static bool TryGetPrice(string title, out double price)
            //{
            //    if (title == "Clean Code")
            //    {
            //        price = 25.5;
            //        return true;
            //    }
            //    else
            //    {
            //        price = 0;
            //        return false;
            //    }
            //#endregion
            //    PrintBookInfo("Clean Code");
            //}
            //static void PrintBookInfo(string title, int pages = 300)
            //{
            //    Console.WriteLine("Title: " + title + ", Pages: " + pages);
            //}
            //    PrintBookInfo(pages: 500, title: "Clean Code");
            //}
            //static void PrintBookInfo(string title, int pages = 300)
            //{
            //    Console.WriteLine("Title: " + title + ", Pages: " + pages);
            //}
            PrintAllTitles("Clean Code", "C# Basics", "OOP Guide");
        }

        static void PrintAllTitles(params string[] titles)
        {
            for (int i = 0; i < titles.Length; i++)
            {
                Console.WriteLine(titles[i]);
            }
        }
    }
}

