# Giáo án 30 tiếng: lấy lại khả năng code tay C#

**Người học:** backend .NET khoảng 1 năm kinh nghiệm. Đã dùng C#, LINQ, EF Core, ASP.NET Core hằng ngày nhưng quen dựa vào IntelliSense và AI, nên hụt tay khi phải gõ từ file trắng.

**Mục tiêu:** đạt đúng chuẩn phỏng vấn **junior / junior+ (1 năm)**:
- viết được code C# đúng từ file trắng, không gợi ý, đủ nhanh cho livecode 45–60 phút;
- giải bài thuật toán **easy và medium dễ**;
- trả lời được câu hỏi "vì sao" về collection, OOP, async, DI, EF Core ở mức đã dùng thực tế.

**Không nhắm tới** (mức middle/senior, bị hỏi thì nói "em biết khái niệm, chưa dùng thực tế"): covariance/contravariance, tự khai báo kiểu `delegate`, expression tree, `Span<T>`, cấu trúc bên trong GC, thuật toán hard, đồ thị phức tạp.

**Trọng tâm:** collection (phần bị trượt ở vòng phỏng vấn 29/12) chiếm 5 buổi. Phần cú pháp cơ bản đi nhanh vì bạn đã biết, chỉ cần quen tay lại.

**Cấu trúc:** 15 buổi × 2 tiếng. Có thể học mỗi ngày 1 buổi hoặc gộp 2 buổi/ngày, nhưng **không gộp quá 2 buổi**.

| Chặng | Buổi | Nội dung | Giờ |
|---|---|---|---|
| A | 1 | Khởi động cú pháp | 2 |
| **B** | **2–6** | **Collection** | **10** |
| C | 7–9 | OOP, generic và delegate ở mức dùng | 6 |
| D | 10–12 | LINQ, async, ASP.NET Core + EF Core | 6 |
| E | 13–15 | Thuật toán, dựng API, phỏng vấn thử | 6 |

Bài có nhãn **(nâng cao)** chỉ làm khi còn giờ; bỏ qua không ảnh hưởng mục tiêu.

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
7. **Gắn với việc thật.** Mỗi khái niệm, tự hỏi "ở Omicx mình đã dùng cái này ở đâu". Đó là ví dụ tốt nhất để kể khi phỏng vấn.

## Khung một buổi 2 tiếng

| Phút | Việc |
|---|---|
| 0–15 | Viết lại từ trí nhớ 2 bài của buổi trước |
| 15–25 | Đọc nhanh khái niệm (chỉ đọc, không chép) |
| 25–95 | Làm các bài của buổi, bấm giờ từng bài |
| 95–110 | Bài tổng hợp cuối buổi (bấm giờ chặt) |
| 110–120 | Ghi sổ lỗi; từ chặng B trở đi trả lời miệng 3 câu lý thuyết ở cuối file |

---

## Chặng A — Khởi động cú pháp (buổi 1, 2 tiếng)

Bạn đã biết hết phần này, mục tiêu chỉ là **gõ lại không vấp**. Mỗi bài tối đa 8 phút.

### Buổi 1: Cú pháp nền
- **Khái niệm:** `class Program` + `static void Main` gõ tay; `int`, `long`, `decimal` (tiền luôn dùng `decimal`), `double`; `int.TryParse` với `out var`; string interpolation có format; `switch`; các vòng lặp; `string` bất biến; `Split`, `Join`, `Substring`, `IndexOf`, `Trim`, `ToCharArray`; `char.IsLetter/IsDigit`; `StringBuilder`; `Array.Sort`, `Array.Reverse`.
- **Bài:**
  - [ ] Đọc một dòng từ `Console.ReadLine`, parse ra số tiền `decimal`, báo lỗi nếu không hợp lệ
  - [ ] Kiểm tra palindrome, bỏ qua dấu câu và hoa thường
  - [ ] Nén chuỗi: `aaabbc` → `a3b2c1` bằng `StringBuilder`
  - [ ] Xoay mảng sang phải k bước
  - [ ] Đảo thứ tự các từ trong câu, giữ nguyên từng từ
  - [ ] Tìm min, max, trung bình của mảng không dùng LINQ
- **Tổng hợp (15'):** chuẩn hoá số điện thoại (bỏ khoảng trắng, dấu chấm, đổi `+84` thành `0`), trả về rỗng nếu không đủ 10 số.
- **Checklist gõ không vấp** (mỗi dòng dưới 10 giây):
  - khai báo và khởi tạo `List`, `Dictionary`, `HashSet`, mảng có giá trị sẵn
  - `foreach` duyệt `Dictionary` lấy cả key và value
  - `list.Sort` với lambda so sánh giảm dần

---

## Chặng B — Collection (buổi 2–6, 10 tiếng)

Mọi collection generic nằm trong `System.Collections.Generic`. Trước khi gõ mỗi bài phải **nói ra**: dùng collection nào, vì sao, thao tác chính tốn bao nhiêu.

### Buổi 2: `List<T>`
- **Khái niệm:** khởi tạo rỗng, có sẵn phần tử, có `capacity`; `Add`, `AddRange`, `Insert`, `Remove`, `RemoveAt`, `RemoveAll`; `Count` khác `Capacity`; `Contains`, `IndexOf`, `Find`, `FindAll`, `Exists`; `Sort(Comparison<T>)`; sửa list trong lúc `foreach` thì bị `InvalidOperationException`.
- **Bài:**
  - [ ] Quản lý danh sách khách hàng: thêm, xoá theo id, sửa tên, tìm theo email
  - [ ] Xoá mọi số âm khỏi list theo ba cách: `RemoveAll`, vòng `for` chạy ngược, tạo list mới. Giải thích vì sao `foreach` + `Remove` lỗi
  - [ ] Sắp danh sách giao dịch theo số tiền giảm dần, cùng số tiền thì theo ngày tăng dần
  - [ ] Tách list thành các nhóm con, mỗi nhóm k phần tử
  - [ ] **(nâng cao)** Chèn vào list đã sắp xếp mà vẫn giữ thứ tự, dùng `BinarySearch`
- **Tổng hợp (15'):** gộp hai list đã sắp xếp thành một list đã sắp xếp, không gọi `Sort`.

### Buổi 3: `Dictionary<TKey, TValue>`
- **Khái niệm:** `Add` (ném lỗi nếu trùng key) khác indexer `dict[key] = value` (ghi đè); đọc key không có thì ném `KeyNotFoundException`; `TryGetValue`, `TryAdd`, `ContainsKey`, `GetValueOrDefault`, `Remove`; `Keys`, `Values`; value là collection; `StringComparer.OrdinalIgnoreCase`.
- **Bài:**
  - [ ] Đếm tần suất từng từ trong câu, không phân biệt hoa thường
  - [ ] Tìm ký tự đầu tiên không lặp lại trong chuỗi
  - [ ] Nhóm giao dịch theo khách hàng: `Dictionary<string, List<decimal>>`, in tổng và số giao dịch mỗi khách
  - [ ] Nạp danh sách sản phẩm vào dictionary theo mã để tra nhanh; giải thích vì sao nhanh hơn tìm trong list
  - [ ] Đảo ngược dictionary: từ `mãNhânViên → phòngBan` thành `phòngBan → danh sách mãNhânViên`
- **Tổng hợp (15'):** cho list giao dịch `"tênKhách,sốTiền"`, in top 3 khách có tổng tiền lớn nhất, chưa dùng LINQ.

### Buổi 4: `HashSet<T>`, bằng nhau và băm
- **Khái niệm:** `Add` trả về `bool`; `Contains` O(1); `UnionWith`, `IntersectWith`, `ExceptWith`; dùng object tự định nghĩa làm key của `Dictionary`/`HashSet` thì phải override **cả** `Equals` và `GetHashCode`, hoặc dùng `record`; `IEqualityComparer<T>` ở mức biết dùng.
- **Bài:**
  - [ ] Tìm phần tử trùng đầu tiên trong mảng
  - [ ] Giao, hợp, hiệu của hai danh sách email
  - [ ] Class `Customer` (Id, Email): bỏ khách trùng email bằng `HashSet`. Lần một không override gì, quan sát kết quả sai, rồi sửa bằng `Equals`/`GetHashCode`
  - [ ] Làm lại bài trên bằng `record` và so sánh độ dài code
  - [ ] **(nâng cao)** Làm lại bằng `IEqualityComparer<Customer>` mà không sửa class
- **Tổng hợp (15'):** lấy danh sách khách xuất hiện ở cả tháng 11 lẫn tháng 12 nhưng không có ở tháng 10.

### Buổi 5: `Stack`, `Queue`, `PriorityQueue`, collection có sắp xếp
- **Khái niệm:**
  - `Stack<T>`: `Push`, `Pop`, `Peek`, `TryPop` (LIFO)
  - `Queue<T>`: `Enqueue`, `Dequeue`, `Peek`, `TryDequeue` (FIFO)
  - `PriorityQueue<TElement, TPriority>`: `Dequeue` lấy priority **nhỏ nhất**
  - `SortedDictionary`, `SortedSet`: luôn giữ thứ tự theo key
  - `LinkedList<T>`: chỉ cần biết khi nào dùng
- **Bài:**
  - [ ] Kiểm tra ngoặc hợp lệ `()[]{}` bằng `Stack`
  - [ ] Undo cho chuỗi thao tác sửa văn bản bằng `Stack`
  - [ ] Mô phỏng hàng chờ tổng đài: khách vào bằng `Queue`, agent rảnh thì lấy khách tiếp theo
  - [ ] Hàng chờ ưu tiên: khách VIP được phục vụ trước (`PriorityQueue`)
  - [ ] Bảng xếp hạng luôn sắp theo điểm bằng `SortedDictionary`
  - [ ] **(nâng cao)** Cache LRU sức chứa n bằng `Dictionary` + `LinkedList`
- **Tổng hợp (15'):** lấy k số lớn nhất trong mảng bằng `PriorityQueue`.

### Buổi 6: Chọn collection, interface, kiểm tra chặng B
- **Khái niệm (25'):**
  - `IEnumerable<T>` → `ICollection<T>` → `IList<T>`; `IReadOnlyList<T>`
  - Tham số method nhận kiểu gì, class lộ ra ngoài kiểu gì
  - `IEnumerable` khác `IQueryable` (liên hệ EF Core đang dùng ở công ty)
  - `ConcurrentDictionary` dùng khi nào
- **Bài chọn collection (30'):** với mỗi tình huống, nói ra collection sẽ dùng, rồi gõ phần khai báo và thao tác chính:
  - [ ] Lưu phiên đăng nhập theo token, tra nhanh
  - [ ] Danh sách agent đang rảnh, ai rảnh trước nhận việc trước
  - [ ] Danh sách quyền của một user, kiểm tra có quyền X không
  - [ ] Lịch sử thao tác để quay lại bước trước
  - [ ] Ticket chờ xử lý, ticket khẩn xử lý trước
- **Kiểm tra (65'):**
  - [ ] Chọn ngẫu nhiên 5 bài trong buổi 2–5, viết lại không nhìn, mỗi bài tối đa 8 phút
  - [ ] Trả lời miệng toàn bộ "Câu hỏi lý thuyết collection" ở cuối file, câu nào ấp úng thì đánh dấu
  - [ ] **(nâng cao)** Tự viết `MyList<T>` có mảng bên trong, tự tăng gấp đôi khi đầy

---

## Chặng C — OOP, generic, delegate (buổi 7–9, 6 tiếng)

Thứ tự thành viên trong class: **field → property → constructor → method**.

### Buổi 7: Class, đóng gói, method
- **Khái niệm:** property `private set`, `init`; constructor; `static`, `const`, `readonly`; `record` và `struct` khác `class`; `out`, `ref`; trả về tuple; nullable, `?.`, `??`.
- **Bài:**
  - [ ] Viết `TryParseAmount(string input, out decimal amount)` theo kiểu `TryParse`
  - [ ] `BankAccount`: số dư chỉ đọc từ ngoài; `Deposit`, `Withdraw` có kiểm tra; lịch sử giao dịch là `List` private, lộ ra ngoài dưới dạng `IReadOnlyList`
  - [ ] `record Money(decimal Amount, string Currency)` với phép cộng chỉ khi cùng loại tiền
- **Tổng hợp (15'):** `Transfer(BankAccount from, BankAccount to, decimal amount)`, lỗi ở bước nào thì không bên nào bị đổi số dư.

### Buổi 8: Interface, kế thừa, đa hình, SOLID cơ bản
- **Khái niệm:** `abstract class` khác `interface` (câu hỏi rất hay gặp); `virtual`/`override`; `is`, pattern matching, switch expression; SOLID ở mức nói được ví dụ cho S, O, D; Dependency Injection qua constructor.
- **Bài:**
  - [ ] `IPaymentMethod` với `CalculateFee(decimal amount)`; ba loại thanh toán có quy tắc phí khác nhau; thêm loại thứ tư mà không sửa code cũ (chữ O)
  - [ ] Viết lại phần tính phí bằng một switch expression
  - [ ] `OrderService` nhận `INotifier` qua constructor; viết `FakeNotifier` để test (chữ D)
- **Tổng hợp (15'):** phân loại khách hàng theo tổng chi tiêu và số năm gắn bó bằng switch expression có `when`.

### Buổi 9: Generic và delegate ở mức dùng, exception
- **Mức cần đạt:**
  - Generic: đọc hiểu `List<T>`; tự viết method generic đơn giản và class generic; biết `where T : ...` để làm gì.
  - Delegate: "biến chứa một hàm"; đọc được `Func<int, bool>`, `Action<string>`; viết method nhận `Func` làm tham số; hiểu lambda trong `Where`, `Sort` chính là delegate.
  - Exception: bắt exception cụ thể trước chung; `throw;` khác `throw ex;`; custom exception; `using`.
- **Bài:**
  - [ ] Viết `Swap<T>` và `FirstOrDefault<T>` tự làm, không dùng LINQ
  - [ ] `InMemoryRepository<T> where T : IEntity` dùng `Dictionary<int, T>` bên trong
  - [ ] Tự viết `Filter<T>(IEnumerable<T> items, Func<T, bool> predicate)`
  - [ ] Truyền ba lambda khác nhau vào `Filter` để lọc số chẵn, số dương, số lớn hơn 100
  - [ ] `InsufficientFundsException` dùng trong `BankAccount`
- **Tổng hợp (15'):** tự viết `GroupBy<T, TKey>(IEnumerable<T> items, Func<T, TKey> keySelector)` trả về `Dictionary<TKey, List<T>>`.

---

## Chặng D — LINQ, async, ASP.NET Core (buổi 10–12, 6 tiếng)

### Buổi 10: LINQ
- **Khái niệm:** `Where`, `Select`, `SelectMany`, `OrderBy`/`ThenBy`, `GroupBy`, `Join`, `Any`, `All`, `Count`, `Sum`, `Max`, `First`/`FirstOrDefault`/`Single`, `Distinct`, `Take`/`Skip`, `ToList`, `ToDictionary`, `ToHashSet`; deferred execution.
- **Dữ liệu tự tạo:** `List<Customer>`, `List<Order>` (khách, ngày, số tiền, trạng thái).
- **Bài:** in kết quả bằng `Console.WriteLine`, dòng 1 là "Bài N", dòng 2 là kết quả.
  - [ ] Đơn hàng trên 1 triệu, sắp theo ngày mới nhất
  - [ ] Tổng tiền theo khách hàng, trả về `Dictionary`
  - [ ] Top 3 khách chi nhiều nhất
  - [ ] Khách chưa có đơn nào
  - [ ] Doanh thu theo tháng
  - [ ] Phân trang: trang 2, mỗi trang 5 đơn
  - [ ] Viết lại bài tổng hợp của buổi 3 bằng LINQ
- **Tổng hợp (15'):** khách có tổng chi tiêu tháng này tăng so với tháng trước.

### Buổi 11: async/await
- **Khái niệm:** `Task`, `Task<T>`, `async`/`await`; async giải phóng thread chứ không làm code chạy nhanh hơn; `Task.WhenAll`; `CancellationToken`; vì sao không dùng `.Result`, `.Wait()`; tránh `async void`.
- **Bài:**
  - [ ] Gọi 3 nguồn giả lập bằng `Task.Delay`, tuần tự rồi song song bằng `WhenAll`, so thời gian
  - [ ] Timeout: huỷ sau 2 giây bằng `CancellationTokenSource`
  - [ ] Retry tối đa 3 lần khi gặp exception
- **Tổng hợp (15'):** chuyển `InMemoryRepository<T>` sang các method async.

### Buổi 12: ASP.NET Core và EF Core, những gì 1 năm kinh nghiệm phải nói được
- **Khái niệm (40'), nói được kèm ví dụ ở Omicx:**
  - DI: `AddScoped`, `AddTransient`, `AddSingleton` khác nhau ra sao; vì sao `DbContext` là Scoped; inject Scoped vào Singleton thì lỗi gì
  - Middleware: thứ tự pipeline, `next()`; middleware khác filter
  - EF Core: `Include`, `AsNoTracking`, N+1 là gì và sửa thế nào; `SaveChanges` và transaction; migration
  - REST: chọn method và status code; validate ở DTO
- **Bài (55'):**
  - [ ] Viết tay một middleware log thời gian xử lý request
  - [ ] Viết tay `Program.cs` đăng ký DbContext, một service Scoped, controller
  - [ ] Viết một truy vấn EF lấy khách kèm tài khoản bằng `Include`, và một truy vấn chỉ đọc có `AsNoTracking` + `Select` sang DTO
- **Tổng hợp (15'):** cho một đoạn code bị N+1, chỉ ra chỗ lỗi và viết lại.

---

## Chặng E — Thuật toán, API, phỏng vấn thử (buổi 13–15, 6 tiếng)

### Buổi 13: Thuật toán dựa trên collection
Bấm giờ: easy 15 phút, medium 25–30 phút. Nói to cách làm và độ phức tạp trước khi gõ.
- [ ] Two Sum
- [ ] Valid Anagram
- [ ] Valid Parentheses
- [ ] Group Anagrams
- [ ] Top K Frequent Elements
- [ ] **(nâng cao)** Longest Substring Without Repeating Characters

### Buổi 14: Dựng API từ file trắng
- [ ] Tạo project rỗng (`dotnet new web`), **tự gõ toàn bộ**, không dùng template controller, không nhìn CustomerApi cũ
- [ ] Entity `Customer`, `AppDbContext` với InMemory, DTO request/response có validate
- [ ] Service có interface, đăng ký DI
- [ ] Controller: tạo, lấy theo id, lấy danh sách có phân trang, cập nhật, xoá
- [ ] Trả đúng mã: 201, 200, 400, 404, 409 khi trùng email
- **Giới hạn:** 90 phút. Còn 30 phút: ghi sổ lỗi và so với [DAP_AN_API.md](../OopApiPractice/DAP_AN_API.md).

### Buổi 15: Phỏng vấn thử
- [ ] 15 phút hỏi nhanh: rút ngẫu nhiên 8 câu lý thuyết collection, trả lời to, mỗi câu dưới 1 phút
- [ ] Một bài thuật toán easy (15') và một bài medium dễ (30'), chọn bài chưa làm
- [ ] Một bài thiết kế nhỏ (30'): hàng chờ phân phối cuộc gọi cho agent theo độ ưu tiên, giới hạn số phiên mỗi agent. Chỉ cần class và collection hợp lý, chạy được
- [ ] 20 phút cuối: đọc lại toàn bộ sổ lỗi, đánh dấu lỗi còn lặp lại

---

## Câu hỏi lý thuyết collection

Trả lời miệng, mỗi câu dưới 1 phút, có ví dụ. Câu có **(nâng cao)** thì nắm ý chính là đủ.

1. Mảng khác `List<T>` ở điểm nào? Khi nào vẫn dùng mảng?
2. `Count` và `Capacity` của `List<T>` khác nhau thế nào? Khi đầy thì `List` làm gì?
3. Độ phức tạp của `Add`, `Insert(0, x)`, `Remove`, `Contains`, truy cập theo index của `List<T>`?
4. Vì sao `HashSet.Contains` và `Dictionary.ContainsKey` nhanh hơn `List.Contains`?
5. `dict.Add(key, value)` khác `dict[key] = value` thế nào? Đọc key không có thì sao?
6. Vì sao override `Equals` thì phải override cả `GetHashCode`? Quên thì lỗi gì?
7. `Stack` và `Queue` khác nhau thế nào? Cho một ví dụ thực tế của mỗi loại.
8. `PriorityQueue` lấy phần tử nào ra trước?
9. Vì sao không được thêm hoặc xoá phần tử trong lúc `foreach` một `List`? Cách làm đúng?
10. `IEnumerable<T>`, `ICollection<T>`, `IList<T>` khác nhau thế nào? Tham số method nên nhận kiểu nào?
11. Vì sao nên trả về `IReadOnlyList<T>` thay vì `List<T>` từ một class?
12. `IEnumerable` khác `IQueryable` thế nào khi dùng với EF Core?
13. `Dictionary` có an toàn khi nhiều thread cùng ghi không? Dùng gì thay thế?
14. Đề bài: cần tra cứu nhanh theo id và không trùng. Chọn collection nào? Nếu cần thêm giữ thứ tự theo key thì sao?
15. **(nâng cao)** `Dictionary` lưu dữ liệu bên trong ra sao? Hai key cùng hash code thì sao?
16. **(nâng cao)** `Dictionary`, `SortedDictionary` khác nhau về độ phức tạp thế nào?
17. **(nâng cao)** `yield return` hoạt động ra sao? Deferred execution là gì?

---

## Sổ lỗi

Mỗi bài một dòng. Lỗi nào lặp lại từ lần thứ hai thì in đậm.

| Buổi | Bài | Thời gian | Lỗi compile | Kẹt ở đâu |
|---|---|---|---|---|
| | | | | |
