namespace assignment01_LinQ
{
    using assignment01_LinQ.Data;
    using System.Collections;
    using System.Runtime.Intrinsics.Arm;
    using System.Threading;
    using static assignment01_LinQ.Data.ListGenerator;
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Restriction Operators
            #region Q1
            //var re = ProductList?.Where(c => c.UnitsInStock == 0);
            //foreach (var i in re)
            //    Console.WriteLine(i);
            #endregion

            #region Q-2

            //var re = ProductList?.Where(c => c.UnitsInStock == 0&&c.UnitPrice>3.000m );
            //foreach (var i in re)
            //    Console.WriteLine(i);


            #endregion

            #region Q-3
            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //for (int i = 0; i < Arr.Length; i++) 
            //{
            //    if (Arr[i].Length < i) {

            //        Console.WriteLine(Arr[i]);
            //    }
            //}

            #endregion

            #endregion


            #region Ordering Operators

            #region Q-1
            //var result = ProductList?.OrderBy(c => c.ProductName);
            //foreach (var item in result)

            //    Console.WriteLine(item);

            #endregion
            #region Q-2
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //Array.Sort(Arr,StringComparer.OrdinalIgnoreCase);
            //foreach (var item in Arr)
            //{
            //    Console.WriteLine(item);
            //}



            #endregion

            #region Q-3
            //var result = ProductList?.OrderByDescending(c => c.UnitPrice);
            //foreach (var item in result)

            //    Console.WriteLine(item);


            #endregion

            #region Q-4
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var re = Arr.OrderBy(c => c.Length).ThenBy(c => c[0]) ;
            //foreach (var item in re)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q-5
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var re = Arr.OrderBy(x=>x.Length).ThenBy(x=> StringComparer.OrdinalIgnoreCase);
            //foreach (var item in re)
            //{
            //    Console.WriteLine(item);
            //}





            #endregion
            #region Q-6
            //var t = ProductList.OrderBy(c => c.Category).ThenByDescending(u => u.UnitPrice);
            //foreach (var i in t)
            //{
            //    Console.WriteLine(i);

            //}


            #endregion
            #region Q-7
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var re = Arr.OrderBy(x => x.Length).ThenBy(x=>StringComparer.OrdinalIgnoreCase);
            //foreach (var i in Arr)
            //{
            //    Console.WriteLine(i);

            //}
            #endregion
            #region Q-8



            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var re = Arr.OrderBy(x => x.Contains('i')).Reverse() ;
            //foreach (var item in re )
            //{
            //    Console.WriteLine(item);
            //}

            #endregion




            #endregion


            #region Transformation Operators

            #region Q-1

            //var name = ProductList.Select(x => x.ProductName);
            //foreach (var item in name)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion


            #region Q-2
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var transfor = words.Select(x=>new { 
            //normal=x,
            //upper=x.ToUpper(),
            //lower=x.ToLower(),


            //});

            //foreach (var item in transfor)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion


            #region Q-3


            //var product = ProductList.Select(x => new { 
            // Price=x.UnitPrice,
            //x.ProductName,
            //x.ProductID

            //});
            //foreach (var item in product)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion



            #region Q-4
            ////ArrayList Arr =new ArrayList{ 5.0, 4.544, 14f, 3.5m, 9, 8, 6, 7, 2, 0 };
            ////  for (int i = 0; i < Arr.Count; i++) 
            ////  {
            ////    bool c = (Arr[i].GetType() == "System.Int32");
            ////  }

            // غيرت في سؤال عشان كله رقم سليم بس مش فاهم مطلوب






            #endregion

            #region Q-5
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //for (int i = 0; i < numbersA.Length; i++) {
            //    for (int j = 0; j < numbersB.Length; j++) {

            //        if (numbersA[i] < numbersB[j])
            //            Console.WriteLine($"{numbersA[i]} is less than {numbersB[j]} ");

            //    }
            //}



            #endregion

            #region Q-6
            //var ord = from o in CustomerList

            //          from i in o.Orders
            //          where i.Total < 500.00m
            //          select new {o.Orders,i.Total };

            //foreach (var item in ord)
            //{
            //    Console.WriteLine(item);
            //}
            //// مش عايز يجيب بيانات اوردر كلها

            #endregion



            #region Q-7
            //var ord = from g in CustomerList
            //          from f in g.Orders
            //          where f.OrderDate.Year >= 1998
            //          select new { f.OrderDate, g.Orders };

            //foreach (var item in ord)
            //{
            //    Console.WriteLine(item);
            //}
            //// نفس كلام لي قبلها 



            #endregion











            #endregion













        }
    }
}
