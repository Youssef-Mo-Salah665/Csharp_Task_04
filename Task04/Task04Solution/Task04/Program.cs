using System;

namespace Task04
{
    internal class Program
    {
        static void Main()
        {
            #region Problem01
            //int[] arr1 = new int[4];
            //arr1[0] = 1;   
            //arr1[1] = 2;
            //arr1[2] = 3;
            //arr1[3] = 4;
            //Console.WriteLine("arr1 ");
            //for (int i = 0; i < 4; i++)
            //{
            //    Console.WriteLine(arr1[i]);
            //}

            //int[] arr2 = new int[] { 1, 2, 3, 4 };
            //Console.WriteLine("arr2 ");
            //for (int i = 0; i < 4; i++)
            //{
            //    Console.WriteLine(arr2[i]);
            //}

            //int[] arr3 = { 1, 2, 3, 4 };
            //Console.WriteLine("arr3 ");
            //for (int i = 0; i < 4; i++)
            //{
            //    Console.WriteLine(arr3[i]);
            //} 
            #endregion

            #region Problem02
            //int[] arr1 = { 1, 2, 3 };
            //int[] arr2 = { 2, 4, 6 };
            //Console.WriteLine("arr1 before coby");
            //for (int i = 0; i < 3; i++)
            //{ 
            //    Console.WriteLine(arr1[i]);
            //}
            //Console.WriteLine("arr2 before coby");
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine(arr2[i]);
            //}
            //arr2 = arr1;
            //Console.WriteLine("coby arr2 = arr1");
            //Console.WriteLine("arr2 after coby");
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine(arr2[i]);
            //}
            //Console.WriteLine("modifying one affects the other ?? YES");
            //Console.WriteLine("modifying element 1 in arr2");
            //arr2[0] = 10;
            //Console.WriteLine("arr2 modefy " + arr2[0] + " arr1 result " + arr1[0]);
            ////-------------------Colone Methode------------ 
            //int[] ArrCol1 = {1,2,3};
            //int[] ArrCol2 = {4,5,6};
            //Console.WriteLine("ArrCol1 before coby");
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine(ArrCol1[i]);
            //}
            //Console.WriteLine("ArrCol2 before coby");
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine(ArrCol2[i]);
            //}
            //ArrCol2 = (int[])ArrCol1.Clone();
            //Console.WriteLine("coby ArrCol2 = (int[])ArrCol1.Clone()");
            //Console.WriteLine("ArrCol2 after coby");
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine(ArrCol2[i]);
            //}
            //Console.WriteLine("modifying one affects the other ?? NO");
            //Console.WriteLine("modifying element 1 in arr2");
            //ArrCol2[0] = 10;
            //Console.WriteLine("ArrCol2 modefy " + ArrCol2[0] + " ArrCol1 result " + ArrCol1[0]); 
            #endregion

            #region Problem03

            //int[,] StGrade = new int[3,3];
            //for (int i = 0; i < StGrade.GetLength(0); i++ )
            //{
            //    Console.WriteLine($"Student Number {i+1}");
            //    for (int j = 0; j<StGrade.GetLength(1);)
            //    {
            //        Console.WriteLine($"Subject Number {j+1}");
            //        bool flag = int.TryParse(Console.ReadLine(), out StGrade[i, j]);
            //        if (flag && StGrade[i, j] >= 0)
            //            j++;
            //    }
            //}
            //for (int i = 0;i < StGrade.GetLength(0);i++ )
            //{
            //    Console.WriteLine($"Grades of Student Number {i+1} ");
            //    for (int j = 0; j<StGrade.GetLength(1);j++ )
            //    {
            //        Console.WriteLine($"Grade of Subject Number {j+1} is {StGrade[i,j]} ");

            //    }
            //} 
            #endregion

            #region problem04
            //int[] arr = { 4, 1, 3, 5, 2 };
            //int[] arr2 = new int[5];
            //Console.WriteLine("Original arr ");
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}
            //Console.WriteLine("Array.Sort -> Sorted Array");
            //Array.Sort(arr);
            //foreach (int i in arr)
            //    Console.WriteLine(i);
            //Console.WriteLine("Array.Reverse -> Reversed Array");
            //Array.Reverse(arr);
            //foreach (int i in arr)
            //    Console.WriteLine(i);
            //Console.WriteLine("Array.IndexOf -> index of element in Array");
            //Console.WriteLine($"index of 3 : {Array.IndexOf(arr,3)}");
            //Console.WriteLine("Array.Copy -> copy elements from arrat to another ");
            //Array.Copy(arr, arr2, 3);
            //Console.WriteLine("Copy first 3 element in arr TO arr2");
            //for(int i = 0; i<arr2.Length; i++)
            //{
            //    Console.WriteLine(arr2[i]);
            //}
            //Console.WriteLine("Array.Clear -> Clear number of elements from starting index in array ");
            //Array.Clear(arr, 2, 2);
            //Console.WriteLine("Clea 2 elements from index 2 in array");
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //} 
            #endregion

            #region Problem05
            //int[] arr = { 1, 2, 3, 4, 5, 6 };
            //Console.WriteLine("Print With For");
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}
            ////----------------
            //Console.WriteLine("Print With Foreach");
            //foreach (int i in arr)
            //    Console.WriteLine(i);
            ////----------------
            //Console.WriteLine("Print With While reversed");
            //int index = arr.Length - 1;
            //while (index >= 0)
            //{
            //    Console.WriteLine(arr[index]);
            //    index--;
            //} 
            #endregion


        }
    }
}
