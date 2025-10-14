using AdvancedC_.Classes;
using System.Collections;

namespace AdvancedC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //ArrayList array = new ArrayList() { 1,2,3,4};
            //ArrayList array02=Helper.ReverseArrayList(array);
            //foreach (int i in array02)
            //{
            //    Console.Write(i +" ");
            //}
            #endregion

            #region Q2
            //List<int> list = new List<int>() { 1,2,3,4};
            //List<int> evenList=Helper.ReturnEvenNumbers(list);
            //foreach (int i in evenList) 
            //{
            //    Console.Write(i+" ");
            //}
            #endregion

            #region Q3
            //Console.Write("Enter size of array: ");
            //int n = int.Parse(Console.ReadLine());

            //Console.Write("Enter number of queries: ");
            //int q = int.Parse(Console.ReadLine());

            //int[] arr = new int[n];
            //Console.WriteLine("Enter array elements:");
            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //for (int i = 0; i < q; i++)
            //{
            //    Console.Write($"Query {i + 1}: ");
            //    int x = int.Parse(Console.ReadLine());

            //    int count = 0;
            //    foreach (int num in arr)
            //    {
            //        if (num > x)
            //            count++;
            //    }

            //    Console.WriteLine($"Query {i + 1} : {count}");
            //}
            //Console.WriteLine("Thanks! Press Enter to quit");
            //Console.ReadLine();
            #endregion

            #region Q4
            //Console.Write("Enter size of array: ");
            //int n = int.Parse(Console.ReadLine());
            //int[] arr = new int[n];
            //Console.WriteLine("Enter array elements:");
            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //bool isPalindrome = true;
            //for (int i = 0; i < n / 2; i++)
            //{
            //    if (arr[i] != arr[n - 1 - i])
            //    {
            //        isPalindrome = false;
            //        break;
            //    }
            //}

            //if (isPalindrome)
            //    Console.WriteLine("YES");
            //else
            //    Console.WriteLine("NO");

            //Console.ReadLine();

            #endregion

            #region Q5
            //    Queue<int> q = new Queue<int>();
            //    q.Enqueue(1);
            //    q.Enqueue(2);
            //    q.Enqueue(3);
            //    q.Enqueue(4);
            //    q.Enqueue(5);

            //    Console.WriteLine("Original Queue:");
            //    PrintQueue(q);

            //    ReverseQueue(q);

            //    Console.WriteLine("Reversed Queue:");
            //    PrintQueue(q);

            //    Console.ReadLine();
            //}

            //static void ReverseQueue(Queue<int> queue)
            //{
            //    Stack<int> stack = new Stack<int>();

            //    while (queue.Count > 0)
            //    {
            //        stack.Push(queue.Dequeue());
            //    }

            //    while (stack.Count > 0)
            //    {
            //        queue.Enqueue(stack.Pop());
            //    }
            //}

            //static void PrintQueue(Queue<int> queue)
            //{
            //    foreach (var item in queue)
            //    {
            //        Console.Write(item + " ");
            //    }
            //    Console.WriteLine();
            #endregion

            #region Q6
            //    Console.Write("Enter expression: ");
            //    string expression = Console.ReadLine();

            //    if (IsBalanced(expression))
            //        Console.WriteLine("Balanced");
            //    else
            //        Console.WriteLine("Not Balanced");

            //    Console.ReadLine();
            //}

            //static bool IsBalanced(string str)
            //{
            //    Stack<char> stack = new Stack<char>();

            //    foreach (char c in str)
            //    {
            //        if (c == '(' || c == '[' || c == '{')
            //        {
            //            stack.Push(c);
            //        }
            //        else if (c == ')' || c == ']' || c == '}')
            //        {
            //            if (stack.Count == 0)
            //                return false;

            //            char top = stack.Pop();

            //            if ((c == ')' && top != '(') ||
            //                (c == ']' && top != '[') ||
            //                (c == '}' && top != '{'))
            //            {
            //                return false;
            //            }
            //        }
            //    }

            //    return stack.Count == 0;
            #endregion

            #region Q7
            //    Console.Write("Enter size of array: ");
            //    int n = int.Parse(Console.ReadLine());

            //    int[] arr = new int[n];
            //    Console.WriteLine("Enter array elements:");
            //    for (int i = 0; i < n; i++)
            //    {
            //        arr[i] = int.Parse(Console.ReadLine());
            //    }

            //    int[] result = RemoveDuplicates(arr);

            //    Console.WriteLine("Array after removing duplicates:");
            //    foreach (int num in result)
            //    {
            //        Console.Write(num + " ");
            //    }

            //    Console.ReadLine();
            //}

            //static int[] RemoveDuplicates(int[] arr)
            //{
            //    HashSet<int> unique = new HashSet<int>();

            //    foreach (int num in arr)
            //    {
            //        unique.Add(num); 
            //    }

            //    int[] result = new int[unique.Count];
            //    unique.CopyTo(result);
            //    return result;
            #endregion

            #region Q8
            //    ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6, 7 };

            //    Console.WriteLine("Original ArrayList:");
            //    PrintArrayList(numbers);

            //    RemoveOddNumbers(numbers);

            //    Console.WriteLine("After removing odd numbers:");
            //    PrintArrayList(numbers);

            //    Console.ReadLine();
            //}

            //static void RemoveOddNumbers(ArrayList list)
            //{
            //    for (int i = list.Count - 1; i >= 0; i--)
            //    {
            //        int num = (int)list[i];
            //        if (num % 2 != 0)
            //        {
            //            list.RemoveAt(i);
            //        }
            //    }
            //}

            //static void PrintArrayList(ArrayList list)
            //{
            //    foreach (var item in list)
            //    {
            //        Console.Write(item + " ");
            //    }
            //    Console.WriteLine();
            #endregion

            #region Q9
            //Queue queue = new Queue(); 

            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);

            //Console.WriteLine("Queue elements:");
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.ReadLine();
            #endregion

            #region Q10
            //    Stack<int> stack = new Stack<int>();

            //    stack.Push(10);
            //    stack.Push(20);
            //    stack.Push(30);
            //    stack.Push(40);
            //    stack.Push(50);

            //    Console.Write("Enter target number: ");
            //    int target = int.Parse(Console.ReadLine());

            //    SearchInStack(stack, target);

            //    Console.ReadLine();
            //}

            //static void SearchInStack(Stack<int> stack, int target)
            //{
            //    int count = 0;
            //    bool found = false;

            //    foreach (int num in stack)
            //    {
            //        count++;
            //        if (num == target)
            //        {
            //            Console.WriteLine($"Target was found successfully and the count = {count}");
            //            found = true;
            //            break;
            //        }
            //    }

            //    if (!found)
            //    {
            //        Console.WriteLine("Target was not found");
            //}
            #endregion

            #region Q11
            //    Console.Write("Enter size of first array: ");
            //    int n1 = int.Parse(Console.ReadLine());
            //    int[] arr1 = new int[n1];

            //    Console.WriteLine("Enter elements of first array:");
            //    for (int i = 0; i < n1; i++)
            //    {
            //        arr1[i] = int.Parse(Console.ReadLine());
            //    }

            //    Console.Write("Enter size of second array: ");
            //    int n2 = int.Parse(Console.ReadLine());
            //    int[] arr2 = new int[n2];

            //    Console.WriteLine("Enter elements of second array:");
            //    for (int i = 0; i < n2; i++)
            //    {
            //        arr2[i] = int.Parse(Console.ReadLine());
            //    }

            //    List<int> intersection = FindIntersection(arr1, arr2);

            //    Console.WriteLine("Intersection:");
            //    Console.WriteLine("[" + string.Join(", ", intersection) + "]");
            //}

            //static List<int> FindIntersection(int[] arr1, int[] arr2)
            //{
            //    List<int> result = new List<int>();
            //    Dictionary<int, int> countMap = new Dictionary<int, int>();

            //    foreach (int num in arr1)
            //    {
            //        if (countMap.ContainsKey(num))
            //            countMap[num]++;
            //        else
            //            countMap[num] = 1;
            //    }

            //    foreach (int num in arr2)
            //    {
            //        if (countMap.ContainsKey(num) && countMap[num] > 0)
            //        {
            //            result.Add(num);
            //            countMap[num]--;
            //        }
            //    }

            //    return result;
            #endregion

            #region Q12
            //    ArrayList arr = new ArrayList() { 1, 2, 3, 7, 5 };

            //    int target = 12;
            //    FindSubListWithSum(arr, target);

            //    Console.ReadLine();
            //}

            //static void FindSubListWithSum(ArrayList arr, int target)
            //{
            //    for (int start = 0; start < arr.Count; start++)
            //    {
            //        int sum = 0;
            //        for (int end = start; end < arr.Count; end++)
            //        {
            //            sum += (int)arr[end];
            //            if (sum == target)
            //            {
            //                Console.Write("Contiguous sub list: [");
            //                for (int k = start; k <= end; k++)
            //                {
            //                    Console.Write(arr[k]);
            //                    if (k < end) Console.Write(", ");
            //                }
            //                Console.WriteLine("]");
            //                return;
            //            }
            //        }
            //    }

            //    Console.WriteLine("No contiguous sub list found.");
            #endregion

            #region Q13
        //    Queue<int> queue = new Queue<int>();
        //    queue.Enqueue(1);
        //    queue.Enqueue(2);
        //    queue.Enqueue(3);
        //    queue.Enqueue(4);
        //    queue.Enqueue(5);

        //    int k = 3;

        //    Console.WriteLine("Original Queue: " + string.Join(", ", queue));

        //    ReverseFirstK(queue, k);

        //    Console.WriteLine("Result: " + string.Join(", ", queue));

        //    Console.ReadLine();
        //}

        //static void ReverseFirstK(Queue<int> queue, int k)
        //{
        //    if (k <= 0 || k > queue.Count)
        //        return;

        //    Stack<int> stack = new Stack<int>();

        //    for (int i = 0; i < k; i++)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }

        //    while (stack.Count > 0)
        //    {
        //        queue.Enqueue(stack.Pop());
        //    }

        //    int remaining = queue.Count - k;
        //    for (int i = 0; i < remaining; i++)
        //    {
        //        queue.Enqueue(queue.Dequeue());
        //    }
            #endregion
        }
        }
    }


