# 🎾 Hệ thống Quản lý CLB Pickleball "Vợt Thủ Phố Núi" (PCM)

**Hệ thống quản lý hoạt động chi tiết cho CLB Pickleball với các tính năng: Quản lý hội viên, Tài chính minh bạch, Sàn đấu Kèo, Ghi nhận Trận đấu, và Tin tức.**

## 📋 Thông tin dự án

- **Tên dự án:** PCMSystem (Pickleball Club Manager)
- **Môn học:** Lập trình Web với ASP.NET Core (Razor Pages)
- **Công nghệ:** ASP.NET Core, Entity Framework Core, SQL Server, Identity
- **MSSV:** 335
- **Họ và tên:** Ngô Minh Khôi
- **Tinh thần CLB:** Vui - Khỏe - Có Thưởng

---

## 🎯 Các Module Chức Năng

### Module 1: 👥 Quản lý Hội viên
- Danh sách hội viên hoạt động
- Chi tiết hồ sơ thành viên
- Hiển thị **Rank Badge:**
  - 🏆 **[PRO]** (Rank > 5.0)
  - 🌱 **[Newbie]** (Rank < 2.0)
- Thông tin: Họ tên, Ngày tham gia, Trình độ DUPR

### Module 2: 💰 Quản lý Tài chính Động
- **Danh mục Thu/Chi động:** Admin có quyền thêm/sửa/xóa
- **Ghi nhận giao dịch:** Thu tiền hoặc Chi tiền với danh mục linh hoạt
- **Cảnh báo quỹ âm:** Hiển thị **"CẢNH BÁO: QUỸ ĐANG ÂM!"** khi tổng dư < 0
- **Hiển thị tổng quỹ:** Tính toán thực thời

### Module 3: 🎾 Sàn đấu Kèo & Giải trí
- **Tạo Kèo:**
  - Tiêu đề, Chế độ (Đơn/Đôi/Mini-game)
  - Mô tả phần thưởng tự do (VD: "20 quả trứng", "Nồi lẩu")
  - Lệ phí cho Mini-game (VD: 20.000đ/người)
- **Hưởng ứng:** Nút "Tham gia Kèo"
- **Logic tính thưởng Mini-game:**
  - Quỹ thưởng tự động = Số người × Lệ phí
  - Hiển thị "Quỹ thưởng hiện tại" để khích lệ

### Module 4: 🏆 Trọng tài & Ghi nhận Trận đấu
- **Chỉ Admin được ghi nhận kết quả**
- **Quy trình nhập liệu:**
  1. Chọn Kèo (hoặc để trống nếu giao hữu)
  2. Chọn Thể thức (Đơn/Đôi)
  3. Chọn 4 Dropdown:
     - Nếu Đơn: Winner1 vs Loser1
     - Nếu Đôi: Winner1 & Winner2 vs Loser1 & Loser2
  4. Validate: 1 người không xuất hiện 2 lần
  5. Checkbox IsRanked
- **Xử lý tự động:**
  - Ranked: Winner +0.1, Loser -0.1
  - Mini-game Challenge: Tự động đóng Kèo khi hoàn thành

### Module 5: 📰 Tin tức & Thông báo
- Admin đăng thông báo lịch hoạt động, đóng quỹ
- Vinh danh tay vợt lên Rank
- Hiển thị danh sách tin tức mới nhất ở Trang chủ

---

## 💾 Cấu trúc Database

Tất cả tên bảng bắt đầu với `335_` (3 số cuối MSSV):

### Nhóm Quản trị & Hội viên
- `335_Members`: Id, IdentityUserId, FullName, DOB, PhoneNumber, JoinDate, RankLevel, Status

### Nhóm Tài chính
- `335_TransactionCategories`: Id, CategoryName, Type (Thu/Chi)
- `335_Transactions`: Id, TransactionDate, Amount, Description, CategoryId

### Nhóm Thi đấu
- `335_Challenges`: Id, CreatorId, Title, Description, Mode (0: Singles, 1: Doubles, 2: MiniGame), RewardDescription, EntryFee, Status
- `335_Participants`: Id, ChallengeId, MemberId
- `335_Matches`: Id, MatchDate, ChallengeId, Format (0: Singles, 1: Doubles), IsRanked, Winner1Id, Winner2Id, Loser1Id, Loser2Id

### Tiện ích
- `335_News`: Id, Title, Content, PostedDate, Author, IsPublished
- `335_Bookings`: Id, MemberId, StartTime, EndTime, Status

---

## 🎨 UI/UX

- **Framework:** Razor Pages + Bootstrap 5
- **Dashboard:** Hiển thị chỉ số quan trọng, Top 5 cao thủ, Tin tức mới
- **Sàn đấu:** Thiết kế Card nổi bật phần thưởng và Quỹ Mini-game
- **Responsive:** Tương thích trên mọi kích thước màn hình

---

## 🏅 Bonus Features

1. ✅ **Báo cáo tài chính:** Export Excel/PDF lịch sử Thu/Chi (Coming Soon)
2. ✅ **Top Ranking Widget:** Top 5 cao thủ trên Dashboard
3. ✅ **Validate Tuổi:** Cảnh báo nếu tuổi < 10 hoặc > 80: "Cẩn thận chấn thương nhé!"
4. ✅ **Tính quỹ thưởng tự động:** Mini-game hiển thị Pot = Số người × Lệ phí
5. ✅ **Rank Badge động:** Tự động cập nhật PRO/Newbie khi Rank thay đổi

---

## 🚀 Hướng dẫn Chạy

### Yêu cầu
- .NET SDK 10.0+
- SQL Server (hoặc LocalDB)
- Git (để push lên GitHub)

### Cài đặt
```bash
cd PCMSystem
dotnet restore
dotnet ef database update
dotnet run
```

Truy cập: `http://localhost:5203`

---

## 📁 Cấu trúc Project
```
PCMSystem/
├── Models/               # Entity Models (Member, Challenge, Match, etc.)
├── Data/                 # ApplicationDbContext
├── Pages/
│   ├── Members/         # Module 1 - Quản lý Hội viên
│   ├── Treasury/        # Module 2 - Tài chính
│   ├── Challenges/      # Module 3 - Sàn đấu Kèo
│   ├── Matches/         # Module 4 - Trận đấu
│   ├── News/            # Module 5 - Tin tức
│   └── Shared/          # Layout chung
├── Migrations/          # EF Core Migrations
└── wwwroot/             # Static files
```

---

## 📝 Ghi chú phát triển

- **Authentication:** Sử dụng ASP.NET Core Identity (chưa hoàn toàn tích hợp, cần bổ sung)
- **Authorization:** Chỉ Admin ghi nhận trận đấu (cần middleware)
- **Validation:** Đảm bảo 1 người không xuất hiện 2 lần trong 1 trận
- **Tự động hoá:** Rank +0.1/-0.1, Quỹ Mini-game, Đóng Kèo

---

## 🎓 Tác giả
**Ngô Minh Khôi** - MSSV: 335

---

## 📄 License
Dự án này được tạo cho mục đích học tập.

---

**Chúc mừng "Vợt Thủ Phố Núi" - Vui - Khỏe - Có Thưởng! 🎾**
