-- Tạo database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'NewsPortal')
BEGIN
    CREATE DATABASE NewsPortal;
END
GO

USE NewsPortal;
GO

-- Đặt QUOTED_IDENTIFIER thành ON
SET QUOTED_IDENTIFIER ON;
GO

-- Tạo bảng Identity nếu chưa tồn tại
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers')
BEGIN
    -- Tạo các bảng Identity
    CREATE TABLE [AspNetRoles] (
        [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(256) NULL,
        [NormalizedName] NVARCHAR(256) NULL,
        [ConcurrencyStamp] NVARCHAR(MAX) NULL
    );

    CREATE TABLE [AspNetUsers] (
        [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
        [UserName] NVARCHAR(256) NULL,
        [NormalizedUserName] NVARCHAR(256) NULL,
        [Email] NVARCHAR(256) NULL,
        [NormalizedEmail] NVARCHAR(256) NULL,
        [EmailConfirmed] BIT NOT NULL,
        [PasswordHash] NVARCHAR(MAX) NULL,
        [SecurityStamp] NVARCHAR(MAX) NULL,
        [ConcurrencyStamp] NVARCHAR(MAX) NULL,
        [PhoneNumber] NVARCHAR(MAX) NULL,
        [PhoneNumberConfirmed] BIT NOT NULL,
        [TwoFactorEnabled] BIT NOT NULL,
        [LockoutEnd] DATETIMEOFFSET NULL,
        [LockoutEnabled] BIT NOT NULL,
        [AccessFailedCount] INT NOT NULL
    );

    CREATE TABLE [AspNetRoleClaims] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [RoleId] NVARCHAR(450) NOT NULL,
        [ClaimType] NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );

    CREATE TABLE [AspNetUserClaims] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] NVARCHAR(450) NOT NULL,
        [ClaimType] NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );

    -- Sửa lại độ dài của các khóa trong bảng AspNetUserLogins
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] NVARCHAR(128) NOT NULL,
        [ProviderKey] NVARCHAR(128) NOT NULL,
        [ProviderDisplayName] NVARCHAR(MAX) NULL,
        [UserId] NVARCHAR(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );

    CREATE TABLE [AspNetUserRoles] (
        [UserId] NVARCHAR(450) NOT NULL,
        [RoleId] NVARCHAR(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );

    -- Sửa lại độ dài của các khóa trong bảng AspNetUserTokens
    CREATE TABLE [AspNetUserTokens] (
        [UserId] NVARCHAR(450) NOT NULL,
        [LoginProvider] NVARCHAR(128) NOT NULL,
        [Name] NVARCHAR(128) NOT NULL,
        [Value] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );

    -- Tạo Index cho các bảng Identity
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
    CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
    CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
END

-- Tạo các bảng theo yêu cầu
-- 2.1 Category
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Category')
BEGIN
    CREATE TABLE [Category] (
        [CategoryId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name]       NVARCHAR(100)    NOT NULL UNIQUE
    );
END

-- 2.2 Tag
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tag')
BEGIN
    CREATE TABLE [Tag] (
        [TagId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name]  NVARCHAR(100)    NOT NULL UNIQUE
    );
END

-- 2.3 Post
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Post')
BEGIN
    CREATE TABLE [Post] (
        [PostId]      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [AuthorId]    NVARCHAR(450)     NOT NULL,
        [CategoryId]  INT               NOT NULL,
        [Title]       NVARCHAR(200)     NOT NULL,
        [Content]     TEXT              NOT NULL,
        [CreatedAt]   DATETIME          NOT NULL DEFAULT GETDATE(),
        [UpdatedAt]   DATETIME          NULL,
        [IsPublished] BIT               NOT NULL DEFAULT 1,
        CONSTRAINT FK_Post_User     FOREIGN KEY([AuthorId])   REFERENCES [AspNetUsers]([Id])   ON DELETE NO ACTION,
        CONSTRAINT FK_Post_Category FOREIGN KEY([CategoryId]) REFERENCES [Category]([CategoryId])
    );
END

-- 2.4 Comment (Sửa lại để tránh multiple cascade paths)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Comment')
BEGIN
    CREATE TABLE [Comment] (
        [CommentId]       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [PostId]          INT               NOT NULL,
        [AuthorId]        NVARCHAR(450)     NOT NULL,
        [ParentCommentId] INT               NULL,
        [Content]         TEXT              NOT NULL,
        [CreatedAt]       DATETIME          NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Comment_Post   FOREIGN KEY([PostId])          REFERENCES [Post]([PostId])           ON DELETE NO ACTION,
        CONSTRAINT FK_Comment_User   FOREIGN KEY([AuthorId])        REFERENCES [AspNetUsers]([Id])      ON DELETE NO ACTION,
        CONSTRAINT FK_Comment_Parent FOREIGN KEY([ParentCommentId]) REFERENCES [Comment]([CommentId])  ON DELETE NO ACTION
    );
END

-- 2.5 PostLike (Sửa lại để tránh multiple cascade paths)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PostLike')
BEGIN
    CREATE TABLE [PostLike] (
        [LikeId]    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [PostId]    INT               NOT NULL,
        [UserId]    NVARCHAR(450)     NOT NULL,
        [CreatedAt] DATETIME          NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_PostLike_Post FOREIGN KEY([PostId]) REFERENCES [Post]([PostId]) ON DELETE NO ACTION,
        CONSTRAINT FK_PostLike_User FOREIGN KEY([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE NO ACTION,
        CONSTRAINT UQ_PostLike      UNIQUE([PostId],[UserId])
    );
END

-- 2.6 PostTag
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PostTag')
BEGIN
    CREATE TABLE [PostTag] (
        [PostId] INT NOT NULL,
        [TagId]  INT NOT NULL,
        PRIMARY KEY ([PostId],[TagId]),
        CONSTRAINT FK_PT_Post FOREIGN KEY([PostId]) REFERENCES [Post]([PostId]) ON DELETE NO ACTION,
        CONSTRAINT FK_PT_Tag  FOREIGN KEY([TagId])  REFERENCES [Tag]([TagId])  ON DELETE NO ACTION
    );
END

-- 2.7 PostImage
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PostImage')
BEGIN
    CREATE TABLE [PostImage] (
        [PostImageId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [PostId]      INT               NOT NULL,
        [ImageUrl]    NVARCHAR(500)     NOT NULL,
        [IsDefault]   BIT               NOT NULL DEFAULT 0,
        [CreatedAt]   DATETIME          NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_PostImage_Post FOREIGN KEY([PostId]) REFERENCES [Post]([PostId]) ON DELETE NO ACTION
    );
END

PRINT 'Đã tạo xong database NewsPortal và các bảng cần thiết!' 