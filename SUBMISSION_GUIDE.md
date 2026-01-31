# 📋 Hướng dẫn Nộp Bài Kiểm Tra 02

## Thông tin sinh viên
- **MSSV:** 335
- **Họ và tên:** Ngô Minh Khôi
- **Môn học:** Lập trình Web với ASP.NET Core (Razor Pages)
- **Ngày nộp:** 25/01/2026

---

## 🎯 Phạm vi Dự án hoàn thành

### ✅ Tất cả yêu cầu bắt buộc đã hoàn thành:

**I. Database Schema (Code First)**
- ✅ `335_Members` - Quản lý hội viên
- ✅ `335_TransactionCategories` - Danh mục Thu/Chi động
- ✅ `335_Transactions` - Ghi nhận giao dịch
- ✅ `335_Challenges` - Kèo đấu (Đơn/Đôi/Mini-game)
- ✅ `335_Participants` - Người tham gia kèo
- ✅ `335_Matches` - Trận đấu chi tiết (4 người chơi)
- ✅ `335_News` - Tin tức & thông báo
- ✅ `335_Bookings` - Đặt sân

**II. 5 Module Chức Năng**

**Module 1: Quản lý Hội viên**
- ✅ Danh sách thành viên (Active/Inactive)
- ✅ Badge [PRO] khi Rank > 5.0
- ✅ Badge [Newbie] khi Rank < 2.0
- ✅ Chi tiết hồ sơ: Họ tên, Ngày tham gia, Trình độ DUPR
- ✅ Thêm hội viên mới (Admin)

**Module 2: Tài chính Động**
- ✅ CRUD Danh mục Thu/Chi (Admin thêm/sửa/xóa)
- ✅ Ghi nhận Thu/Chi linh hoạt
- ✅ Hiển thị tổng quỹ hiện tại
- ✅ **Cảnh báo đỏ: "QUỸ ĐANG ÂM!"** khi dư < 0
- ✅ Xuất Excel báo cáo giao dịch (Bonus)

**Module 3: Sàn đấu Kèo**
- ✅ Tạo Kèo với Tiêu đề, Mô tả Phần thưởng
- ✅ Chế độ: Đơn / Đôi / Mini-game
- ✅ Nhập Lệ phí (EntryFee) cho Mini-game
- ✅ Hưởng ứng: Nút "Tham gia Kèo"
- ✅ Tính Quỹ thưởng tự động: Pot = Số người × EntryFee
- ✅ Hiển thị "Quỹ thưởng hiện tại" khích lệ hội viên
- ✅ Card nổi bật phần thưởng

**Module 4: Ghi nhận Trận đấu**
- ✅ Chỉ Admin được ghi nhận kết quả
- ✅ Quy trình:
  1. Chọn Kèo (hoặc để trống - giao hữu)
  2. Chọn Thể thức (Đơn/Đôi)
  3. 4 Dropdown chọn người chơi (Đơn: 2 người, Đôi: 4 người)
  4. Validate: 1 người không xuất hiện 2 lần
  5. Checkbox IsRanked (tính điểm)
- ✅ Xử lý tự động:
  - Ranked: Winner +0.1, Loser -0.1
  - Mini-game: Đóng Kèo khi hoàn thành

**Module 5: Tin tức & Thông báo**
- ✅ Admin đăng thông báo/bài viết
- ✅ Hiển thị tin tức mới nhất ở Dashboard
- ✅ Danh sách đầy đủ trên trang News

**III. UI/UX**
- ✅ Razor Pages + Bootstrap 5 (Responsive)
- ✅ Dashboard với chỉ số quan trọng
  - 💰 Quỹ hiện tại
  - 👥 Tổng hội viên
  - 🎯 Kèo đang mở
  - 🏆 Tổng trận đấu
- ✅ Top 5 cao thủ (Right Sidebar)
- ✅ Tin tức mới nhất
- ✅ Card design cho Sàn đấu
- ✅ Navigation menu đầy đủ

**IV. Bonus Features**
- ✅ **Export Excel** - Xuất lịch sử Thu/Chi PDF-style (ClosedXML)
- ✅ **Top Ranking Widget** - Top 5 cao thủ trên Dashboard
- ✅ **Validate Tuổi** - Cảnh báo "Cẩn thận chấn thương nhé!" nếu tuổi < 10 hoặc > 80
- ✅ **Tính Quỹ tự động** - Mini-game hiển thị Pot = Số người × Lệ phí
- ✅ **Rank Badge động** - Tự động cập nhật [PRO]/[Newbie]

---

## 🚀 Cách Chạy Ứng dụng

### Yêu cầu
- .NET SDK 10.0+
- SQL Server Express (LocalDB hoặc Server)

### Hướng dẫn
```bash
cd d:\back-end\kiemtra2\PCMSystem

# Restore packages
dotnet restore

# Cập nhật database (tạo schema + seed data)
dotnet ef database update

# Chạy ứng dụng
dotnet run
```

**Truy cập:** http://localhost:5203

### Dữ liệu mẫu
- **Danh mục mặc định:** Tiền sân, Mua bóng, Nước, Quỹ tháng, Tài trợ, Thu giải đấu
- **Admin có thể thêm hội viên** qua trang Members/Create

---

## 📁 Cấu trúc Project
```
PCMSystem/
├── Models/
│   ├── Member.cs              # Hội viên (RankLevel, Badges)
│   ├── TransactionCategory.cs # Danh mục Thu/Chi
│   ├── Transaction.cs         # Giao dịch
│   ├── Challenge.cs           # Kèo (Mode, EntryFee, TotalPot)
│   ├── Participant.cs         # Người tham gia kèo
│   ├── Match.cs               # Trận đấu (4 FK cho 4 người chơi)
│   ├── News.cs                # Tin tức
│   └── Booking.cs             # Đặt sân
│
├── Data/
│   └── ApplicationDbContext.cs # EF Core DbContext
│
├── Pages/
│   ├── Index.cshtml(.cs)       # Dashboard chính
│   ├── Members/
│   │   ├── Index.cshtml(.cs)   # Danh sách hội viên + Badge
│   │   ├── Details.cshtml(.cs) # Chi tiết hội viên
│   │   └── Create.cshtml(.cs)  # Thêm hộiviên + Validate tuổi
│   ├── Treasury/
│   │   ├── Transactions.cshtml(.cs)       # Lịch sử + Cảnh báo quỹ âm + Export
│   │   ├── Categories.cshtml(.cs)         # CRUD danh mục
│   │   └── CreateTransaction.cshtml(.cs)  # Thêm giao dịch
│   ├── Challenges/
│   │   ├── Index.cshtml(.cs)   # Danh sách kèo (Card)
│   │   ├── Details.cshtml(.cs) # Chi tiết kèo + TotalPot
│   │   └── Create.cshtml(.cs)  # Tạo kèo (Mode -> EntryFee)
│   ├── Matches/
│   │   ├── Index.cshtml(.cs)   # Lịch sử trận đấu
│   │   └── Create.cshtml(.cs)  # Ghi nhận trận (4 dropdowns + Validate)
│   ├── News/
│   │   ├── Index.cshtml(.cs)   # Tin tức & Thông báo
│   │   └── Create.cshtml(.cs)  # Đăng bài (Admin)
│   └── Shared/
│       └── _Layout.cshtml      # Layout + Menu bar
│
├── Controllers/
│   └── TreasuryApiController.cs # Export Excel (Bonus)
│
├── Migrations/
│   └── InitialCreate/           # Database migration
│
└── appsettings.json             # Connection string, Logging
```

---

## 🔐 Connection String

File: `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PCMSystem;Trusted_Connection=true;"
  }
}
```

Nếu dùng SQL Server khác:
```
Server=YOUR_SERVER;Database=PCMSystem;User Id=sa;Password=YOUR_PASSWORD;
```

---

## 📊 Chức năng Chi tiết

### Quản lý Hội viên
- Tính tuổi tự động từ DOB
- Hiển thị Rank Badge [PRO] (>5.0) hoặc [Newbie] (<2.0)
- Đánh dấu trạng thái Active/Inactive

### Tài chính
- **Thu:** Quỹ tháng, Tài trợ, Thu giải đấu
- **Chi:** Tiền sân, Mua bóng, Nước
- **Admin thêm danh mục mới:** "Tiền phạt đi trễ"
- **Tự động cảnh báo:** Quỹ < 0 → Hiển thị đỏ rực

### Sàn đấu
- Kèo Thách đấu (1v1, 2v2): Phần thưởng tự do
- Kèo Mini-game: Lệ phí + Quỹ tự động = Người × Lệ phí
- Validate: Một người không thể vào 2 lần

### Trận đấu
- **Chỉ Admin ghi nhận**
- Validate: 4 người khác nhau (Đôi) hoặc 2 người khác nhau (Đơn)
- Ranked: Cập nhật Rank Level (+0.1 / -0.1)
- Mini-game: Tự động đóng Kèo

### Dashboard
- Chỉ số tổng hợp 4 boxes
- Top 5 cao thủ (Widget bên phải)
- Tin tức 3 bài mới nhất

---

## 🎓 Công nghệ Sử dụng

- **Framework:** ASP.NET Core 10.0
- **Web:** Razor Pages
- **Database:** EF Core Code First + SQL Server
- **Auth:** ASP.NET Core Identity
- **UI:** Bootstrap 5
- **Export:** ClosedXML (Excel)
- **ORM:** Entity Framework Core

---

## 📝 Ghi chú

1. **Authentication:** Hệ thống đã cài Identity nhưng chưa fully integrate
2. **Authorization:** Admin check cần thêm Middleware/Policy (chỉ 1 Admin)
3. **Seed Data:** Database tự động tạo 6 danh mục Thu/Chi ban đầu

---

## ✨ Tính năng Nổi bật

🎨 **Giao diện:**
- Navbar multi-level menu
- Responsive Bootstrap
- Card design hiệu quả

⚡ **Tính năng:**
- Tài chính minh bạch
- Quỹ thưởng Mini-game tính tự động
- Rank System động
- Validate đa chiều

📊 **Báo cáo:**
- Export Excel giao dịch
- Top Ranking Widget
- Dashboard thống kê

---

## 📧 Liên hệ / Thông tin

**Sinh viên:** Ngô Minh Khôi (335)  
**Dự án:** Hệ thống Quản lý CLB Pickleball "Vợt Thủ Phố Núi"  
**Ngôn ngữ:** C#, SQL, HTML, CSS, JavaScript  

---

**Chúc mừng CLB Pickleball "Vợt Thủ Phố Núi" - Vui - Khỏe - Có Thưởng! 🎾**

---

## 🔗 Link Nộp

**Khi nộp, gửi tin nhắn theo format:**
```
NỘP BÀI THI: 335 - Ngô Minh Khôi - [LINK GITHUB REPOSITORY]
```

*Đảm bảo Repository ở chế độ Public và có .gitignore hoạt động tốt (không upload bin/obj)*
