// Thuật toán ngày T3 22/12 — 3 easy, 2 medium.
// Viết code vào các method có "TODO", giữ nguyên tên và tham số của method.
// Chạy: dotnet run. Mỗi test in OK, SAI (kèm kết quả mong đợi) hoặc LỖI (có exception).
// Bấm giờ: easy 15 phút, medium 25–30 phút. Làm xong hoặc quá giờ mới mở DAP_AN_THUAT_TOAN.md.

static class Algorithms
{
    // =================================================================
    // Thuật toán 1 — Valid Palindrome (easy, 15 phút)
    // =================================================================
    // Cho chuỗi text. Chỉ xét chữ cái và chữ số, không phân biệt hoa thường,
    // bỏ qua mọi ký tự khác (khoảng trắng, dấu câu, gạch dưới...).
    // Trả true nếu phần còn lại đọc xuôi và đọc ngược giống nhau.
    //
    // Ví dụ: "A man, a plan, a canal: Panama" → true   (còn lại "amanaplanacanalpanama")
    //        "race a car"                     → false  (còn lại "raceacar")
    //
    // Yêu cầu: O(n) thời gian, O(1) bộ nhớ — KHÔNG tạo chuỗi mới (khác cách làm ở Bài 18).
    public static bool IsPalindrome(string text)
    {
        int left = 0;
        int right = text.Length - 1;
        while(left < right)
        {
            if (!char.IsLetterOrDigit(text[left]))
            {
                left++;
                continue;
            }
            if (!char.IsLetterOrDigit(text[right]))
            {
                right--;
                continue;
            }
            if(char.ToLower(text[left]) != char.ToLower(text[right]))
                 return false;
                 left++;
                 right--;
        }
        return true;
    }

    // =================================================================
    // Thuật toán 2 — Best Time to Buy and Sell Stock (easy, 15 phút)
    // =================================================================
    // prices[i] là giá cổ phiếu ngày thứ i. Được mua đúng 1 lần và bán đúng 1 lần,
    // ngày bán phải SAU ngày mua. Trả về lợi nhuận lớn nhất; không có lãi thì trả 0.
    //
    // Ví dụ: [7, 1, 5, 3, 6, 4] → 5   (mua giá 1, bán giá 6)
    //        [7, 6, 4, 3, 1]    → 0   (giá chỉ giảm, không giao dịch)
    //
    // Yêu cầu: O(n) thời gian — duyệt mảng một lần.
    public static int MaxProfit(int[] prices)
    {
        int bestProfit = 0;
        int lowestPrice = int.MaxValue;
        foreach( int price in prices)
        {
            lowestPrice = Math.Min(lowestPrice, price);
            bestProfit = Math.Max(bestProfit, price - lowestPrice);
        }
        return bestProfit;
    }

    // =================================================================
    // Thuật toán 3 — Valid Parentheses (easy, 15 phút)
    // =================================================================
    // brackets chỉ gồm các ký tự ( ) [ ] { }. Trả true nếu:
    //   - mỗi ngoặc mở được đóng bằng đúng loại ngoặc đó,
    //   - ngoặc mở sau phải được đóng trước,
    //   - không thừa ngoặc mở hay ngoặc đóng nào.
    //
    // Ví dụ: "()[]{}" → true
    //        "{[]}"   → true
    //        "([)]"   → false  (ngoặc [ chưa đóng đã gặp ))
    //
    // Yêu cầu: O(n) thời gian.
    public static bool IsValidParentheses(string brackets)
    {
        var expectedClosers = new Stack<char>();
        foreach (var bracket in brackets){
            if(bracket == '(') expectedClosers.Push(')');
            else if (bracket == '{') expectedClosers.Push('}');
            else if (bracket == '[') expectedClosers.Push(']');
            else if (expectedClosers.Count == 0 || expectedClosers.Pop() != bracket)
                return false;
        }
        return expectedClosers.Count == 0;
    }

    // =================================================================
    // Thuật toán 4 — Longest Substring Without Repeating Characters (medium, 25–30 phút)
    // =================================================================
    // Trả về độ dài của chuỗi con LIÊN TIẾP dài nhất trong text mà không có ký tự nào lặp lại.
    //
    // Ví dụ: "abcabcbb" → 3   ("abc")
    //        "bbbbb"    → 1   ("b")
    //        "pwwkew"   → 3   ("wke"; "pwke" không tính vì không liên tiếp)
    //
    // Yêu cầu: O(n) thời gian. Cách thử mọi chuỗi con O(n²) hoặc O(n³) chỉ dùng để nói ý tưởng ban đầu.
    public static int LengthOfLongestUniqueSubstring(string text)
    {
        var windowChar = new HashSet<char>();
        int windowStart = 0, longestSubString = 0;
        for(int windowEnd = 0; windowEnd < text.Length; windowEnd++)
        {
            while (!windowChar.Add(text[windowEnd]))
            {
                windowChar.Remove(text[windowStart]);
                windowStart++;
            }
            longestSubString = Math.Max(longestSubString, windowEnd - windowStart + 1);
        }
        return longestSubString;
    }

    // =================================================================
    // Thuật toán 5 — Merge Intervals (medium, 25–30 phút)
    // =================================================================
    // Mỗi phần tử intervals[i] = [start, end]. Gộp mọi khoảng chồng lên nhau
    // (chạm nhau cũng tính là chồng, ví dụ [1,4] và [4,5]). 
    // Trả về các khoảng sau khi gộp,
    // sắp theo start tăng dần. Đầu vào CHƯA được sắp xếp.
    //
    // Ví dụ: [[1,3],[2,6],[8,10],[15,18]] → [[1,6],[8,10],[15,18]]
    //        [[1,4],[4,5]]                → [[1,5]]
    //
    // Yêu cầu: O(n log n) thời gian.
    public static int[][] MergeIntervals(int[][] intervals)
    {
        if (intervals.Length == 0) return intervals;
        Array.Sort(intervals, (left, right) => left[0].CompareTo(right[0]));
        var merged = new List<int[]> {new[] {intervals[0][0], intervals[0][1]}};

        for (int i = 1; i<intervals.Length; i++)
        {
            var lastInterval = merged[^1];
            var currentIntervals = intervals[i];
            if(currentIntervals[0] <= lastInterval[1])
                lastInterval[1] = Math.Max(lastInterval[1], currentIntervals[1]);
            else
                merged.Add(new[] {currentIntervals[0], currentIntervals[1]});
        }
        return merged.ToArray();

    }

    // =================================================================
    // Phần chạy test — không cần sửa
    // =================================================================
    public static void Run()
    {
        Console.WriteLine();
        Console.WriteLine("===== THUẬT TOÁN =====");

        Console.WriteLine("Thuật toán 1 — Valid Palindrome");
        Check("\"A man, a plan, a canal: Panama\"", () => IsPalindrome("A man, a plan, a canal: Panama"), true);
        Check("\"race a car\"", () => IsPalindrome("race a car"), false);
        Check("\" \"", () => IsPalindrome(" "), true);
        Check("\"0P\"", () => IsPalindrome("0P"), false);
        Check("\"ab_a\"", () => IsPalindrome("ab_a"), true);

        Console.WriteLine("Thuật toán 2 — Best Time to Buy and Sell Stock");
        Check("[7,1,5,3,6,4]", () => MaxProfit(new[] { 7, 1, 5, 3, 6, 4 }), 5);
        Check("[7,6,4,3,1]", () => MaxProfit(new[] { 7, 6, 4, 3, 1 }), 0);
        Check("[2,4,1]", () => MaxProfit(new[] { 2, 4, 1 }), 2);
        Check("[1]", () => MaxProfit(new[] { 1 }), 0);
        Check("[3,3,3]", () => MaxProfit(new[] { 3, 3, 3 }), 0);

        Console.WriteLine("Thuật toán 3 — Valid Parentheses");
        Check("\"()\"", () => IsValidParentheses("()"), true);
        Check("\"()[]{}\"", () => IsValidParentheses("()[]{}"), true);
        Check("\"(]\"", () => IsValidParentheses("(]"), false);
        Check("\"([)]\"", () => IsValidParentheses("([)]"), false);
        Check("\"{[]}\"", () => IsValidParentheses("{[]}"), true);
        Check("\"((\"", () => IsValidParentheses("(("), false);
        Check("\"){\"", () => IsValidParentheses("){"), false);

        Console.WriteLine("Thuật toán 4 — Longest Substring Without Repeating Characters");
        Check("\"abcabcbb\"", () => LengthOfLongestUniqueSubstring("abcabcbb"), 3);
        Check("\"bbbbb\"", () => LengthOfLongestUniqueSubstring("bbbbb"), 1);
        Check("\"pwwkew\"", () => LengthOfLongestUniqueSubstring("pwwkew"), 3);
        Check("\"\"", () => LengthOfLongestUniqueSubstring(""), 0);
        Check("\"dvdf\"", () => LengthOfLongestUniqueSubstring("dvdf"), 3);
        Check("\"abba\"", () => LengthOfLongestUniqueSubstring("abba"), 2);
        Check("\"tmmzuxt\"", () => LengthOfLongestUniqueSubstring("tmmzuxt"), 5);

        Console.WriteLine("Thuật toán 5 — Merge Intervals");
        Check("[[1,3],[2,6],[8,10],[15,18]]",
            () => FormatIntervals(MergeIntervals(new[] { new[] { 1, 3 }, new[] { 2, 6 }, new[] { 8, 10 }, new[] { 15, 18 } })),
            "[[1,6],[8,10],[15,18]]");
        Check("[[1,4],[4,5]]",
            () => FormatIntervals(MergeIntervals(new[] { new[] { 1, 4 }, new[] { 4, 5 } })),
            "[[1,5]]");
        Check("[[1,4],[0,4]]",
            () => FormatIntervals(MergeIntervals(new[] { new[] { 1, 4 }, new[] { 0, 4 } })),
            "[[0,4]]");
        Check("[[1,4],[2,3]]",
            () => FormatIntervals(MergeIntervals(new[] { new[] { 1, 4 }, new[] { 2, 3 } })),
            "[[1,4]]");
        Check("[[5,7]]",
            () => FormatIntervals(MergeIntervals(new[] { new[] { 5, 7 } })),
            "[[5,7]]");
    }

    static void Check<TResult>(string inputDisplay, Func<TResult> computeResult, TResult expected)
    {
        TResult actual;
        try
        {
            actual = computeResult();
        }
        catch (Exception exception)
        {
            Console.WriteLine($"  LỖI {inputDisplay} → {exception.GetType().Name}");
            return;
        }

        var passed = EqualityComparer<TResult>.Default.Equals(actual, expected);
        var status = passed ? "OK " : "SAI";
        var hint = passed ? "" : $"   (mong đợi {expected})";
        Console.WriteLine($"  {status} {inputDisplay} → {actual}{hint}");
    }

    static string FormatIntervals(int[][] intervals) =>
        "[" + string.Join(",", intervals.Select(interval => $"[{interval[0]},{interval[1]}]")) + "]";
}
