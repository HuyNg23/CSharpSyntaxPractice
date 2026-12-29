# Đáp án — thuật toán ngày T3 22/12

Làm xong hoặc quá giờ mới mở. Mỗi bài gồm: ý tưởng, chạy tay một ví dụ, code, độ phức tạp, bẫy, và câu hỏi nối tiếp interviewer hay hỏi thêm.

Nhắc lại cách làm một bài livecode: hỏi rõ đề → nêu brute force → tối ưu → code → chạy tay → nêu độ phức tạp.

---

## Thuật toán 1 — Valid Palindrome (easy)

### Ý tưởng
Hai con trỏ: `left` chạy từ đầu, `right` chạy từ cuối. Gặp ký tự không phải chữ hoặc số thì bỏ qua. Hai ký tự hợp lệ thì so sánh (đã đổi chữ thường); khác nhau là `false` ngay.

Không tạo chuỗi đã làm sạch như Bài 18, nhờ đó bộ nhớ là O(1).

### Chạy tay `"ab_a"`
| left | right | Ký tự | Việc làm |
|---|---|---|---|
| 0 | 3 | `a` vs `a` | bằng nhau, tiến cả hai |
| 1 | 2 | `b` vs `_` | `_` không hợp lệ, lùi `right` |
| 1 | 1 | | `left` không còn nhỏ hơn `right`, dừng → `true` |

### Code
```csharp
public static bool IsPalindrome(string text)
{
    int left = 0, right = text.Length - 1;
    while (left < right)
    {
        if (!char.IsLetterOrDigit(text[left])) { left++; continue; }
        if (!char.IsLetterOrDigit(text[right])) { right--; continue; }

        if (char.ToLower(text[left]) != char.ToLower(text[right])) return false;
        left++;
        right--;
    }
    return true;
}
```

### Độ phức tạp
Thời gian O(n), bộ nhớ O(1).

### Bẫy
- `"0P"`: nhiều người chỉ lọc chữ cái, quên chữ số. `'0'` là chữ số hợp lệ, so với `'p'` là khác → `false`.
- Viết `while` lồng để bỏ qua ký tự rác thì phải có điều kiện `left < right` bên trong, nếu không với chuỗi toàn dấu câu sẽ chạy ra ngoài mảng (`IndexOutOfRangeException`). Code trên dùng `continue` nên tránh được.

### Câu hỏi nối tiếp
"Được xoá tối đa 1 ký tự thì có thành palindrome không?" (Valid Palindrome II): khi gặp cặp khác nhau, thử bỏ ký tự bên trái **hoặc** bên phải, rồi kiểm phần còn lại.

---

## Thuật toán 2 — Best Time to Buy and Sell Stock (easy)

### Ý tưởng
Duyệt từng ngày, giữ **giá thấp nhất đã gặp** (`lowestPrice`). Nếu bán hôm nay thì lãi là `price - lowestPrice`; cập nhật lãi lớn nhất.

Brute force là thử mọi cặp (mua i, bán j > i): O(n²). Nói câu này trước rồi mới tối ưu.

### Chạy tay `[7, 1, 5, 3, 6, 4]`
| price | lowestPrice | price − lowestPrice | bestProfit |
|---|---|---|---|
| 7 | 7 | 0 | 0 |
| 1 | 1 | 0 | 0 |
| 5 | 1 | 4 | 4 |
| 3 | 1 | 2 | 4 |
| 6 | 1 | 5 | **5** |
| 4 | 1 | 3 | 5 |

### Code
```csharp
public static int MaxProfit(int[] prices)
{
    int lowestPrice = int.MaxValue, bestProfit = 0;
    foreach (var price in prices)
    {
        lowestPrice = Math.Min(lowestPrice, price);
        bestProfit = Math.Max(bestProfit, price - lowestPrice);
    }
    return bestProfit;
}
```

### Độ phức tạp
Thời gian O(n), bộ nhớ O(1).

### Bẫy
- `[2, 4, 1]` → 2: đừng lấy `max - min` của cả mảng (4 − 1 = 3), vì giá 1 xuất hiện **sau** giá 4, không thể mua sau rồi bán trước.
- Cập nhật `lowestPrice` **trước** khi tính lãi, nên `price - lowestPrice` không bao giờ âm và không bị tràn số với `int.MaxValue`.

### Câu hỏi nối tiếp
"Được mua bán nhiều lần (mỗi lần chỉ giữ 1 cổ phiếu)?" (bản II): cộng mọi đoạn tăng giá, tức cộng `prices[i] - prices[i - 1]` mỗi khi số này dương.

---

## Thuật toán 3 — Valid Parentheses (easy)

### Ý tưởng
Dùng `Stack<char>`, nhưng **gặp ngoặc mở thì push luôn ngoặc đóng tương ứng**. Stack lúc nào cũng là danh sách "các ngoặc đóng đang chờ", cái cần đóng trước nằm trên đỉnh.

Gặp ngoặc đóng thì `Pop` ra so: phải đúng bằng ngoặc vừa gặp. Hết chuỗi, stack phải rỗng.

### Chạy tay `"{[]}"`
| Ký tự | Việc làm | Stack sau (đỉnh bên phải) |
|---|---|---|
| `{` | push `}` | `}` |
| `[` | push `]` | `} ]` |
| `]` | pop ra `]`, khớp | `}` |
| `}` | pop ra `}`, khớp | rỗng → `true` |

### Chạy tay `"([)]"`
| Ký tự | Việc làm | Stack sau |
|---|---|---|
| `(` | push `)` | `)` |
| `[` | push `]` | `) ]` |
| `)` | pop ra `]`, khác `)` | → `false` |

### Code
```csharp
public static bool IsValidParentheses(string brackets)
{
    var expectedClosers = new Stack<char>();

    foreach (var bracket in brackets)
    {
        if (bracket == '(') expectedClosers.Push(')');
        else if (bracket == '[') expectedClosers.Push(']');
        else if (bracket == '{') expectedClosers.Push('}');
        else if (expectedClosers.Count == 0 || expectedClosers.Pop() != bracket) return false;
    }

    return expectedClosers.Count == 0;
}
```
Nhánh `else if` cuối là ngoặc đóng, sai ở 2 trường hợp:
- `expectedClosers.Count == 0`: không có gì đang chờ đóng (ví dụ `"){"`).
- `expectedClosers.Pop() != bracket`: ngoặc đóng đang chờ không khớp (ví dụ `"([)]"`).

`||` dừng ngay khi vế trái đúng, nên stack rỗng thì `Pop()` không bao giờ được gọi, không bị exception.

### Độ phức tạp
Thời gian O(n), bộ nhớ O(n) (trường hợp toàn ngoặc mở).

### Bẫy
- `"(("`: quên kiểm `expectedClosers.Count == 0` ở cuối thì sẽ trả `true`.
- `"){"`: đảo thứ tự thành `expectedClosers.Pop() != bracket || expectedClosers.Count == 0` thì `Pop()` chạy trên stack rỗng, ném `InvalidOperationException`. Kiểm `Count` phải đứng trước.
- Mẹo nhanh: độ dài lẻ thì chắc chắn `false`.

### Câu hỏi nối tiếp
"Nếu chỉ có một loại ngoặc `()` thì sao?": không cần stack, dùng một biến đếm: mở thì +1, đóng thì −1, đếm âm giữa chừng là sai, cuối cùng phải bằng 0. Bộ nhớ O(1).

---

## Thuật toán 4 — Longest Substring Without Repeating Characters (medium)

### Ý tưởng: cửa sổ trượt (sliding window)
Giữ một "cửa sổ" `[windowStart, windowEnd]` luôn không có ký tự lặp. Mỗi bước mở rộng `windowEnd` thêm một ký tự; nếu ký tự đó đã có trong cửa sổ thì dịch `windowStart` sang phải cho tới khi hết lặp. Độ dài cửa sổ lớn nhất từng gặp là đáp án.

Brute force: thử mọi chuỗi con và kiểm có lặp không, O(n³), hoặc O(n²) nếu dùng HashSet.

### Cách 1 — HashSet (dễ viết, nên viết cách này trước)
```csharp
public static int LengthOfLongestUniqueSubstring(string text)
{
    var windowChars = new HashSet<char>();
    int windowStart = 0, longestLength = 0;

    for (int windowEnd = 0; windowEnd < text.Length; windowEnd++)
    {
        // Thêm thất bại nghĩa là đã có trong cửa sổ: bỏ dần ký tự bên trái cho tới khi thêm được
        while (!windowChars.Add(text[windowEnd]))
        {
            windowChars.Remove(text[windowStart]);
            windowStart++;
        }
        longestLength = Math.Max(longestLength, windowEnd - windowStart + 1);
    }
    return longestLength;
}
```
Mỗi ký tự vào cửa sổ một lần và ra tối đa một lần → O(n) (khoảng 2n bước).

### Cách 2 — Dictionary lưu vị trí gặp gần nhất (nhảy thẳng, không lùi từng bước)
```csharp
public static int LengthOfLongestUniqueSubstring(string text)
{
    var lastSeenIndex = new Dictionary<char, int>();
    int windowStart = 0, longestLength = 0;

    for (int windowEnd = 0; windowEnd < text.Length; windowEnd++)
    {
        var currentChar = text[windowEnd];
        if (lastSeenIndex.TryGetValue(currentChar, out var previousIndex) && previousIndex >= windowStart)
            windowStart = previousIndex + 1;

        lastSeenIndex[currentChar] = windowEnd;
        longestLength = Math.Max(longestLength, windowEnd - windowStart + 1);
    }
    return longestLength;
}
```

### Chạy tay `"abba"` với cách 2 (bẫy quan trọng nhất)
| windowEnd | Ký tự | previousIndex | windowStart | Độ dài |
|---|---|---|---|---|
| 0 | a | — | 0 | 1 |
| 1 | b | — | 0 | 2 |
| 2 | b | 1 (≥ 0) | 2 | 1 |
| 3 | a | 0 (**< 2**, đã nằm ngoài cửa sổ) | giữ 2 | 2 |

Thiếu điều kiện `previousIndex >= windowStart` thì ở bước cuối `windowStart` bị **kéo lùi** về 1, ra độ dài 3 (sai).

### Độ phức tạp
Thời gian O(n). Bộ nhớ O(k) với k là số ký tự khác nhau.

### Câu hỏi nối tiếp
"In ra chính chuỗi con đó": lưu thêm `bestStart` mỗi khi cập nhật `longestLength`, cuối cùng `text.Substring(bestStart, longestLength)`.

---

## Thuật toán 5 — Merge Intervals (medium)

### Ý tưởng
1. **Sắp xếp** theo `start` tăng dần (đúng kiểu `Array.Sort` với comparer của Bài 12).
2. Duyệt lần lượt, so khoảng hiện tại với khoảng **cuối cùng đã gộp**:
   - `current.start <= last.end`: chồng nhau → nới `last.end = max(last.end, current.end)`.
   - Ngược lại: không chồng → thêm khoảng mới vào kết quả.

Sau khi sắp xếp, khoảng nào có thể chồng với `last` thì chắc chắn đứng ngay sau nó, nên chỉ cần so với khoảng cuối.

### Chạy tay `[[1,3],[2,6],[8,10],[15,18]]` (đã sắp sẵn)
| current | last trước | Chồng? | merged sau |
|---|---|---|---|
| [1,3] | — | — | [1,3] |
| [2,6] | [1,3] | 2 ≤ 3, có | [1,6] |
| [8,10] | [1,6] | 8 > 6, không | [1,6] [8,10] |
| [15,18] | [8,10] | 15 > 10, không | [1,6] [8,10] [15,18] |

### Code
```csharp
public static int[][] MergeIntervals(int[][] intervals)
{
    if (intervals.Length == 0) return intervals;

    Array.Sort(intervals, (left, right) => left[0].CompareTo(right[0]));

    var merged = new List<int[]> { new[] { intervals[0][0], intervals[0][1] } };
    for (int i = 1; i < intervals.Length; i++)
    {
        var lastMerged = merged[^1];          // ^1 = phần tử cuối cùng
        var currentInterval = intervals[i];

        if (currentInterval[0] <= lastMerged[1])
            lastMerged[1] = Math.Max(lastMerged[1], currentInterval[1]);
        else
            merged.Add(new[] { currentInterval[0], currentInterval[1] });
    }
    return merged.ToArray();
}
```

### Độ phức tạp
Thời gian O(n log n) do sắp xếp; phần duyệt chỉ O(n). Bộ nhớ O(n) cho kết quả.

### Bẫy
- `[[1,4],[2,3]]` → `[[1,4]]`: khoảng sau **nằm trọn** trong khoảng trước. Viết `lastMerged[1] = currentInterval[1]` (không có `Math.Max`) sẽ ra `[1,3]`, sai.
- `[[1,4],[4,5]]`: chạm nhau cũng gộp, nên điều kiện là `<=` chứ không phải `<`. Hỏi interviewer câu này ở bước hỏi rõ đề.
- `[[1,4],[0,4]]`: đầu vào chưa sắp. Quên sắp xếp là sai ngay.
- `Array.Sort` **sửa mảng đầu vào**. Muốn giữ nguyên thì sắp trên bản sao: `intervals.OrderBy(interval => interval[0]).ToArray()`. Đáng nói ra với interviewer.
- `new[] { ... }` khi thêm vào `merged` là để tạo mảng mới, tránh sửa luôn mảng con của đầu vào khi nới `lastMerged[1]`.

### Câu hỏi nối tiếp
"Chèn thêm một khoảng mới vào danh sách đã gộp sẵn" (Insert Interval): thêm các khoảng kết thúc trước khoảng mới, gộp các khoảng chồng với nó, rồi thêm phần còn lại. O(n), không cần sắp lại.
