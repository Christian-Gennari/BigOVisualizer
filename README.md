# 🔍 Big O Search Visualizer

An interactive **C# (.NET)** console program that **visualizes how search algorithms scale** with time complexity.  
Watch common searching methods — from constant-time access to quadratic pair search — unfold step by step with color-coded animations and adjustable delays.

## 📘 Overview

This program demonstrates how different algorithms perform as input size grows, helping you **see** what Big O notation means in practice.

Each algorithm visually traverses an array of numbers (1–50) to find a chosen target value.  
Colored highlights and adjustable speeds make it easy to compare their efficiency and logic.

## ⚙️ Features

| Complexity | Algorithm | Description |
|-------------|------------|--------------|
| **O(1)** | Constant Access | Directly retrieves a value by index — instant lookup. |
| **O(n)** | Linear Search | Checks each element sequentially until it finds the target. |
| **O(log n)** | Binary Search | Divides the search space in half repeatedly (sorted data). |
| **O(√n)** | Jump Search | Jumps ahead in fixed steps, then linearly searches a smaller block. |
| **O(n log n)** | Sort + Binary Search | Sorts data first, then performs a fast binary search. |
| **O(n²)** | Pair Search | Brute-force comparison of all possible pairs to find a matching sum. |

## 🧠 Educational Purpose

The visualizer is designed to **teach algorithmic thinking** and help you internalize what Big O means:

- 🟩 **Color highlights** show which elements are being checked.  
- ⏱️ **Delays** simulate computation cost per step.  
- 📊 **Step counters** reveal how work scales with input size.  
- 🧩 **Info menu (`0`)** explains each algorithm’s logic and complexity in plain English.

## 🖥️ Example Run

```text
=== Big O Search Visualizer ===
0. ℹ️  Algorithm Information
1. O(1) Constant Time
2. O(n) Linear Search
3. O(log n) Binary Search
4. O(√n) Jump Search
5. O(n log n) Sort + Binary Search
6. O(n²) Pair Search
7. Exit

Choose algorithm or 0 for info: 4
````

### Jump Search Output

```text
O(√n) — Jump Search

Step 1: Jumping to index 6
Step 2: Jumping to index 13
Step 3: Jumping to index 20
Step 4: Checking index 21
Step 5: Checking index 22
Step 6: Checking index 23

Found 37 at index 23 after 6 steps.
```

## ⚡ Visual Features

* **UTF-8 Encoding Enabled** — supports emojis (ℹ️) and Unicode symbols.
* **Colored Array Output** — highlights the active element (or two, for pair search).
* **Clear Console Animation** — shows one frame per comparison, simulating time progression.
* **Separate Phase Speeds** in Jump Search — slow jumps and faster local scans.

## 🧩 How to Run

### Prerequisites

* [.NET 8 SDK or later](https://dotnet.microsoft.com/download)

### Steps

1. Clone or download this repository.

2. Open a terminal in the project folder.

3. Build and run:

   ```bash
   dotnet run
   ```

4. Follow on-screen instructions:

   * Enter a target number between 1–50.
   * Choose an algorithm.
   * Watch the search unfold!

## 🧮 Algorithm Timing Logic

Each algorithm uses different animation speeds (`Thread.Sleep`) to mirror **relative computational cost**:

| Algorithm  | Typical Steps | Delay per Step              | Total Feel                             |
| ---------- | ------------- | --------------------------- | -------------------------------------- |
| O(1)       | 1             | 0 ms                        | Instant                                |
| O(log n)   | ~6            | 300 ms                      | Few but deliberate steps               |
| O(√ n)     | ~7            | 350 ms (jump), 90 ms (scan) | Two-phase animation                    |
| O(n)       | 50            | 60 ms                       | Noticeable scanning                    |
| O(n log n) | ~300          | 150 ms (sort animation)     | Medium-heavy                           |
| O(n²)      | 1 225         | 5 ms                        | Rapid comparisons, long total duration |

## 🧩 File Structure

```text
BigOVisualizer/
├── Program.cs             # Main program logic and algorithms
├── BigOVisualizer.csproj
└── README.md
```

## 💡 Learning Outcomes

By experimenting with this visualizer, you’ll:

* Understand **why logarithmic algorithms feel faster** than linear ones.
* See **how sorting affects total cost**.
* Experience **quadratic explosion** visually.
* Grasp **the meaning of asymptotic complexity** beyond formulas.

## 🧰 Technical Notes

* Uses `Console.Clear()` to animate the traversal.
* `Console.OutputEncoding = Encoding.UTF8;` ensures emoji support.
* Works seamlessly on Windows Terminal, PowerShell, and most modern terminals.
* Tested on **.NET 9**, compatible with **.NET 6+**.

## 🧑‍💻 Author

Developed as an educational project to visualize algorithmic growth rates in real time.
Built in **C# (.NET)** for clarity, color, and interactivity.

## 🧭 Future Extensions

* Add **O(3ⁿ)** recursive examples (e.g., naive Fibonacci).
* Include **hash lookup visualization (O(1) average)**.
* Add **timing bars** or **real-time counters** for performance comparison.

## 📜 License

**MIT License** — free for use, modification, and teaching.
