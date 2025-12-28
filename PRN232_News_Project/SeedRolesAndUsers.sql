USE NewsPortal;
GO

-- Kiểm tra và thêm các roles
-- Tạo biến để lưu ID của các role
DECLARE @AdminRoleId NVARCHAR(450) = NEWID();
DECLARE @ManagerRoleId NVARCHAR(450) = NEWID();
DECLARE @ReaderRoleId NVARCHAR(450) = NEWID();

-- Thêm role Admin nếu chưa tồn tại
IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE NormalizedName = 'ADMIN')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (@AdminRoleId, 'Admin', 'ADMIN', NEWID());
    PRINT 'Đã thêm role Admin';
END
ELSE
BEGIN
    SELECT @AdminRoleId = Id FROM AspNetRoles WHERE NormalizedName = 'ADMIN';
    PRINT 'Role Admin đã tồn tại';
END

-- Thêm role Manager nếu chưa tồn tại
IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE NormalizedName = 'MANAGER')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (@ManagerRoleId, 'Manager', 'MANAGER', NEWID());
    PRINT 'Đã thêm role Manager';
END
ELSE
BEGIN
    SELECT @ManagerRoleId = Id FROM AspNetRoles WHERE NormalizedName = 'MANAGER';
    PRINT 'Role Manager đã tồn tại';
END

-- Thêm role Reader nếu chưa tồn tại
IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE NormalizedName = 'READER')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (@ReaderRoleId, 'Reader', 'READER', NEWID());
    PRINT 'Đã thêm role Reader';
END
ELSE
BEGIN
    SELECT @ReaderRoleId = Id FROM AspNetRoles WHERE NormalizedName = 'READER';
    PRINT 'Role Reader đã tồn tại';
END

-- Tạo tài khoản Admin mặc định
DECLARE @AdminUserId NVARCHAR(450) = NEWID();
DECLARE @AdminUserName NVARCHAR(256) = 'admin@example.com';
DECLARE @AdminPasswordHash NVARCHAR(MAX) = 'AQAAAAIAAYagAAAAEL9VvQGVWKGDSgJpvnSQdTq6Pu9jcFLYnNrOlZ7Vy/TZbOgbJIFGsGv6GjA4wHoZdQ=='; -- Mật khẩu: Admin@123

-- Thêm tài khoản Admin nếu chưa tồn tại
IF NOT EXISTS (SELECT * FROM AspNetUsers WHERE NormalizedUserName = 'ADMIN@EXAMPLE.COM')
BEGIN
    INSERT INTO AspNetUsers (
        Id, 
        UserName, 
        NormalizedUserName, 
        Email, 
        NormalizedEmail, 
        EmailConfirmed, 
        PasswordHash, 
        SecurityStamp, 
        ConcurrencyStamp, 
        PhoneNumber, 
        PhoneNumberConfirmed, 
        TwoFactorEnabled, 
        LockoutEnd, 
        LockoutEnabled, 
        AccessFailedCount
    )
    VALUES (
        @AdminUserId,
        @AdminUserName,
        UPPER(@AdminUserName),
        @AdminUserName,
        UPPER(@AdminUserName),
        1, -- EmailConfirmed
        @AdminPasswordHash,
        NEWID(), -- SecurityStamp
        NEWID(), -- ConcurrencyStamp
        NULL, -- PhoneNumber
        0, -- PhoneNumberConfirmed
        0, -- TwoFactorEnabled
        NULL, -- LockoutEnd
        0, -- LockoutEnabled
        0 -- AccessFailedCount
    );
    PRINT 'Đã thêm tài khoản Admin';
END
ELSE
BEGIN
    SELECT @AdminUserId = Id FROM AspNetUsers WHERE NormalizedUserName = 'ADMIN@EXAMPLE.COM';
    PRINT 'Tài khoản Admin đã tồn tại';
END

-- Gán role Admin cho tài khoản Admin
IF NOT EXISTS (SELECT * FROM AspNetUserRoles WHERE UserId = @AdminUserId AND RoleId = @AdminRoleId)
BEGIN
    INSERT INTO AspNetUserRoles (UserId, RoleId)
    VALUES (@AdminUserId, @AdminRoleId);
    PRINT 'Đã gán role Admin cho tài khoản Admin';
END
ELSE
BEGIN
    PRINT 'Tài khoản Admin đã có role Admin';
END

-- Tạo tài khoản Manager mặc định
DECLARE @ManagerUserId NVARCHAR(450) = NEWID();
DECLARE @ManagerUserName NVARCHAR(256) = 'manager@example.com';
DECLARE @ManagerPasswordHash NVARCHAR(MAX) = 'AQAAAAIAAYagAAAAECyHLrVQJwHcVUkOELGdvLLbZvK9Vt9vRXA7j1YLK+2eXXsRDGQE9Ij5pjOQYMnvxA=='; -- Mật khẩu: Manager@123

-- Thêm tài khoản Manager nếu chưa tồn tại
IF NOT EXISTS (SELECT * FROM AspNetUsers WHERE NormalizedUserName = 'MANAGER@EXAMPLE.COM')
BEGIN
    INSERT INTO AspNetUsers (
        Id, 
        UserName, 
        NormalizedUserName, 
        Email, 
        NormalizedEmail, 
        EmailConfirmed, 
        PasswordHash, 
        SecurityStamp, 
        ConcurrencyStamp, 
        PhoneNumber, 
        PhoneNumberConfirmed, 
        TwoFactorEnabled, 
        LockoutEnd, 
        LockoutEnabled, 
        AccessFailedCount
    )
    VALUES (
        @ManagerUserId,
        @ManagerUserName,
        UPPER(@ManagerUserName),
        @ManagerUserName,
        UPPER(@ManagerUserName),
        1, -- EmailConfirmed
        @ManagerPasswordHash,
        NEWID(), -- SecurityStamp
        NEWID(), -- ConcurrencyStamp
        NULL, -- PhoneNumber
        0, -- PhoneNumberConfirmed
        0, -- TwoFactorEnabled
        NULL, -- LockoutEnd
        0, -- LockoutEnabled
        0 -- AccessFailedCount
    );
    PRINT 'Đã thêm tài khoản Manager';
END
ELSE
BEGIN
    SELECT @ManagerUserId = Id FROM AspNetUsers WHERE NormalizedUserName = 'MANAGER@EXAMPLE.COM';
    PRINT 'Tài khoản Manager đã tồn tại';
END

-- Gán role Manager cho tài khoản Manager
IF NOT EXISTS (SELECT * FROM AspNetUserRoles WHERE UserId = @ManagerUserId AND RoleId = @ManagerRoleId)
BEGIN
    INSERT INTO AspNetUserRoles (UserId, RoleId)
    VALUES (@ManagerUserId, @ManagerRoleId);
    PRINT 'Đã gán role Manager cho tài khoản Manager';
END
ELSE
BEGIN
    PRINT 'Tài khoản Manager đã có role Manager';
END

PRINT 'Đã hoàn thành việc thêm roles và tài khoản mặc định!'; 