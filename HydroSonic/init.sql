IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'HydroSonicDB')
    CREATE DATABASE HydroSonicDB;
GO
USE HydroSonicDB;
GO

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) DEFAULT 'User',
    Balance DECIMAL(10,2) DEFAULT 0,
    Status NVARCHAR(20) DEFAULT 'Active',
    CreatedAt DATETIME2 DEFAULT GETDATE()
);

CREATE TABLE Songs (
    Id INT PRIMARY KEY IDENTITY,
    Title NVARCHAR(100) NOT NULL,
    Artist NVARCHAR(100),
    Genre NVARCHAR(50),
    CoverPath NVARCHAR(255) DEFAULT '',
    FilePath NVARCHAR(255) DEFAULT '',
    Duration INT NOT NULL,
    PlayCount INT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);

CREATE TABLE Rooms (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(50) NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Idle',
    CurrentOrderId INT NULL,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);

CREATE TABLE PlayQueue (
    Id INT PRIMARY KEY IDENTITY,
    RoomId INT NOT NULL REFERENCES Rooms(Id),
    SongId INT NOT NULL REFERENCES Songs(Id),
    RequestedByUserId INT NOT NULL REFERENCES Users(Id),
    RequestedAt DATETIME2 DEFAULT GETDATE(),
    Status NVARCHAR(20) DEFAULT 'Pending' CHECK(Status IN ('Pending','Playing','Played','Cancelled')),
    Priority INT DEFAULT 0
);

CREATE TABLE Orders (
    Id INT PRIMARY KEY IDENTITY,
    OrderNo NVARCHAR(20) NOT NULL UNIQUE,
    RoomId INT NOT NULL REFERENCES Rooms(Id),
    Amount DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) DEFAULT 'InProgress' CHECK(Status IN ('InProgress','Completed','Cancelled')),
    CreatedAt DATETIME2 DEFAULT GETDATE()
);

CREATE TABLE UserFavorites (
    UserId INT NOT NULL REFERENCES Users(Id),
    SongId INT NOT NULL REFERENCES Songs(Id),
    PRIMARY KEY(UserId, SongId)
);

INSERT INTO Users (Username, PasswordHash, Role, Status)
VALUES ('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Admin', 'Active');
GO

CREATE TABLE SystemSettings (
    Id INT PRIMARY KEY IDENTITY,
    [Key] NVARCHAR(100) NOT NULL UNIQUE,
    [Value] NVARCHAR(MAX) NOT NULL
);
GO

INSERT INTO SystemSettings ([Key], [Value]) VALUES
('平台名称', '声域友'),
('平台简介', '线上点歌系统'),
('客服电话', '400-123-4567'),
('客服邮箱', 'support@hydrosonic.com'),
('每人最大点歌数', '10'),
('是否允许重复点歌', 'false'),
('队列最大长度', '100'),
('默认房间ID', '1'),
('操作日志保留期限', '90'),
('敏感操作二次验证', 'false');
GO