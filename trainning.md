# Kế hoạch ôn phỏng vấn — Backend .NET, SaaS cho doanh nghiệp tài chính

- **Phỏng vấn:** 10:00 sáng thứ Ba 29/12/2026
- **Bắt đầu ôn:** chiều thứ Hai 21/12/2026
- **Tổng quỹ giờ:** 28 tiếng

| Ngày | Giờ |
|---|---|
| T2 21/12 | 4 |
| T3 22/12 | 5 |
| T4 23/12 | 5 |
| T5 24/12 | 5 |
| T6 25/12 | 4 |
| T7 26/12, CN 27/12 | nghỉ (bận) |
| T2 28/12 | 5 |

## Phân bổ theo mảng

| Mảng | Giờ | Vì sao |
|---|---|---|
| Thuật toán C# | 7h20 | Vòng livecode gần như chắc chắn có 1 bài easy–medium |
| **Cú pháp C# + LINQ + OOP** | **5h10** | Viết nhanh, đúng khi không có IntelliSense; dễ bị hỏi nhanh lý thuyết ngôn ngữ |
| SQL | 5 | Công ty tài chính chấm SQL nặng; CV ghi mạnh T-SQL, window function |
| API nhỏ + multi-tenant | 3 | Có thể bị yêu cầu dựng API trong 45–60 phút; công ty làm SaaS |
| **STAR** | **3** | Chia 3 buổi cách ngày (T4, T6, T2) để nhớ lâu hơn học dồn |
| Phỏng vấn thử | 2 | Tập nói to và giữ nhịp thời gian |
| Nghiệp vụ tiền + đồng thời (**chỉ đọc qua**) | 1 | Chưa rõ nghiệp vụ công ty; chỉ cần trả lời được khái niệm |
| Chuẩn bị cuối | 1 | Câu hỏi ngược, máy móc |
| Sổ lỗi | 0,5 | |

---

## Lịch chi tiết

### T2 21/12 — 4 tiếng: cú pháp collection + hashmap/mảng

- [ ] **1:00** Cú pháp C#, viết tay không IntelliSense — 10 bài trong [Program.cs](Program.cs) (nhãn `[T2 21/12]`)
  - [ ] Dictionary: Bài 1 (đếm ký tự), Bài 2 (TryGetValue), Bài 3 (từ xuất hiện nhiều nhất)
  - [ ] Collection: Bài 5 (HashSet), Bài 6 (Stack), Bài 7 (Queue), Bài 8 (PriorityQueue), Bài 9 (LinkedList)
  - [ ] Bài 12 (`Array.Sort` với comparer), Bài 15 (`Split` + `int.TryParse`)
  - [ ] Đọc đáp án, không code: Bài 4, 10, 14, 19
- [ ] **2:30** Thuật toán (bấm giờ: easy 15', medium 25–30')
  - [ ] Two Sum
  - [ ] Contains Duplicate
  - [ ] Valid Anagram
  - [ ] Group Anagrams
  - [ ] Top K Frequent Elements
- [ ] **0:30** Ghi sổ lỗi (xem mục cuối)

### T3 22/12 — 5 tiếng: two pointers/stack + SQL cơ bản

- [ ] **0:20** Khởi động cú pháp: Bài 16 (`char[]`), Bài 17 (`StringBuilder`), Bài 20 (tràn số)
- [ ] **2:10** Thuật toán — làm trong [Algorithms.cs](Algorithms.cs), đáp án ở [DAP_AN_THUAT_TOAN.md](DAP_AN_THUAT_TOAN.md)
  - [ ] Valid Palindrome (thay cho Bài 18)
  - [ ] Best Time to Buy and Sell Stock (thay cho Bài 21)
  - [ ] Longest Substring Without Repeating Characters
  - [ ] Valid Parentheses
  - [ ] Merge Intervals
- [ ] **2:30** SQL ngày 1 (dùng schema ở mục "Schema luyện SQL")
  - [ ] JOIN các loại; tổng tiền giao dịch theo khách hàng
  - [ ] `GROUP BY` / `HAVING`: khách có trên 5 giao dịch trong tháng
  - [ ] Khách chưa từng giao dịch: `LEFT JOIN ... IS NULL` và `NOT EXISTS`, so sánh hai cách
  - [ ] Giao dịch lớn thứ hai (`OFFSET/FETCH`, `DENSE_RANK`)
  - [ ] Top 3 giao dịch lớn nhất **mỗi** khách (`ROW_NUMBER() OVER (PARTITION BY ...)`)

### T4 23/12 — 5 tiếng: heap/binary search + SQL nâng cao + STAR lượt 1

- [ ] **0:20** Khởi động cú pháp: Bài 11 (`int[,]` / `int[][]`), Bài 13 (`list.Sort` với tuple), Bài 22 (trung điểm)
- [ ] **1:40** Thuật toán
  - [ ] Binary Search
  - [ ] Kth Largest Element in an Array (dùng `PriorityQueue`)
  - [ ] Daily Temperatures
  - [ ] **LRU Cache** (`Dictionary` + `LinkedList`)
- [ ] **2:00** SQL ngày 2
  - [ ] Số dư cộng dồn theo thời gian: `SUM(Amount) OVER (PARTITION BY AccountId ORDER BY CreatedAt)`
  - [ ] So với tháng trước: `LAG`
  - [ ] `RANK` vs `DENSE_RANK` vs `ROW_NUMBER`
  - [ ] Tìm và xoá dòng trùng bằng CTE + `ROW_NUMBER`
  - [ ] Tổng hợp theo ngày giờ VN khi DB lưu UTC
  - [ ] Index: clustered vs non-clustered, covering index, điều kiện sargable, đọc execution plan cơ bản
- [ ] **1:00 STAR lượt 1** — [STAR_CSharp_DotNet.md](../Omicx/STAR_CSharp_DotNet.md)
  - [ ] Đọc câu chuyện 1 (báo cáo hiệu suất sai số liệu) và câu chuyện 2 (xác thực, phân quyền multi-tenant)
  - [ ] Kể to mỗi câu chuyện 1 lần, bấm giờ (~3 phút/câu)

### T5 24/12 — 5 tiếng: cú pháp C# chuyên sâu (LINQ + OOP)

- [ ] **2:00** LINQ — luyện trong `Desktop\LinqPractice` (mỗi bài in 2 dòng: `Bài N`, rồi kết quả)
  - [ ] `Where`, `Select`, `SelectMany`, `OrderBy/ThenBy`, `Skip/Take`, `Distinct`, `Any/All/Count`
  - [ ] `GroupBy` (kèm `Select` tổng hợp), `Join`, `GroupJoin` (left join), `Aggregate`
  - [ ] `ToDictionary`, `ToLookup`, `First` vs `FirstOrDefault` vs `Single`
  - [ ] Deferred execution: query chạy khi nào; `IEnumerable` vs `IQueryable`; `AsNoTracking`; lỗi N+1 trong EF Core
  - [ ] ~10 bài: tổng tiền theo khách, top 3 mỗi nhóm, khách không có giao dịch, gom theo tháng…
- [ ] **2:00** OOP và tính năng ngôn ngữ — luyện trong [`Desktop\OopApiPractice\OopPractice`](../OopApiPractice/README.md), đáp án [DAP_AN_OOP.md](../OopApiPractice/DAP_AN_OOP.md)
  - [ ] `class` vs `struct` vs `record`; value type vs reference type; `ref` / `out` / `in`; boxing
  - [ ] `interface` vs `abstract class`; `virtual` / `override` / `new`; `sealed`; `static`
  - [ ] Property, `init`, access modifier; generic có ràng buộc `where T : ...`
  - [ ] Nullable (`?`, `?.`, `??`, `??=`); pattern matching (`is`, switch expression); tuple và deconstruction
  - [ ] Delegate, `Func` / `Action`, lambda, event; extension method
  - [ ] Exception (`try/catch/finally`, ném lại `throw;` vs `throw ex;`), `using` / `IDisposable`
- [ ] **0:30** SQL: viết 1 stored procedure có tham số, `SET XACT_ABORT ON`, `BEGIN TRAN`, `TRY/CATCH`
- [ ] **0:30** **Đọc qua** (không code), chỉ cần nói được khái niệm
  - [ ] Tiền dùng `decimal`, không dùng `double`; làm tròn `MidpointRounding`
  - [ ] ACID; các isolation level và lỗi tương ứng (dirty read, non-repeatable read, phantom)
  - [ ] Hai request cùng sửa một dòng: optimistic (`rowversion`) vs pessimistic (khoá dòng); idempotency là gì

### T6 25/12 — 4 tiếng: API nhỏ + STAR lượt 2

- [ ] **2:30** Bấm giờ dựng API CRUD (EF Core + SQLite hoặc InMemory) — đề [DE_BAI_API.md](../OopApiPractice/DE_BAI_API.md), kiểm bằng [CustomerApi.http](../OopApiPractice/CustomerApi.http), đáp án [DAP_AN_API.md](../OopApiPractice/DAP_AN_API.md)
  - [ ] Khách hàng / tài khoản: tạo, sửa, xoá, xem chi tiết, danh sách có lọc + phân trang
  - [ ] Validation; mã lỗi đúng: 400 (đầu vào sai), 404 (không có), 409 (trùng dữ liệu)
  - [ ] Đăng ký DI đúng lifetime (Singleton / Scoped / Transient); async/await đúng cách, không dùng `.Result`
- [ ] **0:30** Tenant isolation: thêm `TenantId` + global query filter vào API vừa viết; ôn cách Omicx làm (middleware, DB-per-tenant) để kể
- [ ] **1:00 STAR lượt 2** — [STAR_SQLServer.md](../Omicx/STAR_SQLServer.md)
  - [ ] Câu chuyện 1 (SP SLA đếm sai) và câu chuyện 2 (tab lịch sử email không có dữ liệu)
  - [ ] Tự trả lời mục "Câu hỏi vặn có thể gặp" của cả hai file

### T7 26/12, CN 27/12 — nghỉ

Không bắt buộc. Nếu rảnh 15 phút thì đọc lại sổ lỗi.

### T2 28/12 — 5 tiếng: làm lại, phỏng vấn thử, STAR lượt 3

- [ ] **1:00** Làm lại không nhìn 3–4 bài trong sổ lỗi bị sai nhiều nhất (thuật toán hoặc LINQ)
- [ ] **2:00** Phỏng vấn thử, nói to suốt
  - [ ] 45' thuật toán (1 bài medium chưa làm)
  - [ ] 45' SQL (1 truy vấn window function) + hỏi nhanh C# (LINQ, OOP, async)
  - [ ] 30' xem lại chỗ bí, chỗ nói lan man
- [ ] **1:00 STAR lượt 3**
  - [ ] Kể cả 6 câu chuyện (3 C# + 3 SQL) **không nhìn file**
  - [ ] Nối với domain tài chính / SaaS: độ chính xác số liệu, cách ly dữ liệu giữa tenant, phân quyền
  - [ ] Học thuộc bảng "Câu hỏi thường gặp → kể câu chuyện nào" ở cuối mỗi file
- [ ] **1:00** Chuẩn bị cuối
  - [ ] 3 câu hỏi ngược cho nhà tuyển dụng (sản phẩm/nghiệp vụ, team, quy trình review/deploy)
  - [ ] Nếu phỏng vấn online: kiểm IDE, mic, camera, mạng
  - [ ] Ngủ sớm

### T3 29/12 — sáng

- [ ] 20–30' làm 1 bài easy cho nóng tay
- [ ] Đọc lướt sổ lỗi và phần "Bản STAR" ngắn
- [ ] Không học thêm gì mới

---

## Cách làm một bài livecode

1. Hỏi rõ đề: đầu vào, giới hạn, ca rỗng / âm / trùng.
2. Lấy 1–2 ví dụ, nêu cách brute force và độ phức tạp.
3. Tối ưu, nói ý tưởng trước khi code.
4. Code, vừa viết vừa nói mình đang làm gì.
5. Chạy tay 1 ví dụ, sửa lỗi.
6. Nêu độ phức tạp thời gian / bộ nhớ.

Tập không dùng IntelliSense (LeetCode hoặc Notepad). Quá giờ thì xem lời giải, hôm sau viết lại không nhìn.

## Schema luyện SQL

```sql
CREATE TABLE Customers (
    Id INT PRIMARY KEY, TenantId INT, FullName NVARCHAR(100), CreatedAt DATETIME2
);
CREATE TABLE Accounts (
    Id INT PRIMARY KEY, CustomerId INT REFERENCES Customers(Id),
    Currency CHAR(3), Balance DECIMAL(18,2)
);
CREATE TABLE Transactions (
    Id BIGINT PRIMARY KEY, AccountId INT REFERENCES Accounts(Id),
    Type VARCHAR(10),            -- DEPOSIT / WITHDRAW / TRANSFER_IN / TRANSFER_OUT
    Amount DECIMAL(18,2), CreatedAt DATETIME2  -- UTC
);
```

## Sổ lỗi

Mỗi bài sai hoặc quá giờ ghi một dòng.

| Ngày | Bài | Sai ở đâu | Ý chính cần nhớ |
|---|---|---|---|
| | | | |

---

## Chưa chốt, cần thảo luận

- Thể thức vòng livecode (nền tảng, thời lượng, có IDE không, thuật toán hay dựng project): nên hỏi HR. Biết rồi thì dời giờ giữa thuật toán / SQL / API cho khớp.
- Nghiệp vụ cụ thể của công ty (ngân hàng, chứng khoán, bảo hiểm, cho vay…): nếu biết sớm, có thể lấy lại 1–2 tiếng từ cú pháp C# để ôn nghiệp vụ đó.
- CV bản gửi công ty này chưa đọc. Nếu khác bản game nhiều thì cần soát lại xem STAR có khớp với CV không.
