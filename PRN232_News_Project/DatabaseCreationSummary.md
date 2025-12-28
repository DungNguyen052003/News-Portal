# Tóm tắt việc tạo Database NewsPortal

## Thông tin kết nối
- Server: localhost
- User: sa
- Password: 123
- Database: NewsPortal
- TrustServerCertificate: True

## Các bảng đã tạo
1. **AspNetRoles** - Bảng quản lý vai trò người dùng (Identity)
2. **AspNetUsers** - Bảng quản lý thông tin người dùng (Identity)
3. **AspNetRoleClaims** - Bảng quản lý quyền của vai trò (Identity)
4. **AspNetUserClaims** - Bảng quản lý quyền của người dùng (Identity)
5. **AspNetUserLogins** - Bảng quản lý đăng nhập của người dùng (Identity)
6. **AspNetUserRoles** - Bảng quản lý vai trò của người dùng (Identity)
7. **AspNetUserTokens** - Bảng quản lý token của người dùng (Identity)
8. **Category** - Bảng danh mục bài viết
9. **Tag** - Bảng thẻ bài viết
10. **Post** - Bảng bài viết
11. **Comment** - Bảng bình luận (hỗ trợ reply thông qua ParentCommentId)
12. **PostLike** - Bảng lưu thông tin like bài viết
13. **PostTag** - Bảng quan hệ N-N giữa Post và Tag
14. **PostImage** - Bảng lưu hình ảnh của bài viết

## Lưu ý
- Tất cả các khóa ngoại đã được thiết lập với `ON DELETE NO ACTION` để tránh lỗi multiple cascade paths.
- Các bảng Identity được tạo theo chuẩn của ASP.NET Core Identity.
- Các trường thời gian (CreatedAt, UpdatedAt) được thiết lập mặc định với GETDATE().
- Đã thiết lập các ràng buộc UNIQUE cho các trường cần thiết (ví dụ: Name trong Category và Tag).

## Cách sử dụng
- Các bảng đã được tạo và sẵn sàng để sử dụng với Entity Framework Core.
- Kết nối đến database thông qua connection string trong file appsettings.json.
- Có thể sử dụng ASP.NET Core Identity API để quản lý người dùng và vai trò. 