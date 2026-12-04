namespace C50_GSat_Basics04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            #endregion

            #region Question 2

            //int[,] shelfCopies =
            //{
            //  { 3, 5 },
            //  { 1, 4 }
            //};

            //Console.WriteLine(shelfCopies[1, 0]);

            #endregion

            #region Question 3
            //static void PrintWelcomMessage()
            //{
            //    Console.WriteLine("Welcom to the library!");
            //}
            //PrintWelcomMessage();
            #endregion

            #region Question 4
            //static void PrintBookTitle(string title) 
            //{
            //    Console.WriteLine("Book title: " + title);
            //}
            //PrintBookTitle("Clean Code");
            #endregion

            #region Question 5
            //static void AddBonusPages(int pages)
            //{
            //    pages += 50;
            //}
            //int pages = 400;
            //AddBonusPages(pages);
            //Console.WriteLine(pages);

            #endregion

            #region Question 6
            //static void ApplyDiscount(double[] prices)
            //{
            //    prices[0] -= 5;
            //}
            //double[] prices = { 25.5, 40.0 };
            //ApplyDiscount(prices);
            //Console.WriteLine(prices[0]);

            #endregion

            #region Question 7
            //static void AddBonusPagesByRef(ref int pages)
            //{
            //    pages += 50;
            //}
            //int pages = 400;
            //AddBonusPagesByRef(ref pages);
            //Console.WriteLine(pages);

            #endregion

            #region Question 8
            //static void ReplaceArray(ref double[] prices)
            //{
            //    prices = new double[] { 10.0, 12.5, 15.0 };
            //}
            //double[] prices = { 25.5, 40.0 };
            //ReplaceArray(ref prices);
            //Console.WriteLine(prices.Length);

            #endregion

            #region Question 9 
            //static bool TryGetPrice(string title , out double price) 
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
            //}
            //bool found = TryGetPrice("Clean Code", out double price);
            //if (found) 
            //{
            //    Console.WriteLine(price);
            //}
            #endregion

            #region Question 10
            //static void PrintBookInfo(string title , int pages = 300)
            //{
            //    Console.WriteLine("Title: " + title);
            //    Console.WriteLine("Pages: " + pages);
            //}
            //PrintBookInfo("Clean Code");
            //PrintBookInfo("Refactoring", 464);

            #endregion

            #region Question 11
            //static void PrintBookInfo(string title, int pages = 300)
            //{
            //    Console.WriteLine("Title: " + title);
            //    Console.WriteLine("Pages: " + pages);
            //}
            //PrintBookInfo(pages: 464, title: "Clean Code");
            #endregion

            #region Question 12
            static void PrintAllTitles(params string[] titles) 
            {
                foreach (string title in titles) 
                {
                    Console.WriteLine(title);
                }
            }
            PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
            #endregion
        }
    }
}
