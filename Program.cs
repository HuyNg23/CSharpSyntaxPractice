// Luyện cú pháp C# cho livecode — 22 bài, chia theo ngày (nhãn ở cuối dòng tiêu đề mỗi bài):
// Mỗi bài in 2 dòng: "Bài N", rồi kết quả. So với dòng "Mong đợi" trong comment.
//   [T2 21/12] 10 bài, 1 tiếng · [T3 22/12 — khởi động] và [T4 23/12 — khởi động] mỗi buổi 3 bài, 20 phút
//   [chỉ đọc đáp án] và [bỏ — ...]: không cần code.
// Làm xong mới mở DAP_AN.md. Chạy: dotnet run

using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Bai01(); Bai02(); Bai03(); Bai04();
Bai05(); Bai06(); Bai07(); Bai08(); Bai09();
Bai10(); Bai11(); Bai12(); Bai13(); Bai14();
Bai15(); Bai16(); Bai17(); Bai18(); Bai19();
Bai20(); Bai21(); Bai22();

Algorithms.Run();   // Bài thuật toán, xem Algorithms.cs

// =====================================================================
// A. Dictionary
// =====================================================================

// Bài 1 — Đếm tần suất ký tự   [T2 21/12]
// Đếm số lần mỗi ký tự trong word bằng Dictionary<char, int>.
// Dùng GetValueOrDefault, không dùng if ContainsKey. In theo ký tự tăng dần,
// duyệt bằng foreach (var (character, count) in ...).
// Mong đợi: a:3 b:1 n:2
void Bai01()
{
    Console.WriteLine("Bài 1");
    var word = "banana";
    // TODO
    var charCount = new Dictionary<char, int>();
    foreach(var character in word)
        charCount[character] = charCount.GetValueOrDefault(character) + 1;

    var outputsParts = new List<string>();
    foreach (var (character, count) in charCount.OrderBy(pair => pair.Key))
        outputsParts.Add($"{character}:{count}");
    Console.WriteLine(string.Join(" ", outputsParts));
}

// Bài 2 — Tra cứu an toàn   [T2 21/12]
// Tra giá từng sản phẩm trong productNames bằng TryGetValue
// (không dùng prices[key] trực tiếp).
// Mong đợi: apple=12000, kiwi=không có
void Bai02()
{
    Console.WriteLine("Bài 2");
    var prices = new Dictionary<string, int> { ["apple"] = 12000, ["banana"] = 5000 };
    var productNames = new[] { "apple", "kiwi" };
    var outputParts = new List<string>();
    foreach (var productionName in productNames)
    {
        outputParts.Add(prices.TryGetValue(productionName, out var price)
        ? $"{productionName} = {price}"
        : $"{productionName} = không có");
    }
    Console.WriteLine(string.Join(", ", outputParts));
}

// Bài 3 — Từ xuất hiện nhiều nhất   [T2 21/12]
// Tách sentence thành từ, đếm bằng Dictionary, rồi tìm từ có số lần lớn nhất (không dùng LINQ).
// Mong đợi: the 3
void Bai03()
{
    Console.WriteLine("Bài 3");
    var sentence = "the cat and the hat and the bat";
    var wordCount = new Dictionary<string, int>();
    foreach(var word in sentence.Split(' '))
        wordCount[word] = wordCount.GetValueOrDefault(word) + 1;
    
    string mostFrequentWord = "";
    int highestCount = 0;
    foreach (var (word, count) in wordCount)
    {
        if (count > highestCount)
        {
            mostFrequentWord = word;
            highestCount = count;
        }
    }
    Console.WriteLine($"{mostFrequentWord} {highestCount}");
}


// Bài 4 — Gom nhóm vào Dictionary<string, List<int>>   [chỉ đọc đáp án]
// Gom số chẵn vào key "chan", số lẻ vào key "le".
// Dùng mẫu: TryGetValue, chưa có thì tạo List mới rồi gán vào dict.
// Mong đợi: chan: 2,4,6 | le: 1,3,5
void Bai04()
{
    Console.WriteLine("Bài 4");
    int[] numbers = { 1, 2, 3, 4, 5, 6 };
    var numbersByParity = new Dictionary<string, List<int>>();
    foreach (var number in numbers)
    {
        var parityKey = number % 2 == 0 ? "chan" : "le";
        if (!numbersByParity.TryGetValue(parityKey, out
        var group))
        {
            group = new List<int>();
            numbersByParity[parityKey] = group;
        }
        group.Add(number);
    }
    Console.WriteLine($"chan: {string.Join(",", 
    numbersByParity["chan"])} | le : {string.Join(",",
    numbersByParity["le"])}");
}

// =====================================================================
// B. HashSet, Stack, Queue, PriorityQueue, LinkedList
// =====================================================================

// Bài 5 — HashSet   [T2 21/12]
// (a) Tìm phần tử trùng đầu tiên trong numbers, dùng giá trị trả về của HashSet.Add.
// (b) Giao của firstArray và secondArray bằng IntersectWith, in tăng dần.
// Mong đợi: trùng đầu tiên=1, giao=2,4
void Bai05()
{
    Console.WriteLine("Bài 5");
    int[] numbers = { 3, 1, 4, 1, 5, 9, 2, 6, 5 };
    int[] firstArray = { 1, 2, 2, 3, 4 };
    int[] secondArray = { 2, 4, 4, 6 };
    
    var result = new HashSet<int>();
    int firstDuplicate = -1;
    foreach(var num in numbers){
        if (!result.Add(num))
        {
            firstDuplicate = num;
            break;
        }    
    }
    var intersection = new HashSet<int>(firstArray);
    intersection.IntersectWith(secondArray);
    Console.WriteLine($"trùng đầu tiên={firstDuplicate}, giao = {string.Join(",", intersection.OrderBy(number => number))}");
}

// Bài 6 — Stack   [T2 21/12]
// (a) Đảo chuỗi "hello" bằng Stack<char>.
// (b) Push 1, 2, 3 vào Stack<int>. Lấy Peek, rồi Pop một lần, rồi Count.
//     Sau đó Clear và gọi TryPop trên stack rỗng.
// Mong đợi: olleh | peek=3 pop=3 count=2 tryPopRong=False
void Bai06()
{
    Console.WriteLine("Bài 6");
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

    Console.WriteLine($"{reversedText} | peek={topValue} pop={poppedValue} count = {remainingCount} tryPopRong={popSucceeded}");
}

// Bài 7 — Queue   [T2 21/12]
// Enqueue A, B, C. Dequeue một lần. Enqueue D. Peek. In phần còn lại theo thứ tự.
// Mong đợi: ra=A peek=B con=B C D
void Bai07()
{
    Console.WriteLine("Bài 7");
    var customerQueue = new Queue<string>();
    customerQueue.Enqueue("A"); customerQueue.Enqueue("B");
    customerQueue.Enqueue("C");
    var servedCustomer = customerQueue.Dequeue();
    customerQueue.Enqueue("D");
    var nextCustomer = customerQueue.Peek();
    Console.WriteLine($"ra={servedCustomer} peek={nextCustomer} con={string.Join("", customerQueue)}");
}

// Bài 8 — PriorityQueue   [T2 21/12]
// (a) PriorityQueue<string, int>: số ưu tiên nhỏ ra trước. Lấy hết tasks bằng TryDequeue.
// (b) Lấy 3 số lớn nhất của numbers bằng PriorityQueue max-heap
//     (gợi ý: Comparer<int>.Create, hoặc dùng priority = -number).
// Mong đợi: deploy fix review | top3=9 7 5
void Bai08()
{
    Console.WriteLine("Bài 8");
    var tasks = new (string Name, int Priority)[] { ("review", 3), ("deploy", 1), ("fix", 2) };
    int[] numbers = { 5, 1, 9, 3, 7, 2 };
    var taskQueue = new PriorityQueue<string, int>();
    foreach(var (name, priority) in tasks) taskQueue.Enqueue(name, priority);
    var processingOrder = new List<string>();
    while (taskQueue.TryDequeue(out var taskName, out _))
    processingOrder.Add(taskName);

    var descending = Comparer<int>.Create((left, right) => right.CompareTo(left));
    var maxHeap = new PriorityQueue<int, int>(descending);
    foreach (var number in numbers) maxHeap.Enqueue(number, number);
    var topThree = new List<int>();
    for (int i = 0; i < 3; i++) topThree.Add(maxHeap.Dequeue());

    Console.WriteLine($"{string.Join(" ", processingOrder)} | top3={string.Join(" ", topThree)}");
}

// Bài 9 — LinkedList (nền tảng của bài LRU Cache)   [T2 21/12]
// Từ danh sách 1,2,3: AddFirst(0), AddLast(4), xoá giá trị 2,
// rồi tìm node có giá trị 3 và chuyển nó lên đầu (Remove(node) rồi AddFirst(node)).
// Mong đợi: 3 0 1 4 | first=3 last=4
void Bai09()
{
    Console.WriteLine("Bài 9");
    var linkedList = new LinkedList<int>(new[] { 1, 2, 3 });
    // TODO
}

// =====================================================================
// C. Mảng và List
// =====================================================================

// Bài 10 — Giá trị mặc định và Array.Fill   [chỉ đọc đáp án]
// Tạo 2 mảng int dài 5: một mảng để mặc định, một mảng Fill toàn -1.
// Mong đợi: 0 0 0 0 0 | -1 -1 -1 -1 -1
void Bai10()
{
    Console.WriteLine("Bài 10");
    // TODO
}

// Bài 11 — Mảng 2 chiều int[,] và mảng răng cưa int[][]   [T4 23/12 — khởi động]
// (a) Tạo int[3,4] với grid[row, col] = row * 4 + col. Dùng GetLength(0)/GetLength(1)
//     tính tổng hàng cuối và tổng cột 0.
// (b) Tạo tam giác Pascal 5 dòng bằng int[][] (dòng thứ row dài row + 1). In dòng cuối.
// Mong đợi: hangCuoi=38 cot0=12 | pascal5=1 4 6 4 1
void Bai11()
{
    Console.WriteLine("Bài 11");
    // TODO
}

// Bài 12 — Array.Sort với comparer   [T2 21/12]
// Sắp intervals theo phần tử đầu tăng dần; bằng nhau thì theo phần tử sau.
// Mong đợi: [1,1] [1,2] [2,4] [3,5]
void Bai12()
{
    Console.WriteLine("Bài 12");
    int[][] intervals = { new[] { 3, 5 }, new[] { 1, 2 }, new[] { 2, 4 }, new[] { 1, 1 } };
    Array.Sort(intervals, (left, right) =>
    left[0] != right[0] ? left[0].CompareTo(right[0]) : left[1].CompareTo(right[1]));
    Console.WriteLine(string.Join(" ", intervals.Select(interval => $"[{interval[0]}, {interval[1]}]")));
}

// Bài 13 — list.Sort với tuple   [T4 23/12 — khởi động]
// Sắp students theo điểm giảm dần; cùng điểm thì tên tăng dần.
// Mong đợi: Dung:10 Binh:9 An:8 Chi:8
void Bai13()
{
    Console.WriteLine("Bài 13");
    var students = new List<(string Name, int Score)> { ("An", 8), ("Binh", 9), ("Chi", 8), ("Dung", 10) };
    // TODO
}

// Bài 14 — Các thao tác List   [chỉ đọc đáp án]
// Trên numbers, lần lượt: Add(1), Insert(0, 9), Remove(3) (xoá theo giá trị), RemoveAt(1).
// Rồi lấy IndexOf(1) và Contains(5). Cuối cùng Reverse và in list.
// Mong đợi: 1 8 9 | indexOf1=2 contains5=False
void Bai14()
{
    Console.WriteLine("Bài 14");
    var numbers = new List<int> { 5, 3, 8 };
    // TODO
}

// =====================================================================
// D. Chuỗi
// =====================================================================

// Bài 15 — Split + int.TryParse   [T2 21/12]
// Tách csvInput theo dấu phẩy, bỏ khoảng trắng và phần tử rỗng (StringSplitOptions).
// Cộng các số nguyên hợp lệ, đếm số phần tử không phải số nguyên.
// Mong đợi: tong=32 loi=2
void Bai15()
{
    Console.WriteLine("Bài 15");
    var csvInput = "10, abc, 25,  -3, 4.5,,";
    // TODO
}

// Bài 16 — char[] + Array.Reverse   [T3 22/12 — khởi động]
// Đảo từng từ trong sentence, giữ nguyên thứ tự các từ.
// Mong đợi: olleh dlrow
void Bai16()
{
    Console.WriteLine("Bài 16");
    var sentence = "hello world";
    // TODO
}

// Bài 17 — StringBuilder   [T3 22/12 — khởi động]
// Nén textToCompress: mỗi đoạn ký tự lặp liên tiếp thành ký tự + số lần.
// Mong đợi: a3b1c2d4
void Bai17()
{
    Console.WriteLine("Bài 17");
    var textToCompress = "aaabccdddd";
    // TODO
}

// Bài 18 — char.IsLetterOrDigit   [bỏ — làm qua bài Valid Palindrome ngày T3]
// Giữ lại chữ và số trong sentence, đổi về chữ thường, rồi kiểm tra đối xứng bằng 2 con trỏ.
// Mong đợi: amanaplanacanalpanama True
void Bai18()
{
    Console.WriteLine("Bài 18");
    var sentence = "A man, a plan, a canal: Panama";
    // TODO
}

// Bài 19 — Chuẩn hoá họ tên   [chỉ đọc đáp án]
// Bỏ khoảng trắng thừa trong rawFullName, viết hoa chữ cái đầu mỗi từ (Substring, string.Join).
// Mong đợi: Nguyễn Quang Huy
void Bai19()
{
    Console.WriteLine("Bài 19");
    var rawFullName = "  nguyễn   quang   huy ";
    // TODO
}

// =====================================================================
// E. Số
// =====================================================================

// Bài 20 — Tràn số   [T3 22/12 — khởi động]
// Với maxInt = int.MaxValue, in: maxInt + 1 (kiểu int), maxInt + 1 tính bằng long,
// và checked(maxInt + 1) (bắt OverflowException, in tên exception).
// Mong đợi: -2147483648 | 2147483648 | OverflowException
void Bai20()
{
    Console.WriteLine("Bài 20");
    int maxInt = int.MaxValue;
    // TODO
}

// Bài 21 — int.MaxValue/MinValue làm giá trị khởi tạo   [bỏ — làm qua bài Best Time to Buy and Sell Stock ngày T3]
// Một vòng lặp qua numbers: tìm min, max, và chênh lệch tuyệt đối lớn nhất
// giữa 2 phần tử kề nhau. Dùng Math.Min, Math.Max, Math.Abs.
// Mong đợi: min=-7 max=10 maxDiff=17
void Bai21()
{
    Console.WriteLine("Bài 21");
    int[] numbers = { 3, -7, 10, 2 };
    // TODO
}

// Bài 22 — Trung điểm trong binary search   [T4 23/12 — khởi động]
// So sánh (low + high) / 2 với low + (high - low) / 2.
// Rồi thử Math.Abs(int.MinValue) (bắt OverflowException).
// Mong đợi: -97483648 | 2050000000 | OverflowException
void Bai22()
{
    Console.WriteLine("Bài 22");
    int low = 2_000_000_000, high = 2_100_000_000;
    // TODO
}
