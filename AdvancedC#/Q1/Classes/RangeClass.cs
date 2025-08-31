using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_.Q1.Classes
{
    internal class RangeClass<T> where T : IComparable<T>
    {
        public RangeClass(T max, T min)
        {
            //if (min > max) // not valid لان ال T ممكن تكون اي نوع مش بي Support ال >
            //{
            //    throw new ArgumentException("Minimum value cannot be greater than maximum value."); // باحث عنها
            //}

            // يبقا الحل الصح
            if (min.CompareTo(max) >0) // not valid لان ال T ممكن تكون اي نوع مش بي Support ال >
            {
                throw new ArgumentException("Minimum value cannot be greater than maximum value."); // باحث عنها
            }
            Max = max;
            Min = min;
        }

        public T Max { get; set; }
        public T Min { get; set; }

    public bool IsInRange(T value)
    {
        return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
    }

        //public int Length() // انا مش فاهم المطلوب ف دي 
        //{
        //    T[] arr= {Min,Max} ;
            
        //}
        public override string ToString() 
        {
            return $"Min = {Min} , Max = {Max}";
        }

        
    }
}
