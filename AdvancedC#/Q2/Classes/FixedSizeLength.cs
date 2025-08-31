using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_.Q2.Classes
{
    internal class FixedSizeLength<T>
    {
        public int count = 0;
        public int Count => count;
        public int Cap { get; set;}

        public T[] Arr { get;}
        public FixedSizeLength(int capacity) 
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            Cap = capacity;
            Arr = new T[capacity];
        }

        public void Add(T value) 
        {
            Arr[count] = value;
                count++;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new IndexOutOfRangeException(
                    $"Invalid index: {index}. Valid range is [0 .. {count - 1}]."
                );
            }

            return Arr[index];
        }

    }
}
