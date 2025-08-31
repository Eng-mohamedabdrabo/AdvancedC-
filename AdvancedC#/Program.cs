using AdvancedC_.Q1.Classes;
using AdvancedC_.Q2.Classes;

namespace AdvancedC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //RangeClass<int> range = new RangeClass<int>(12, 8);
            //Console.WriteLine(range.ToString());
            //Console.WriteLine(range.IsInRange(8));
            #endregion

            #region Q2
            FixedSizeLength<int> length = new FixedSizeLength<int>(2);
            length.Add(1);
            Console.WriteLine(length.Get(0)); 
            #endregion
        }
    }
}
