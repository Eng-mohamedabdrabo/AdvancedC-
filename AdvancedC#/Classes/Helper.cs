using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_.Classes
{
    internal static class Helper
    {
        public static List<int> ReturnEvenNumbers(List<int> list) 
        {
            List<int> evenList = new List<int>();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] % 2 == 0) 
                {
                    evenList.Add(list[i]);
                }
            }
            return evenList;
        }
        public static ArrayList ReverseArrayList(ArrayList arrayList)
        {
            for (int i = 0; i < arrayList.Count/2; i++) 
            {
                object temp = arrayList[i];
                arrayList[i] = arrayList[arrayList.Count - i - 1];
                arrayList[arrayList.Count - i - 1] = temp;
            }
            return arrayList;
        }

        public static T Swap<T>(ref T a, ref T b)
        {
           T temp;
           temp = a; a = b; b = temp; return temp;
        }
    }
}
