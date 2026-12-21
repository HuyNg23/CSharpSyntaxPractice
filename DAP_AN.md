# Đáp án — luyện cú pháp C#

Làm xong hết rồi mới mở. Mỗi bài có thể có nhiều cách đúng; bài nào có bẫy hay bị hỏi thì ghi ở mục **Bẫy**.

Biến chỉ số vòng lặp vẫn để `i`, `j` theo thói quen chung; các biến khác đặt tên theo ý nghĩa.

---

## A. Dictionary

### Bài 1
```csharp
var charCounts = new Dictionary<char, int>();
foreach (var character in word)
    charCounts[character] = charCounts.GetValueOrDefault(character) + 1;

var outputParts = new List<string>();
foreach (var (character, count) in charCounts.OrderBy(pair => pair.Key))
    outputParts.Add($"{character}:{count}");
Console.WriteLine(string.Join(" ", outputParts));
```
**Bẫy:** thứ tự duyệt `Dictionary` **không được đảm bảo**. Cần thứ tự thì sắp xếp, hoặc dùng `SortedDictionary`.

### Bài 2
```csharp
var outputParts = new List<string>();
foreach (var productName in productNames)
{
    outputParts.Add(prices.TryGetValue(productName, out var price)
        ? $"{productName}={price}"
        : $"{productName}=không có");
}
Console.WriteLine(string.Join(", ", outputParts));
```
**Bẫy:** `prices["kiwi"]` ném `KeyNotFoundException`. Gán `prices["kiwi"] = 1` thì không lỗi (thêm mới hoặc ghi đè), còn `prices.Add("apple", 1)` khi key đã có thì ném `ArgumentException`.

### Bài 3
```csharp
var wordCounts = new Dictionary<string, int>();
foreach (var word in sentence.Split(' '))
    wordCounts[word] = wordCounts.GetValueOrDefault(word) + 1;

string mostFrequentWord = "";
int highestCount = 0;
foreach (var (word, count) in wordCounts)
{
    if (count > highestCount)
    {
        mostFrequentWord = word;
        highestCount = count;
    }
}
Console.WriteLine($"{mostFrequentWord} {highestCount}");
```

### Bài 4
```csharp
var numbersByParity = new Dictionary<string, List<int>>();
foreach (var number in numbers)
{
    var parityKey = number % 2 == 0 ? "chan" : "le";
    if (!numbersByParity.TryGetValue(parityKey, out var group))
    {
        group = new List<int>();
        numbersByParity[parityKey] = group;
    }
    group.Add(number);
}
Console.WriteLine($"chan: {string.Join(",", numbersByParity["chan"])} | le: {string.Join(",", numbersByParity["le"])}");
```
**Bẫy:** với số âm, `-3 % 2 == -1` chứ không phải `1`. Kiểm số lẻ bằng `number % 2 != 0`, đừng dùng `number % 2 == 1`.

---

## B. HashSet, Stack, Queue, PriorityQueue, LinkedList

### Bài 5
```csharp
var seenNumbers = new HashSet<int>();
int firstDuplicate = -1;
foreach (var number in numbers)
{
    if (!seenNumbers.Add(number))   // Add trả false nếu đã có
    {
        firstDuplicate = number;
        break;
    }
}

var intersection = new HashSet<int>(firstArray);
intersection.IntersectWith(secondArray);
Console.WriteLine($"trùng đầu tiên={firstDuplicate}, giao={string.Join(",", intersection.OrderBy(number => number))}");
```
Các phép tập hợp khác: `UnionWith`, `ExceptWith`, `SetEquals`, `IsSubsetOf`. Đều sửa trực tiếp trên set gọi nó.

### Bài 6
```csharp
var charStack = new Stack<char>();
foreach (var character in "hello") charStack.Push(character);
var reversedText = new StringBuilder();
while (charStack.Count > 0) reversedText.Append(charStack.Pop());

var numberStack = new Stack<int>();
numberStack.Push(1); numberStack.Push(2); numberStack.Push(3);
var topValue = numberStack.Peek();
var poppedValue = numberStack.Pop();
var remainingCount = numberStack.Count;
numberStack.Clear();
var popSucceeded = numberStack.TryPop(out _);

Console.WriteLine($"{reversedText} | peek={topValue} pop={poppedValue} count={remainingCount} tryPopRong={popSucceeded}");
```
**Bẫy:** `Pop()` / `Peek()` trên stack rỗng ném `InvalidOperationException`; dùng `TryPop` / `TryPeek` hoặc kiểm `Count`. Cách nhanh hơn: `new string(charStack.ToArray())`, vì `Stack` duyệt theo thứ tự LIFO.

### Bài 7
```csharp
var customerQueue = new Queue<string>();
customerQueue.Enqueue("A"); customerQueue.Enqueue("B"); customerQueue.Enqueue("C");
var servedCustomer = customerQueue.Dequeue();
customerQueue.Enqueue("D");
var nextCustomer = customerQueue.Peek();
Console.WriteLine($"ra={servedCustomer} peek={nextCustomer} con={string.Join(" ", customerQueue)}");
```
`Queue` là thứ dùng cho BFS (T6 25/12: Number of Islands, Rotting Oranges).

### Bài 8
```csharp
var taskQueue = new PriorityQueue<string, int>();
foreach (var (name, priority) in tasks) taskQueue.Enqueue(name, priority);
var processingOrder = new List<string>();
while (taskQueue.TryDequeue(out var taskName, out _)) processingOrder.Add(taskName);

var descending = Comparer<int>.Create((left, right) => right.CompareTo(left));
var maxHeap = new PriorityQueue<int, int>(descending);
foreach (var number in numbers) maxHeap.Enqueue(number, number);   // hoặc min-heap mặc định với Enqueue(number, -number)
var topThree = new List<int>();
for (int i = 0; i < 3; i++) topThree.Add(maxHeap.Dequeue());

Console.WriteLine($"{string.Join(" ", processingOrder)} | top3={string.Join(" ", topThree)}");
```
**Bẫy:**
- `PriorityQueue` mặc định là **min-heap**.
- Duyệt `foreach` trên `PriorityQueue` **không** ra theo thứ tự ưu tiên; phải `Dequeue`.
- Có từ .NET 6. Nếu nền tảng livecode dùng bản cũ hơn thì không có.

**Hay bị hỏi:** top K lớn nhất thì cách tối ưu là giữ **min-heap kích thước K**: thêm vào, nếu `Count > K` thì `Dequeue`. Độ phức tạp O(n log K) thay vì O(n log n).

### Bài 9
```csharp
linkedList.AddFirst(0);
linkedList.AddLast(4);
linkedList.Remove(2);
var nodeThree = linkedList.Find(3)!;
linkedList.Remove(nodeThree);
linkedList.AddFirst(nodeThree);
Console.WriteLine($"{string.Join(" ", linkedList)} | first={linkedList.First!.Value} last={linkedList.Last!.Value}");
```
**Hay bị hỏi (LRU Cache):** `Remove(node)` / `AddFirst(node)` là O(1) vì có sẵn node, còn `Find(value)` / `Remove(value)` là O(n). Vì vậy LRU giữ `Dictionary<key, LinkedListNode<...>>` để có node ngay mà không phải `Find`.

---

## C. Mảng và List

### Bài 10
```csharp
var defaultArray = new int[5];
var filledArray = new int[5];
Array.Fill(filledArray, -1);
Console.WriteLine($"{string.Join(" ", defaultArray)} | {string.Join(" ", filledArray)}");
```
Giá trị mặc định: số là `0`, `bool` là `false`, `char` là `'\0'`, kiểu tham chiếu (`string`, mảng, object) là `null`.

### Bài 11
```csharp
var grid = new int[3, 4];
int rowCount = grid.GetLength(0), columnCount = grid.GetLength(1);
for (int row = 0; row < rowCount; row++)
    for (int col = 0; col < columnCount; col++)
        grid[row, col] = row * 4 + col;

int lastRowSum = 0, firstColumnSum = 0;
for (int col = 0; col < columnCount; col++) lastRowSum += grid[rowCount - 1, col];
for (int row = 0; row < rowCount; row++) firstColumnSum += grid[row, 0];

int pascalRows = 5;
var pascal = new int[pascalRows][];
for (int row = 0; row < pascalRows; row++)
{
    pascal[row] = new int[row + 1];
    pascal[row][0] = pascal[row][row] = 1;
    for (int col = 1; col < row; col++)
        pascal[row][col] = pascal[row - 1][col - 1] + pascal[row - 1][col];
}

Console.WriteLine($"hangCuoi={lastRowSum} cot0={firstColumnSum} | pascal5={string.Join(" ", pascal[pascalRows - 1])}");
```
**Bẫy:** với `int[,]`, `.Length` là **tổng số ô** (12), không phải số hàng. Với `int[][]`, `.Length` là số hàng, `pascal[row].Length` là độ dài hàng đó. Đề LeetCode lưới thường cho `int[][]` hoặc `char[][]`.

### Bài 12
```csharp
Array.Sort(intervals, (left, right) =>
    left[0] != right[0] ? left[0].CompareTo(right[0]) : left[1].CompareTo(right[1]));
Console.WriteLine(string.Join(" ", intervals.Select(interval => $"[{interval[0]},{interval[1]}]")));
```
**Bẫy:** viết comparer bằng `left[0] - right[0]` có thể **tràn số** khi giá trị lớn hoặc âm; dùng `CompareTo` an toàn hơn. `Array.Sort` / `List.Sort` **không ổn định** (stable), còn `OrderBy` của LINQ thì ổn định.

### Bài 13
```csharp
students.Sort((left, right) => left.Score != right.Score
    ? right.Score.CompareTo(left.Score)
    : string.Compare(left.Name, right.Name, StringComparison.Ordinal));
Console.WriteLine(string.Join(" ", students.Select(student => $"{student.Name}:{student.Score}")));
```
Cách LINQ tương đương: `students.OrderByDescending(student => student.Score).ThenBy(student => student.Name)`. LINQ tạo dãy mới, còn `Sort` sửa ngay trên list.

### Bài 14
```csharp
numbers.Add(1);          // 5 3 8 1
numbers.Insert(0, 9);    // 9 5 3 8 1
numbers.Remove(3);       // 9 5 8 1   (xoá theo GIÁ TRỊ, trả bool)
numbers.RemoveAt(1);     // 9 8 1     (xoá theo CHỈ SỐ)
var indexOfOne = numbers.IndexOf(1);
var containsFive = numbers.Contains(5);
numbers.Reverse();       // 1 8 9     (sửa tại chỗ, trả void)
Console.WriteLine($"{string.Join(" ", numbers)} | indexOf1={indexOfOne} contains5={containsFive}");
```
**Bẫy:** xoá phần tử trong lúc `foreach` trên chính list đó ném `InvalidOperationException`. Duyệt ngược bằng `for`, hoặc dùng `numbers.RemoveAll(number => ...)`.

---

## D. Chuỗi

### Bài 15
```csharp
int total = 0, invalidCount = 0;
var tokens = csvInput.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
foreach (var token in tokens)
{
    if (int.TryParse(token, out var value)) total += value;
    else invalidCount++;
}
Console.WriteLine($"tong={total} loi={invalidCount}");
```
`TrimEntries` có từ .NET 5; bản cũ hơn thì `token.Trim()` trong vòng lặp.

### Bài 16
```csharp
var words = sentence.Split(' ');
for (int i = 0; i < words.Length; i++)
{
    var letters = words[i].ToCharArray();
    Array.Reverse(letters);
    words[i] = new string(letters);
}
Console.WriteLine(string.Join(" ", words));
```
**Bẫy:** `string` là bất biến (immutable): `sentence[0] = 'x'` không biên dịch được. Muốn sửa từng ký tự thì chuyển sang `char[]`, sửa xong `new string(letters)`.

### Bài 17
```csharp
var compressed = new StringBuilder();
for (int runStart = 0; runStart < textToCompress.Length; )
{
    int runEnd = runStart;
    while (runEnd < textToCompress.Length && textToCompress[runEnd] == textToCompress[runStart]) runEnd++;
    compressed.Append(textToCompress[runStart]).Append(runEnd - runStart);
    runStart = runEnd;
}
Console.WriteLine(compressed.ToString());
```
**Hay bị hỏi:** vì sao dùng `StringBuilder`? Cộng chuỗi `+=` trong vòng lặp tạo chuỗi mới mỗi lần, tổng cộng O(n²). `StringBuilder` nối vào bộ đệm, O(n).

### Bài 18
```csharp
var builder = new StringBuilder();
foreach (var character in sentence)
    if (char.IsLetterOrDigit(character)) builder.Append(char.ToLower(character));
var cleaned = builder.ToString();

bool isPalindrome = true;
for (int left = 0, right = cleaned.Length - 1; left < right; left++, right--)
{
    if (cleaned[left] != cleaned[right])
    {
        isPalindrome = false;
        break;
    }
}
Console.WriteLine($"{cleaned} {isPalindrome}");
```
Đây cũng chính là bài **Valid Palindrome** của T3 22/12, nhưng bản tối ưu không cần tạo chuỗi mới: 2 con trỏ chạy trên chuỗi gốc, bỏ qua ký tự không phải chữ/số.

### Bài 19
```csharp
var nameParts = rawFullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
for (int i = 0; i < nameParts.Length; i++)
    nameParts[i] = char.ToUpper(nameParts[i][0]) + nameParts[i].Substring(1).ToLower();
Console.WriteLine(string.Join(" ", nameParts));
```
**Bẫy:** `char + string` ra `string`, nhưng `char + char` ra **`int`** (`'a' + 'b' == 195`). Cần ghép 2 ký tự thì `$"{first}{second}"` hoặc `first.ToString() + second`. `Substring(start, length)`: tham số thứ 2 là **độ dài**, không phải chỉ số cuối. Cú pháp ngắn: `text[1..]`, `text[..3]`, `text[^1]`.

---

## E. Số

### Bài 20
```csharp
int overflowedSum = maxInt + 1;       // tràn vòng về int.MinValue, không báo lỗi
long widenedSum = (long)maxInt + 1;   // ép sang long TRƯỚC khi cộng
string checkedResult;
try { checkedResult = checked(maxInt + 1).ToString(); }
catch (OverflowException) { checkedResult = "OverflowException"; }
Console.WriteLine($"{overflowedSum} | {widenedSum} | {checkedResult}");
```
**Bẫy:**
- `long widenedSum = maxInt + 1;` **vẫn tràn**: phép cộng tính bằng `int` rồi mới gán sang `long`.
- `int x = int.MaxValue + 1;` (hằng số) **lỗi biên dịch** CS0220, không phải lỗi lúc chạy.
- Mặc định C# **không kiểm tra tràn** (unchecked); muốn ném lỗi thì dùng `checked`.
- Bài cộng tổng lớn (tổng mảng, tích) nên dùng `long` ngay từ đầu.

### Bài 21
```csharp
int minValue = int.MaxValue, maxValue = int.MinValue, maxAdjacentDiff = 0;
for (int i = 0; i < numbers.Length; i++)
{
    minValue = Math.Min(minValue, numbers[i]);
    maxValue = Math.Max(maxValue, numbers[i]);
    if (i > 0)
        maxAdjacentDiff = Math.Max(maxAdjacentDiff, Math.Abs(numbers[i] - numbers[i - 1]));
}
Console.WriteLine($"min={minValue} max={maxValue} maxDiff={maxAdjacentDiff}");
```
Khởi tạo `minValue = int.MaxValue` là mẫu dùng trong rất nhiều bài (Best Time to Buy and Sell Stock ở T3 22/12 dùng đúng mẫu này).

### Bài 22
```csharp
int unsafeMid = (low + high) / 2;        // low + high vượt int.MaxValue → tràn → số âm
int safeMid = low + (high - low) / 2;    // luôn an toàn
string absResult;
try { absResult = Math.Abs(int.MinValue).ToString(); }
catch (OverflowException) { absResult = "OverflowException"; }
Console.WriteLine($"{unsafeMid} | {safeMid} | {absResult}");
```
**Bẫy:** `int.MinValue` là -2 147 483 648 nhưng `int.MaxValue` chỉ là 2 147 483 647, nên trị tuyệt đối của `int.MinValue` không biểu diễn được bằng `int`. `Math.Abs` ném lỗi, còn `-int.MinValue` (unchecked) ra lại chính `int.MinValue`.

---

## Tự hỏi nhanh (trả lời to, không cần code)

1. `Dictionary` tra cứu O(?) trung bình? Khi nào tệ nhất?
2. Khác nhau giữa `Remove(value)` và `RemoveAt(index)` của `List`?
3. Vì sao `string` bất biến mà `StringBuilder` thì không? Lợi gì?
4. `int[,]` khác `int[][]` ở đâu?
5. `PriorityQueue` mặc định min hay max? Đổi thành max thế nào?
6. Vì sao LRU Cache cần cả `Dictionary` lẫn `LinkedList`?
