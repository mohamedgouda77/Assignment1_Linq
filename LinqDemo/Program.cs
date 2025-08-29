using Demo01;
using Demo01.Data;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using static Demo01.ListGenerator;
namespace LinqDemo
{
    internal class Program
    {
            
            #region Transformation Operators

            #region Q1

            //var result = ProductList.Select(product => product.ProductName);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q2
            //string[] words = { "aPPLE", "BLUeBeRrY", "cHeRry" };

            //var lowerword = words.Select(x => new
            //{
            //    lower = x.ToLower()
            //});

            //foreach (var item in lowerword)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q3
            //int[] numbersA = { 0, 2, 4, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var pairs = from A in numbersA
            //            from B in numbersB
            //            where A < B
            //            select A +" is less than "+ B;
            //foreach (var item in pairs)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q4
            //var result = CustomerList.SelectMany(customer => customer.Orders).Where(customer => customer.Total < 500.000m);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q5
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var matchresult= from x in Arr
            //                 where x == Arr[x]
            //                 select x;
            //foreach (var item in matchresult)
            //{
            //    Console.WriteLine(item);
            //}



            #endregion

            #endregion

            #region Restriction Operators

            #region Q1
            //var outosstock = ProductList.Where(product => product.UnitsInStock == 0);

            //foreach (var item in outosstock)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q2
            //var stockcost = ProductList.Where(product => product.UnitPrice > 3.00m);

            //foreach (var item in stockcost)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            #region Q3
            //int[] Arr = { 3, 4, 2, 0, 1, 5, 6 };

            //var values= from x in Arr
            //            where x == Arr[x]
            //            select x;
            //foreach (var value in values)
            //{
            //    Console.WriteLine(value);
            //}

            #endregion

            #region Q4

            //var result = ProductList.Select(product => new { product.ProductName });
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q5
            //var result = CustomerList.SelectMany(product => product.Orders).Where( date => date.OrderDate.Year == 1998);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #endregion

            #region Ordering Operators

            #region Q1
            //var result = ProductList.OrderBy(name => name.ProductName);
            // foreach (var item in result)
            // {
            //    Console.WriteLine(item);
            // }
            #endregion

            #region Q2
            //var result = ProductList.OrderByDescending(stock => stock.UnitsInStock);
            //foreach (var item in result)
            //{
            //  Console.WriteLine(item);
            //}

            #endregion

            #region Q3
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var result=from x in Arr
            //           orderby x.ToString()
            //           select x;

            //Console.WriteLine("Sorting By Alphapitical");
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine("-----------------------------------------------");

            //result= from x in Arr
            //        orderby x.Length
            //        select x;

            //Console.WriteLine("Sorting By Length");
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q4

            //var result = ProductList.OrderByDescending(category => category.Category).ThenByDescending(unitpricing => unitpricing.UnitPrice);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q5

            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result= from x in Arr
            //            orderby x.Length descending
            //            select x;
            //Console.WriteLine("Sorting By Length");
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //result =from x in Arr

            //        orderby x.ToLower() descending , x.Length
            //        select x;
            //Console.WriteLine("------------------------------------------------------");

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q6

            //string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" }; 

            //var result=from x in digits
            //           where  x[1] == 'i'
            //           select x;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #endregion

        
    }
}
