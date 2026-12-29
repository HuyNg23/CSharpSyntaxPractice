# Giáo án 30 tiếng: học lại code tay C# từ đầu

**Mục tiêu:** viết được code C# đúng từ file trắng, không IntelliSense, không AI, không tra Google, đủ nhanh để làm livecode 45–60 phút.

**Trọng tâm:** collection (phần bị trượt ở vòng phỏng vấn 29/12), chiếm 5 buổi riêng. Các buổi LINQ, thuật toán, API phía sau cũng dùng collection làm nền.

**Cấu trúc:** 15 buổi × 2 tiếng, chia 5 chặng. Có thể học mỗi ngày 1 buổi hoặc gộp 2 buổi/ngày, nhưng **không gộp quá 2 buổi** vì nhớ lâu nhờ học cách ngày chứ không nhờ học dồn.

| Chặng | Buổi | Nội dung | Giờ |
|---|---|---|---|
| A | 1–2 | Cú pháp nền: kiểu, vòng lặp, mảng, chuỗi | 4 |
| **B** | **3–7** | **Collection** | **10** |
| C | 8–10 | Method, OOP, generic, delegate, exception | 6 |
| D | 11–12 | LINQ, async/await | 4 |
| E | 13–15 | Thuật toán, dựng API, phỏng vấn thử | 6 |

---

## Luật khi học (quan trọng hơn nội dung)

1. **Tắt hết gợi ý.** Dán đoạn dưới vào `.vscode/settings.json` của project luyện tập, và không mở Claude/Copilot trong lúc làm bài.
   ```json
   {
     "editor.quickSuggestions": { "other": false, "comments": false, "strings": false },
     "editor.suggestOnTriggerCharacters": false,
     "editor.inlineSuggest.enabled": false,
     "editor.parameterHints.enabled": false,
     "editor.wordBasedSuggestions": "off"
   }
   ```
2. **File trắng.** Mỗi bài bắt đầu từ chỗ trống, kể cả `using`, `class`, `static void Main`. Không copy bài cũ.
3. **Bấm giờ.** Ghi thời gian vào sổ lỗi. Quá giờ thì dừng, xem lại chỗ kẹt, hôm sau làm lại.
4. **Viết xong mới chạy.** Viết trọn bài trước khi build, rồi đếm số lỗi compile. Mục tiêu cuối khoá: **0–1 lỗi compile mỗi bài**.
5. **Nói to khi code** (từ chặng B trở đi): vừa gõ vừa giải thích như đang ngồi với người phỏng vấn, nhất là **vì sao chọn collection này và thao tác này tốn O(gì)**.
6. **Mỗi buổi mở đầu bằng 15 phút "viết lại từ trí nhớ"**: chọn 2 bài của buổi trước, viết lại không nhìn.

## Khung một buổi 2 tiếng

| Phút | Việc |
|---|---|
| 0–15 | Viết lại từ trí nhớ 2 bài của buổi trước |
| 15–25 | Đọc nhanh khái niệm mới (chỉ đọc, không chép) |
| 25–95 | Làm các bài của buổi, bấm giờ từng bài |
| 95–110 | Bài tổng hợp cuối buổi (bấm giờ chặt) |
| 110–120 | Ghi sổ lỗi; với chặng B thì trả lời miệng 3 câu lý thuyết ở cuối file |

---

## Chặng A — Cú pháp nền (buổi 1–2, 4 tiếng)

### Buổi 1: Khung chương trình, kiểu dữ liệu, điều kiện, vòng lặp
- **Khái niệm:** viết `class Program` + `static void Main` bằng tay (không dùng top-level); `int`, `long`, `double`, `decimal`, `bool`, `char`, `string`; ép kiểu; `int.Parse` và `int.TryParse`; string interpolation; `if/else`, `switch`; `for`, `while`, `do-while`, `foreach`, `break`, `continue`.
- **Bài:**
  - [ ] FizzBuzz 1–100
  - [ ] Tổng các chữ số của một số nguyên
  - [ ] Đảo ngược một số nguyên (1234 → 4321)
  - [ ] Kiểm tra số nguyên tố, in các số nguyên tố nhỏ hơn 100
  - [ ] Đọc một dòng từ `Console.ReadLine`, parse ra số, báo lỗi nếu không hợp lệ
- **Tổng hợp (15'):** tính tiền lãi tiết kiệm theo tháng với `decimal`, in bảng từng tháng.

### Buổi 2: Mảng và chuỗi
- **Khái niệm:** `int[]`, mảng 2 chiều, `Array.Sort`, `Array.Reverse`, `Array.IndexOf`, `Length`; mảng có kích thước cố định; `string` bất biến; `Split`, `Join`, `Substring`, `IndexOf`, `Contains`, `Replace`, `Trim`, `ToUpper/ToLower`, `ToCharArray`; `char.IsLetter/IsDigit`; `StringBuilder`.
- **Bài:**
  - [ ] Tìm min, max, trung bình của mảng (không dùng LINQ)
  - [ ] Kiểm tra palindrome, bỏ qua dấu câu và hoa thường
  - [ ] Viết hoa chữ cái đầu mỗi từ
  - [ ] Nén chuỗi: `aaabbc` → `a3b2c1`
  - [ ] Xoay mảng sang phải k bước
- **Tổng hợp (15'):** chuẩn hoá số điện thoại (bỏ khoảng trắng, dấu chấm, đổi `+84` thành `0`), trả về rỗng nếu không đủ 10 số.

---

## Chặng B — Collection (buổi 3–7, 10 tiếng)

Mọi collection generic nằm trong `System.Collections.Generic`. Mỗi bài trong chặng này, trước khi gõ phải **nói ra**: dùng collection nào, vì sao, thao tác chính tốn bao nhiêu.

### Buổi 3: `List<T>`
- **Khái niệm:** khởi tạo rỗng, có sẵn phần tử, có `capacity`; `Add`, `AddRange`, `Insert`, `Remove`, `RemoveAt`, `RemoveAll`, `Clear`; `Count` khác `Capacity`; indexer `list[i]`; `Contains`, `IndexOf`, `Find`, `FindAll`, `FindIndex`, `Exists`; `Sort()`, `Sort(Comparison<T>)`, `Reverse`, `BinarySearch`; `ToArray`, `AsReadOnly`; sửa list trong lúc `foreach` thì bị `InvalidOperationException`.
- **Bài:**
  - [ ] Quản lý danh sách khách hàng: thêm, xoá theo id, sửa tên, tìm theo email
  - [ ] Xoá mọi số âm khỏi list theo ba cách: `RemoveAll`, vòng `for` chạy ngược, tạo list mới. Giải thích vì sao `foreach` + `Remove` lỗi
  - [ ] Sắp danh sách giao dịch theo số tiền giảm dần, cùng số tiền thì theo ngày tăng dần (dùng `Sort` với lambda)
  - [ ] Chèn một phần tử vào list đã sắp xếp mà vẫn giữ thứ tự (dùng `BinarySearch`, xử lý giá trị âm nó trả về)
  - [ ] Tách list thành các nhóm con, mỗi nhóm k phần tử
- **Tổng hợp (15'):** gộp hai list đã sắp xếp thành một list đã sắp xếp, không gọi `Sort`.

### Buổi 4: `Dictionary<TKey, TValue>`
- **Khái niệm:** `Add` (ném lỗi nếu trùng key) khác indexer `dict[key] = value` (ghi đè); đọc `dict[key]` khi thiếu key thì ném `KeyNotFoundException`; `TryGetValue`, `TryAdd`, `ContainsKey`, `ContainsValue`, `GetValueOrDefault`, `Remove`; `Keys`, `Values`; duyệt `foreach (var (key, value) in dict)` và `KeyValuePair`; value là collection (`Dictionary<string, List<int>>`); `StringComparer.OrdinalIgnoreCase`.
- **Bài:**
  - [ ] Đếm tần suất từng từ trong câu, không phân biệt hoa thường
  - [ ] Tìm ký tự đầu tiên không lặp lại trong chuỗi
  - [ ] Nhóm giao dịch theo khách hàng: `Dictionary<string, List<decimal>>`, in tổng và số giao dịch mỗi khách
  - [ ] Tra cứu sản phẩm theo mã: nạp từ list vào dictionary, tra 1000 lần, giải thích vì sao nhanh hơn tìm trong list
  - [ ] Đảo ngược dictionary: từ `mãNhânViên → phòngBan` thành `phòngBan → danh sách mãNhânViên`
- **Tổng hợp (15'):** cho list giao dịch `"tênKhách,sốTiền"`, in top 3 khách có tổng tiền lớn nhất (chưa dùng LINQ).

### Buổi 5: `HashSet<T>`, bằng nhau và băm
- **Khái niệm:** `Add` trả về `bool`; `Contains` O(1); `Remove`; `UnionWith`, `IntersectWith`, `ExceptWith`, `SymmetricExceptWith`, `IsSubsetOf`, `Overlaps`; dùng object tự định nghĩa làm key của `Dictionary`/`HashSet` thì phải override **cả** `Equals` và `GetHashCode` (hoặc dùng `record`); `IEqualityComparer<T>`; `SortedSet<T>`.
- **Bài:**
  - [ ] Tìm phần tử trùng trong mảng; trả về phần tử trùng đầu tiên
  - [ ] Giao, hợp, hiệu của hai danh sách email
  - [ ] Class `Customer` (Id, Email): bỏ khách trùng email bằng `HashSet`. Làm lần một không override gì, quan sát kết quả sai, rồi sửa bằng `Equals`/`GetHashCode`
  - [ ] Làm lại bài trên bằng `IEqualityComparer<Customer>` mà không sửa class `Customer`
  - [ ] Kiểm tra một câu có chứa đủ 26 chữ cái hay không
- **Tổng hợp (15'):** lấy danh sách khách xuất hiện ở cả tháng 11 lẫn tháng 12 nhưng không có ở tháng 10.

### Buổi 6: `Stack`, `Queue`, `PriorityQueue`, `LinkedList`, các collection có sắp xếp
- **Khái niệm:**
  - `Stack<T>`: `Push`, `Pop`, `Peek`, `TryPop`, `TryPeek` (LIFO)
  - `Queue<T>`: `Enqueue`, `Dequeue`, `Peek`, `TryDequeue` (FIFO)
  - `PriorityQueue<TElement, TPriority>`: `Enqueue(element, priority)`, `Dequeue` lấy priority **nhỏ nhất**, cách đổi thành lấy lớn nhất
  - `LinkedList<T>`: `AddFirst`, `AddLast`, `RemoveFirst`, `LinkedListNode`
  - `SortedDictionary`, `SortedList`, `SortedSet`; `IComparable<T>` và `IComparer<T>`
- **Bài:**
  - [ ] Kiểm tra ngoặc hợp lệ `()[]{}` bằng `Stack`
  - [ ] Chức năng Undo cho chuỗi thao tác sửa văn bản bằng `Stack`
  - [ ] Mô phỏng hàng chờ tổng đài: khách vào bằng `Queue`, agent rảnh thì lấy khách tiếp theo
  - [ ] Hàng chờ ưu tiên: khách VIP được phục vụ trước, cùng hạng thì ai đến trước được trước (`PriorityQueue`)
  - [ ] Lấy k số lớn nhất trong mảng bằng `PriorityQueue` kích thước k
  - [ ] Bảng xếp hạng luôn sắp theo điểm bằng `SortedDictionary`, với class `Player` implement `IComparable<Player>`
- **Tổng hợp (15'):** cache LRU sức chứa n bằng `Dictionary` + `LinkedList`, gồm `Get` và `Put`.

### Buổi 7: Interface của collection và kiểm tra chặng B
- **Khái niệm (30'):**
  - Cây interface: `IEnumerable<T>` → `ICollection<T>` → `IList<T>`, `IDictionary<TKey, TValue>`, `ISet<T>`; `IReadOnlyCollection<T>`, `IReadOnlyList<T>`
  - Nên nhận tham số kiểu gì, trả về kiểu gì
  - `yield return`; `IEnumerable` khác `IQueryable`
  - Thread-safe: `ConcurrentDictionary`, `ConcurrentQueue`
- **Bài (45'):**
  - [ ] Tự viết `MyList<T>` có mảng bên trong, tự tăng gấp đôi khi đầy, có `Add`, `RemoveAt`, indexer, `Count`, và implement `IEnumerable<T>` để dùng được với `foreach`
  - [ ] Method trả về `IEnumerable<int>` các số Fibonacci bằng `yield return`, lấy 10 số đầu
- **Kiểm tra (45'):**
  - [ ] Chọn ngẫu nhiên 5 bài trong buổi 3–6, viết lại không nhìn, mỗi bài tối đa 8 phút
  - [ ] Trả lời miệng toàn bộ "Câu hỏi lý thuyết collection" ở cuối file, câu nào ấp úng thì đánh dấu

---

## Chặng C — Method và OOP (buổi 8–10, 6 tiếng)

Thứ tự thành viên trong class: **field → property → constructor → method**.

### Buổi 8: Method, class, đóng gói
- **Khái niệm:** overload; tham số mặc định, named argument; `ref`, `out`, `in`, `params`; trả về tuple; nullable, `?.`, `??`, `??=`; field và property, `private set`, `init`; constructor; `static`, `const`, `readonly`; override `ToString`; `record`, `struct` khác `class`.
- **Bài:**
  - [ ] Viết `TryParseAmount(string input, out decimal amount)` theo kiểu `TryParse`
  - [ ] `BankAccount`: số dư chỉ đọc từ ngoài; `Deposit`, `Withdraw` có kiểm tra; lịch sử giao dịch là `List` private, lộ ra ngoài dưới dạng `IReadOnlyList`
  - [ ] `record Money(decimal Amount, string Currency)` với phép cộng chỉ khi cùng loại tiền
- **Tổng hợp (15'):** `Transfer(BankAccount from, BankAccount to, decimal amount)`, lỗi ở bước nào thì không bên nào bị đổi số dư.

### Buổi 9: Kế thừa, interface, đa hình, pattern matching
- **Khái niệm:** `abstract class`, `interface`, `virtual`/`override`, `base`, `sealed`; `is`, `as`; pattern matching; switch expression.
- **Bài:**
  - [ ] `Shape` trừu tượng với `Area()`; `Circle`, `Rectangle`; tính tổng diện tích một `List<Shape>`
  - [ ] `IPaymentMethod` với `CalculateFee(decimal amount)`; ba loại thanh toán có quy tắc phí khác nhau
  - [ ] Viết lại phần tính phí bằng một switch expression theo kiểu và số tiền
  - [ ] `OrderService` nhận `INotifier` qua constructor
- **Tổng hợp (15'):** phân loại khách hàng theo tổng chi tiêu và số năm gắn bó bằng switch expression có `when`.

### Buổi 10: Generic, delegate, exception
- **Khái niệm:** class và method generic, `where T : ...`; `Func<>`, `Action<>`, `Predicate<>`, lambda; extension method; `try/catch/finally`, `throw;` khác `throw ex;`, custom exception; `using` và `IDisposable`; `enum`.
- **Bài:**
  - [ ] `InMemoryRepository<T> where T : IEntity` dùng `Dictionary<int, T>` bên trong: `Add`, `GetById`, `GetAll`, `Remove`
  - [ ] Tự viết `Filter<T>` và `Map<TSource, TResult>` không dùng LINQ
  - [ ] `InsufficientFundsException` dùng trong `BankAccount`
- **Tổng hợp (15'):** tự viết `GroupBy<T, TKey>(IEnumerable<T> items, Func<T, TKey> keySelector)` trả về `Dictionary<TKey, List<T>>`.

---

## Chặng D — LINQ và async (buổi 11–12, 4 tiếng)

### Buổi 11: LINQ
- **Khái niệm:** `Where`, `Select`, `SelectMany`, `OrderBy`/`ThenBy`, `GroupBy`, `Join`, `Any`, `All`, `Count`, `Sum`, `Max`, `First`/`FirstOrDefault`/`Single`, `Distinct`, `Take`/`Skip`, `ToList`, `ToDictionary`, `ToHashSet`, `ToLookup`; deferred execution.
- **Dữ liệu tự tạo:** `List<Customer>`, `List<Order>` (khách, ngày, số tiền, trạng thái).
- **Bài:** in kết quả bằng `Console.WriteLine`, dòng 1 là "Bài N", dòng 2 là kết quả.
  - [ ] Đơn hàng trên 1 triệu, sắp theo ngày mới nhất
  - [ ] Tổng tiền theo khách hàng, trả về `Dictionary`
  - [ ] Top 3 khách chi nhiều nhất
  - [ ] Khách chưa có đơn nào (làm bằng `HashSet` id khách đã mua)
  - [ ] Doanh thu theo tháng
  - [ ] Phân trang: trang 2, mỗi trang 5 đơn
  - [ ] Viết lại bài 2 và bài 3 của buổi 4 bằng LINQ, so độ dài code
- **Tổng hợp (15'):** khách có tổng chi tiêu tháng này tăng so với tháng trước.

### Buổi 12: async/await
- **Khái niệm:** `Task`, `Task<T>`, `async`/`await`; `Task.WhenAll`; `Task.Delay`; `CancellationToken`; vì sao không dùng `.Result` và `.Wait()`.
- **Bài:**
  - [ ] Gọi 3 nguồn giả lập tuần tự rồi song song bằng `WhenAll`, so thời gian
  - [ ] Timeout: huỷ sau 2 giây bằng `CancellationTokenSource`
  - [ ] Retry tối đa 3 lần khi gặp exception
  - [ ] Nhiều task cùng ghi vào một `Dictionary` bị lỗi; sửa bằng `ConcurrentDictionary`
- **Tổng hợp (15'):** chuyển `InMemoryRepository<T>` sang các method async.

---

## Chặng E — Thuật toán, API, phỏng vấn thử (buổi 13–15, 6 tiếng)

### Buổi 13: Thuật toán dựa trên collection
Bấm giờ: easy 15 phút, medium 25–30 phút. Nói to cách làm và độ phức tạp trước khi gõ.
- [ ] Two Sum (`Dictionary`)
- [ ] Valid Anagram (`Dictionary` hoặc mảng đếm)
- [ ] Group Anagrams (`Dictionary<string, List<string>>`)
- [ ] Top K Frequent Elements (`Dictionary` + `PriorityQueue`)
- [ ] Longest Substring Without Repeating Characters (`HashSet` + cửa sổ trượt)
- [ ] Merge Intervals (`List` + `Sort`)

### Buổi 14: Dựng API từ file trắng
- [ ] Tạo project rỗng (`dotnet new web`), **tự gõ toàn bộ**, không dùng template controller, không nhìn CustomerApi cũ
- [ ] Entity `Customer`, `AppDbContext` với InMemory, DTO request/response có validate
- [ ] Service có interface, đăng ký DI
- [ ] Controller: tạo, lấy theo id, lấy danh sách có phân trang, cập nhật, xoá
- [ ] Trả đúng mã: 201, 200, 400, 404, 409 khi trùng email
- **Giới hạn:** 90 phút. Còn 30 phút: ghi sổ lỗi và so với [DAP_AN_API.md](../OopApiPractice/DAP_AN_API.md).

### Buổi 15: Phỏng vấn thử
- [ ] 15 phút hỏi nhanh: rút ngẫu nhiên 8 câu lý thuyết collection, trả lời to, mỗi câu dưới 1 phút
- [ ] Một bài thuật toán easy (15') và một bài medium (30'), chọn bài chưa làm
- [ ] Một bài thiết kế (30'): hàng chờ phân phối cuộc gọi cho agent theo độ ưu tiên và giới hạn số phiên mỗi agent
- [ ] 20 phút cuối: đọc lại toàn bộ sổ lỗi, đánh dấu lỗi còn lặp lại

---

## Câu hỏi lý thuyết collection

Trả lời miệng, mỗi câu dưới 1 phút, có ví dụ.

1. Mảng khác `List<T>` ở điểm nào? Khi nào vẫn dùng mảng?
2. `Count` và `Capacity` của `List<T>` khác nhau thế nào? Khi đầy thì `List` làm gì?
3. Độ phức tạp của `Add`, `Insert(0, x)`, `Remove`, `Contains`, truy cập theo index của `List<T>`?
4. Vì sao `Contains` của `HashSet` và `ContainsKey` của `Dictionary` nhanh hơn `List.Contains`?
5. `Dictionary` lưu dữ liệu bên trong ra sao? Hai key khác nhau mà cùng hash code thì sao?
6. `dict.Add(key, value)` khác `dict[key] = value` thế nào? Đọc key không có thì sao?
7. Vì sao override `Equals` thì phải override cả `GetHashCode`? Quên thì lỗi gì?
8. `Dictionary`, `SortedDictionary`, `SortedList` khác nhau ra sao? Chọn cái nào khi nào?
9. `Stack` và `Queue` khác nhau thế nào? Cho một ví dụ thực tế của mỗi loại.
10. `PriorityQueue` lấy phần tử nào ra trước? Làm sao để lấy phần tử lớn nhất trước?
11. Vì sao không được thêm hoặc xoá phần tử trong lúc `foreach` một `List`? Cách làm đúng?
12. `IEnumerable<T>`, `ICollection<T>`, `IList<T>` khác nhau thế nào? Tham số method nên nhận kiểu nào?
13. Vì sao nên trả về `IReadOnlyList<T>` thay vì `List<T>` từ một class?
14. `IEnumerable` khác `IQueryable` thế nào khi dùng với EF Core?
15. `yield return` hoạt động ra sao? Deferred execution là gì?
16. `Dictionary` có an toàn khi nhiều thread cùng ghi không? Dùng gì thay thế?
17. `IComparable<T>` khác `IComparer<T>` thế nào?
18. Đề bài: cần tra cứu nhanh theo id, giữ thứ tự chèn, không trùng. Chọn collection nào?

---

## Sổ lỗi

Mỗi bài một dòng. Lỗi nào lặp lại từ lần thứ hai thì in đậm.

| Buổi | Bài | Thời gian | Lỗi compile | Kẹt ở đâu |
|---|---|---|---|---|
| | | | | |
