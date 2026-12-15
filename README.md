# Day 8 - ASP.NET Core Identity: Authentication & Authorization (Phạm Văn Huy)

Bài thực hành Buổi 8 (`WebApplication2`):
- Cấu hình **ASP.NET Core Identity** với `IdentityDbContext` (`WebApplication2Context`) và SQL Server LocalDB.
- Chạy Migration `AddIdentity` tạo các bảng `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `Genre`, `Movie`.
- Seed sẵn 2 Role (`Admin`, `User`), tài khoản Admin (`admin@example.com` / `Admin@123`), cùng dữ liệu mẫu `Genre` và `Movie`.
- Xây dựng `AccountController` và các Views (`Login`, `Register`, `AccessDenied`) hỗ trợ đăng ký, đăng nhập, đăng xuất.
- Phân quyền bằng `[Authorize]` và `[Authorize(Roles = "Admin")]` trên `MovieController` và `GenreController`.
- Ẩn/hiện giao diện navbar và nút Thêm/Sửa/Xóa theo trạng thái đăng nhập và quyền `Admin`.
