class Program
{
  static void Main()
  {

    // GLOBAL ENCODING
    Console.OutputEncoding = System.Text.Encoding.UTF8;



    int[] numbers = new int[50];
    for (int i = 0; i < numbers.Length; i++)
      numbers[i] = i + 1;

    Console.Write("Please choose a target between 1 and 50 (default 37): ");
    int target = int.TryParse(Console.ReadLine(), out int parsed) ? parsed : 37;
    while (target < 1 || target > 50)
    {
      Console.Write("Invalid target. Choose again: ");
      target = int.TryParse(Console.ReadLine(), out parsed) ? parsed : 37;
    }

    while (true)
    {
      Console.Clear();
      Console.WriteLine("=== Big O Search Visualizer ===");
      Console.WriteLine("0. ℹ️  Algorithm Information");
      Console.WriteLine("1. O(1) Constant Time");
      Console.WriteLine("2. O(n) Linear Search");
      Console.WriteLine("3. O(log n) Binary Search");
      Console.WriteLine("4. O(√n) Jump Search");
      Console.WriteLine("5. O(n log n) Sort + Binary Search");
      Console.WriteLine("6. O(n²) Pair Search");
      Console.WriteLine("7. Exit");
      Console.Write("\nChoose algorithm or 0 for info: ");

      var key = Console.ReadKey(true).KeyChar;
      Console.CursorVisible = false;
      Console.Clear();

      switch (key)
      {
        case '0': ShowInfo(); break;
        case '1': ConstantTime(numbers, target); break;
        case '2': LinearSearch(numbers, target); break;
        case '3': BinarySearch(numbers, target); break;
        case '4': JumpSearch(numbers, target); break;
        case '5': SortAndBinarySearch(numbers, target); break;
        case '6': QuadraticSearch(numbers, target); break;
        case '7': return;
      }

      Console.WriteLine("\nPress any key to return to menu...");
      Console.ReadKey(true);
      Console.CursorVisible = true;
    }
  }

  // === Information Menu ===
  static void ShowInfo()
  {
    Console.WriteLine("=== ℹ️  Algorithm Information ===\n");

    WriteHeader("O(1) — Constant Time");
    Console.WriteLine("A constant-time operation takes the same amount of time regardless of input size.");
    Console.WriteLine("In our case, it simply accesses a value in the array using its index.");
    Console.WriteLine("→ Example: Accessing numbers[37] will always take one step, no matter if the array has 10 or 10 million elements.");
    Console.WriteLine("\nComplexity Intuition:");
    Console.WriteLine("• Does not depend on data size.");
    Console.WriteLine("• Fastest possible complexity.");
    Console.WriteLine("• Common in hash tables or direct index lookups.\n");

    WriteHeader("O(n) — Linear Search");
    Console.WriteLine("Linear search scans each element one by one until the target is found (or the list ends).");
    Console.WriteLine("It’s simple but inefficient for large datasets.");
    Console.WriteLine("→ Example: Searching for 37 means checking numbers[0], numbers[1], ..., until a match is found.\n");
    Console.WriteLine("Complexity Intuition:");
    Console.WriteLine("• Time doubles if the array size doubles.");
    Console.WriteLine("• Scales directly with n — that’s why it’s called *linear*.");
    Console.WriteLine("• Useful only for small or unsorted lists.\n");

    WriteHeader("O(log n) — Binary Search");
    Console.WriteLine("Binary search repeatedly divides the search space in half.");
    Console.WriteLine("At each step, it compares the middle element to the target and discards half of the remaining data.");
    Console.WriteLine("→ Works only on sorted arrays.");
    Console.WriteLine("→ Example: Start at middle → if value is too small, search right half; if too large, search left half.\n");
    Console.WriteLine("Complexity Intuition:");
    Console.WriteLine("• Each step cuts the remaining possibilities in half.");
    Console.WriteLine("• 50 elements → needs at most ~6 comparisons.");
    Console.WriteLine("• 1,000,000 elements → only ~20 comparisons!");
    Console.WriteLine("• Typical for search engines, databases, and sorted datasets.\n");

    WriteHeader("O(√n) — Jump Search");
    Console.WriteLine("Jump search is a compromise between linear and binary search.");
    Console.WriteLine("It jumps ahead by √n blocks at a time, then performs a short linear search in the block where the target should be.");
    Console.WriteLine("→ Example: With 100 elements, you jump 10 at a time (0, 10, 20, 30...) until you pass the target.\n");
    Console.WriteLine("Complexity Intuition:");
    Console.WriteLine("• Faster than linear search (O(n)) but slower than binary (O(log n)).");
    Console.WriteLine("• Works best for sorted arrays when random access is cheap.");
    Console.WriteLine("• Common in scenarios like indexed file systems.\n");

    WriteHeader("O(n log n) — Sort + Binary Search");
    Console.WriteLine("Most real-world data isn’t sorted. In that case, we first sort (O(n log n)) and then search (O(log n)).");
    Console.WriteLine("Sorting dominates the cost, but it allows future searches to be lightning-fast.");
    Console.WriteLine("→ Example: Sorting 50 elements, then using binary search to find 37.\n");
    Console.WriteLine("Complexity Intuition:");
    Console.WriteLine("• Sorting is more expensive initially, but pays off for multiple searches.");
    Console.WriteLine("• Used everywhere — from Excel to databases — where you need to organize data before querying it.\n");

    WriteHeader("O(n²) — Pair Search (Brute Force)");
    Console.WriteLine("The quadratic search checks every possible pair of numbers to see if they sum to the target.");
    Console.WriteLine("This means n × n comparisons — growth becomes explosive very fast.");
    Console.WriteLine("→ Example: With 50 elements, 2,500 comparisons. With 1,000 elements, 1,000,000 comparisons.\n");
    Console.WriteLine("Complexity Intuition:");
    Console.WriteLine("• Every additional element adds a full new round of comparisons.");
    Console.WriteLine("• Becomes infeasible beyond small datasets.");
    Console.WriteLine("• Classic example of why efficiency matters.\n");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Big O Recap:");
    Console.ResetColor();
    Console.WriteLine("O(1)  → Constant time  → Best possible");
    Console.WriteLine("O(log n) → Logarithmic → Great for sorted data");
    Console.WriteLine("O(√n) → Sublinear → Between linear and logarithmic");
    Console.WriteLine("O(n)  → Linear → Scales directly with data size");
    Console.WriteLine("O(n log n) → Superlinear → Sorting or recursive divide-and-conquer");
    Console.WriteLine("O(n²) → Quadratic → Very slow growth\n");

    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("Tip: Try increasing the array size and observe how step counts explode.");
    Console.ResetColor();
  }

  // Small helper for section headers
  static void WriteHeader(string title)
  {
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(title);
    Console.ResetColor();
  }

  // === Algorithms ===
  static void ConstantTime(int[] numbers, int target)
  {
    Console.WriteLine("O(1) — Constant Time Access\n");
    int index = target - 1;
    PrintArray(numbers, highlightIndex: index);
    Console.WriteLine($"\nAccessed index {index} instantly. Value = {numbers[index]}");
  }

  static void LinearSearch(int[] numbers, int target)
  {
    Console.WriteLine("O(n) — Linear Search\n");
    int steps = 0;
    for (int i = 0; i < numbers.Length; i++)
    {
      steps++;
      PrintArray(numbers, highlightIndex: i);
      Console.WriteLine($"Step {steps}: Checking index {i}");

      if (numbers[i] == target)
      {
        Console.WriteLine($"\nFound {target} at index {i} after {steps} steps.");
        return;
      }

      Thread.Sleep(60);
      Console.Clear();
      Console.WriteLine("O(n) — Linear Search\n");
    }
    Console.WriteLine("\nTarget not found.");
  }

  static void BinarySearch(int[] numbers, int target)
  {
    Console.WriteLine("O(log n) — Binary Search\n");
    int left = 0, right = numbers.Length - 1, steps = 0;

    while (left <= right)
    {
      steps++;
      int mid = (left + right) / 2;
      PrintArray(numbers, highlightIndex: mid);
      Console.WriteLine($"Step {steps}: Checking index {mid} (value {numbers[mid]})");

      if (numbers[mid] == target)
      {
        Console.WriteLine($"\nFound {target} at index {mid} after {steps} steps.");
        return;
      }
      else if (numbers[mid] < target)
        left = mid + 1;
      else
        right = mid - 1;

      Thread.Sleep(300);
      Console.Clear();
      Console.WriteLine("O(log n) — Binary Search\n");
    }

    Console.WriteLine("\nTarget not found.");
  }

  static void JumpSearch(int[] numbers, int target)
  {
    Console.WriteLine("O(√n) — Jump Search\n");
    int n = numbers.Length;
    int step = (int)Math.Sqrt(n);
    int prev = 0, steps = 0;

    // Two different delays to show the two phases of jump search
    int jumpDelay = 350;   // slower: big jumps between blocks
    int linearDelay = 90;  // faster: local linear search within the block

    // === Phase 1: Jump through blocks ===
    while (prev < n && numbers[Math.Min(step, n) - 1] < target)
    {
      steps++;
      int currentIndex = Math.Min(step, n) - 1;

      PrintArray(numbers, highlightIndex: currentIndex);
      Console.WriteLine($"Step {steps}: Jumping to index {currentIndex}");

      Thread.Sleep(jumpDelay); // slower jump animation
      Console.Clear();
      Console.WriteLine("O(√n) — Jump Search\n");

      prev = step;
      step += (int)Math.Sqrt(n);
    }

    // === Phase 2: Linear search inside the final block ===
    for (int i = prev; i < Math.Min(step, n); i++)
    {
      steps++;
      PrintArray(numbers, highlightIndex: i);
      Console.WriteLine($"Step {steps}: Checking index {i}");

      if (numbers[i] == target)
      {
        Console.WriteLine($"\nFound {target} at index {i} after {steps} steps.");
        return;
      }

      Thread.Sleep(linearDelay); // faster local search animation
      Console.Clear();
      Console.WriteLine("O(√n) — Jump Search\n");
    }

    Console.WriteLine("\nTarget not found.");
  }

  static void SortAndBinarySearch(int[] numbers, int target)
  {
    Console.WriteLine("O(n log n) — Sort + Binary Search\n");
    int[] copy = (int[])numbers.Clone();

    Console.WriteLine("Sorting array (O(n log n))...");
    Thread.Sleep(300);
    Array.Sort(copy);

    Console.Clear();
    Console.WriteLine("Array sorted. Now performing binary search (O(log n))...\n");
    BinarySearch(copy, target);
  }

  static void QuadraticSearch(int[] numbers, int target)
  {
    Console.WriteLine("O(n²) — Pair Search (Sum = target)\n");
    int steps = 0;

    for (int i = 0; i < numbers.Length; i++)
    {
      for (int j = i + 1; j < numbers.Length; j++) // start at i+1 to avoid duplicate pairs
      {
        steps++;
        PrintArrayWithTwoHighlights(numbers, i, j);
        Console.WriteLine($"Step {steps}: Checking {numbers[i]} + {numbers[j]} = {numbers[i] + numbers[j]}");

        if (numbers[i] + numbers[j] == target)
        {
          Console.WriteLine($"\nFound pair ({numbers[i]}, {numbers[j]}) = {target} after {steps} steps.");
          return;
        }

        Thread.Sleep(5);
        Console.Clear();
        Console.WriteLine("O(n²) — Pair Search (Sum = target)\n");
      }
    }

    Console.WriteLine("\nNo pair found.");
  }

  // === Visualization Helper ===
  static void PrintArrayWithTwoHighlights(int[] arr, int first, int second)
  {
    for (int i = 0; i < arr.Length; i++)
    {
      if (i == first)
      {
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.ForegroundColor = ConsoleColor.White;
      }
      else if (i == second)
      {
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.ForegroundColor = ConsoleColor.White;
      }

      Console.Write($"{arr[i],3}");
      Console.ResetColor();
      Console.Write(" ");
    }
    Console.WriteLine();
  }
  static void PrintArray(int[] arr, int highlightIndex)
  {
    for (int i = 0; i < arr.Length; i++)
    {
      if (i == highlightIndex)
      {
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.ForegroundColor = ConsoleColor.White;
      }

      Console.Write($"{arr[i],3}");
      Console.ResetColor();
      Console.Write(" ");
    }
    Console.WriteLine();
  }
}
