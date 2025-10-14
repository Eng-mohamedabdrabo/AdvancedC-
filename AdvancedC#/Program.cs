using System.Collections;

namespace AdvancedC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //int[] arr = { 1, 2, 2, 3, 1, 4, 2 };
            //Hashtable freq = new Hashtable();

            //foreach (int num in arr)
            //{
            //    if (freq.ContainsKey(num))
            //        freq[num] = (int)freq[num] + 1;
            //    else
            //        freq[num] = 1;
            //}

            //foreach (DictionaryEntry item in freq)
            //    Console.WriteLine($"{item.Key} => {item.Value}");
            #endregion

            #region Q2
            //            Hashtable table = new Hashtable()
            //{
            //    {"A", 5}, {"B", 12}, {"C", 7}
            //};

            //            string maxKey = "";
            //            int maxValue = int.MinValue;

            //            foreach (DictionaryEntry item in table)
            //            {
            //                if ((int)item.Value > maxValue)
            //                {
            //                    maxValue = (int)item.Value;
            //                    maxKey = item.Key.ToString();
            //                }
            //            }

            //            Console.WriteLine($"Key with highest value: {maxKey}");
            #endregion

            #region Q3
            //            Hashtable table = new Hashtable()
            //{
            //    {"key1", "apple"},
            //    {"key2", "banana"},
            //    {"key3", "apple"}
            //};

            //            Console.Write("Enter target value: ");
            //            string target = Console.ReadLine();

            //            bool found = false;
            //            foreach (DictionaryEntry item in table)
            //            {
            //                if (item.Value.ToString() == target)
            //                {
            //                    Console.WriteLine(item.Key);
            //                    found = true;
            //                }
            //            }
            //            if (!found) Console.WriteLine("Key not found");
            #endregion

            #region Q4
            //    string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };

            //    var groups = words.GroupBy(w => new string(w.OrderBy(c => c).ToArray()));

            //    foreach (var group in groups)
            //        Console.WriteLine($"[{string.Join(", ", group)}]");
            //}
            #endregion

            #region Q5
            //int[] arr = { 1, 2, 3, 4, 2 };
            //HashSet<int> set = new HashSet<int>();

            //bool hasDuplicate = false;
            //foreach (int num in arr)
            //{
            //    if (!set.Add(num))
            //    {
            //        hasDuplicate = true;
            //        break;
            //    }
            //}

            //Console.WriteLine(hasDuplicate ? "Contains Duplicates" : "No Duplicates");

            #endregion

            #region Q6
            //SortedDictionary<int, string> students = new SortedDictionary<int, string>();
            //students.Add(102, "Ali");
            //students.Add(101, "Sara");
            //students.Add(103, "Omar");

            //students.Remove(101);
            //Console.WriteLine(students[102]);
            #endregion

            #region Q7
            //SortedList employees = new SortedList();
            //employees.Add(1003, "Ahmed");
            //employees.Add(1001, "Mona");
            //employees.Add(1002, "Khaled");

            //foreach (DictionaryEntry e in employees)
            //    Console.WriteLine($"{e.Key} : {e.Value}");
            #endregion

            #region Q8
            //int[] arr = { 1, 2, 4, 6 };
            //int N = 6;

            //for (int i = 1; i <= N; i++)
            //{
            //    if (!arr.Contains(i))
            //        Console.WriteLine(i);
            //}

            #endregion

            #region Q9
            //List<int> nums = new List<int>() { 1, 2, 2, 3, 4, 4 };
            //HashSet<int> unique = new HashSet<int>(nums);

            //Console.WriteLine(string.Join(", ", unique));

            #endregion

            #region Q10
            //            Hashtable table = new Hashtable()
            //{
            //    {"A", 1},
            //    {"B", 2},
            //    {"C", 3}
            //};

            //            Hashtable swapped = new Hashtable();
            //            foreach (DictionaryEntry item in table)
            //                swapped[item.Value] = item.Key;

            //            foreach (DictionaryEntry item in swapped)
            //                Console.WriteLine($"{item.Key} => {item.Value}");

            #endregion

            #region Q11
            //HashSet<int> set1 = new HashSet<int>() { 1, 2, 3 };
            //HashSet<int> set2 = new HashSet<int>() { 3, 4, 5 };

            //set1.UnionWith(set2);
            //Console.WriteLine(string.Join(", ", set1));

            #endregion

            #region Q12
            //            Dictionary<string, int> dict = new Dictionary<string, int>()
            //{
            //    {"apple", 1},
            //    {"animal", 2},
            //    {"airport", 3},
            //    {"banana", 4}
            //};

            //            Console.Write("Enter target char: ");
            //            char target = Console.ReadLine()[0];

            //            int count = dict.Keys.Count(k => k.StartsWith(target.ToString()));

            //            Console.WriteLine(count);

            #endregion

            #region Q13
            //SortedSet<int> set = new SortedSet<int>() { 1, 3, 5, 7, 9 };
            //Console.Write("Enter target: ");
            //int target = int.Parse(Console.ReadLine());

            //List<int> result = new List<int>(set.Where(x => x > target));

            //Console.WriteLine(string.Join(", ", result));

            #endregion

            #region Q14
//            SortedList<int, int> list = new SortedList<int, int>()
//{
//    {1, 10}, {2, 15}, {3, 20}, {4, 25}
//};

//            foreach (var item in list)
//            {
//                if (item.Value % 2 == 0)
//                    Console.WriteLine(item.Key);
//            }

            #endregion
        }
    }
}
