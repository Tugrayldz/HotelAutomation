USE [master]
GO

CREATE DATABASE [HotelAutomationDB]
GO

USE [HotelAutomationDB]
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [HotelAutomationDB].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [HotelAutomationDB] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET ARITHABORT OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [HotelAutomationDB] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [HotelAutomationDB] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET  ENABLE_BROKER 
GO
ALTER DATABASE [HotelAutomationDB] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [HotelAutomationDB] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET RECOVERY FULL 
GO
ALTER DATABASE [HotelAutomationDB] SET  MULTI_USER 
GO
ALTER DATABASE [HotelAutomationDB] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [HotelAutomationDB] SET DB_CHAINING OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [HotelAutomationDB] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [HotelAutomationDB] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [HotelAutomationDB] SET OPTIMIZED_LOCKING = OFF 
GO
ALTER DATABASE [HotelAutomationDB] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'HotelAutomationDB', N'ON'
GO
ALTER DATABASE [HotelAutomationDB] SET QUERY_STORE = ON
GO
ALTER DATABASE [HotelAutomationDB] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [HotelAutomationDB]
GO
/****** Object:  Table [dbo].[Table_Customer]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Table_Customer](
	[customer_id] [int] IDENTITY(1,1) NOT NULL,
	[customer_name] [nvarchar](50) NOT NULL,
	[customer_surname] [nvarchar](50) NOT NULL,
	[customer_tel] [nvarchar](20) NULL,
	[customer_mail] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[customer_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Table_Reservation]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Table_Reservation](
	[reservation_id] [int] IDENTITY(1,1) NOT NULL,
	[customer_id] [int] NOT NULL,
	[room_id] [int] NOT NULL,
	[check_in] [date] NOT NULL,
	[check_out] [date] NOT NULL,
	[total_price] [decimal](12, 2) NOT NULL,
	[status] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[reservation_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Table_Room]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Table_Room](
	[room_id] [int] IDENTITY(1,1) NOT NULL,
	[room_number] [nvarchar](10) NOT NULL,
	[type_id] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[room_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[room_number] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Table_RoomType]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Table_RoomType](
	[type_id] [int] IDENTITY(1,1) NOT NULL,
	[type_name] [nvarchar](50) NOT NULL,
	[capacity] [int] NOT NULL,
	[daily_price] [decimal](10, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[type_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Table_User]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Table_User](
	[user_id] [int] IDENTITY(1,1) NOT NULL,
	[username] [nvarchar](50) NOT NULL,
	[password_hash] [nvarchar](255) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[user_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[username] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Table_Reservation] ADD  DEFAULT ('Active') FOR [status]
GO
ALTER TABLE [dbo].[Table_Reservation]  WITH CHECK ADD FOREIGN KEY([customer_id])
REFERENCES [dbo].[Table_Customer] ([customer_id])
GO
ALTER TABLE [dbo].[Table_Reservation]  WITH CHECK ADD FOREIGN KEY([room_id])
REFERENCES [dbo].[Table_Room] ([room_id])
GO
ALTER TABLE [dbo].[Table_Room]  WITH CHECK ADD FOREIGN KEY([type_id])
REFERENCES [dbo].[Table_RoomType] ([type_id])
GO
ALTER TABLE [dbo].[Table_Reservation]  WITH CHECK ADD CHECK  (([total_price]>=(0)))
GO
ALTER TABLE [dbo].[Table_Reservation]  WITH CHECK ADD CHECK  (([check_out]>[check_in]))
GO
ALTER TABLE [dbo].[Table_RoomType]  WITH CHECK ADD CHECK  (([capacity]>(0)))
GO
ALTER TABLE [dbo].[Table_RoomType]  WITH CHECK ADD CHECK  (([daily_price]>(0)))
GO
/****** Object:  StoredProcedure [dbo].[sp_login_Table_User]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_login_Table_User]
    @username NVARCHAR(50),
    @password NVARCHAR(255)
AS
BEGIN
    SELECT user_id
    FROM Table_User
    WHERE username = @username
    AND password_hash = CONVERT(NVARCHAR(255),
        HASHBYTES('SHA2_256', @password), 2);
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_delete_Table_Customer]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- MÜŞTERİ SİLME

CREATE PROCEDURE [dbo].[sp_new_delete_Table_Customer]
    @customer_id INT
AS
BEGIN
    DELETE FROM Table_Customer
    WHERE customer_id = @customer_id;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_delete_Table_Reservation]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_new_delete_Table_Reservation]
    @reservation_id INT
AS
BEGIN
    DELETE FROM Table_Reservation
    WHERE reservation_id = @reservation_id;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_delete_Table_Room]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_new_delete_Table_Room]
    @room_id INT
AS
BEGIN
    DELETE FROM Table_Room
    WHERE room_id = @room_id;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_insert_Table_Customer]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- MÜŞTERİ EKLEME

CREATE PROCEDURE [dbo].[sp_new_insert_Table_Customer]
    @customer_name NVARCHAR(50),
    @customer_surname NVARCHAR(50),
    @customer_tel NVARCHAR(20),
    @customer_mail NVARCHAR(100)
AS
BEGIN
    INSERT INTO Table_Customer
    (customer_name, customer_surname,
     customer_tel, customer_mail)
    VALUES
    (@customer_name, @customer_surname,
     @customer_tel, @customer_mail);
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_insert_Table_Reservation]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_new_insert_Table_Reservation]
    @customer_id INT,
    @room_id INT,
    @check_in DATE,
    @check_out DATE
AS
BEGIN
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    IF @check_out <= @check_in
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, N'Çıkış tarihi hatalı!', 1;
    END;

    DECLARE @daily_price DECIMAL(10,2);
    DECLARE @total_price DECIMAL(12,2);

    SELECT @daily_price = t.daily_price
    FROM Table_Room r WITH (UPDLOCK, HOLDLOCK)
    INNER JOIN Table_RoomType t
    ON r.type_id = t.type_id
    WHERE r.room_id = @room_id;

    IF @daily_price IS NULL
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50002, N'Oda bulunamadı!', 1;
    END;

    IF EXISTS
    (
        SELECT 1 FROM Table_Reservation
        WHERE room_id = @room_id
        AND status = 'Active'
        AND check_in < @check_out
        AND check_out > @check_in
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50003, N'Oda bu tarihlerde dolu!', 1;
    END;

    SET @total_price =
        DATEDIFF(DAY, @check_in, @check_out)
        * @daily_price;

    INSERT INTO Table_Reservation
    (customer_id, room_id, check_in,
     check_out, total_price)
    VALUES
    (@customer_id, @room_id, @check_in,
     @check_out, @total_price);

    COMMIT TRANSACTION;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_insert_Table_Room]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_new_insert_Table_Room]
    @room_number NVARCHAR(10),
    @type_id INT
AS
BEGIN
    INSERT INTO Table_Room (room_number, type_id)
    VALUES (@room_number, @type_id);
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_select_Table_Customer]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- MÜŞTERİ LİSTELEME

CREATE PROCEDURE [dbo].[sp_new_select_Table_Customer]
AS
BEGIN
    SELECT * FROM Table_Customer;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_select_Table_Reservation]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_new_select_Table_Reservation]
AS
BEGIN
    SELECT
        r.reservation_id,
        r.customer_id,
        r.room_id,
        c.customer_name,
        c.customer_surname,
        o.room_number,
        r.check_in,
        r.check_out,
        r.total_price,
        r.status
    FROM Table_Reservation r
    INNER JOIN Table_Customer c
        ON r.customer_id = c.customer_id
    INNER JOIN Table_Room o
        ON r.room_id = o.room_id;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_select_Table_Room]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_new_select_Table_Room]
AS
BEGIN
    SELECT
        r.room_id,
        r.room_number,
        t.type_name,
        t.capacity,
        t.daily_price
    FROM Table_Room r
    INNER JOIN Table_RoomType t
    ON r.type_id = t.type_id;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_select_Table_RoomType]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_new_select_Table_RoomType]
AS
BEGIN
    SELECT * FROM Table_RoomType;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_update_Table_Customer]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- MÜŞTERİ GÜNCELLEME

CREATE PROCEDURE [dbo].[sp_new_update_Table_Customer]
    @customer_id INT,
    @customer_name NVARCHAR(50),
    @customer_surname NVARCHAR(50),
    @customer_tel NVARCHAR(20),
    @customer_mail NVARCHAR(100)
AS
BEGIN
    UPDATE Table_Customer
    SET customer_name = @customer_name,
        customer_surname = @customer_surname,
        customer_tel = @customer_tel,
        customer_mail = @customer_mail
    WHERE customer_id = @customer_id;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_update_Table_Reservation]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_new_update_Table_Reservation]
    @reservation_id INT,
    @customer_id INT,
    @room_id INT,
    @check_in DATE,
    @check_out DATE
AS
BEGIN
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    IF @check_out <= @check_in
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, N'Tarih hatalı!', 1;
    END;

    DECLARE @daily_price DECIMAL(10,2);

    SELECT @daily_price = t.daily_price
    FROM Table_Room r WITH (UPDLOCK, HOLDLOCK)
    INNER JOIN Table_RoomType t
    ON r.type_id = t.type_id
    WHERE r.room_id = @room_id;

    IF @daily_price IS NULL
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50002, N'Oda bulunamadı!', 1;
    END;

    IF EXISTS
    (
        SELECT 1 FROM Table_Reservation
        WHERE room_id = @room_id
        AND reservation_id != @reservation_id
        AND status = 'Active'
        AND check_in < @check_out
        AND check_out > @check_in
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50003, N'Oda bu tarihlerde dolu!', 1;
    END;

    UPDATE Table_Reservation
    SET customer_id = @customer_id,
        room_id = @room_id,
        check_in = @check_in,
        check_out = @check_out,
        total_price =
            DATEDIFF(DAY, @check_in, @check_out)
            * @daily_price
    WHERE reservation_id = @reservation_id
    AND status = 'Active';

    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50004, N'Aktif rezervasyon bulunamadı!', 1;
    END;

    COMMIT TRANSACTION;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_new_update_Table_Room]    Script Date: 17.12.2026 20:52:55 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_new_update_Table_Room]
    @room_id INT,
    @room_number NVARCHAR(10),
    @type_id INT
AS
BEGIN
    UPDATE Table_Room
    SET room_number = @room_number,
        type_id = @type_id
    WHERE room_id = @room_id;
END;

GO
USE [master]
GO
ALTER DATABASE [HotelAutomationDB] SET  READ_WRITE 
GO
USE [HotelAutomationDB]
GO

INSERT INTO dbo.Table_RoomType
(type_name, capacity, daily_price)
VALUES
(N'Standard', 2, 1500),
(N'Deluxe', 3, 2500),
(N'Suite', 4, 4000);
GO

INSERT INTO dbo.Table_User
(username, password_hash)
VALUES
(
    N'admin',
    CONVERT(NVARCHAR(255),
        HASHBYTES('SHA2_256', N'123456'), 2)
);
GO
INSERT INTO dbo.Table_Room (room_number, type_id)
SELECT v.room_number, t.type_id
FROM (VALUES
    (N'101', N'Standard'),
    (N'102', N'Standard'),
    (N'103', N'Standard'),
    (N'201', N'Deluxe'),
    (N'202', N'Deluxe'),
    (N'203', N'Deluxe'),
    (N'301', N'Suite'),
    (N'302', N'Suite')
) AS v(room_number, type_name)
INNER JOIN dbo.Table_RoomType t
    ON t.type_name = v.type_name;
GO

USE HotelAutomationDB;
GO

CREATE OR ALTER PROCEDURE sp_new_search_Table_Customer
    @arama NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Table_Customer
    WHERE customer_name LIKE N'%' + @arama + N'%'
       OR customer_surname LIKE N'%' + @arama + N'%'
       OR customer_tel LIKE N'%' + @arama + N'%'
       OR customer_mail LIKE N'%' + @arama + N'%';
END;
GO
USE HotelAutomationDB;
GO

CREATE OR ALTER PROCEDURE sp_new_search_Table_Room
    @arama NVARCHAR(100)
AS
BEGIN
    SELECT
        r.room_id,
        r.room_number,
        rt.type_name,
        rt.capacity,
        rt.daily_price
    FROM Table_Room r
    INNER JOIN Table_RoomType rt
        ON r.type_id = rt.type_id
    WHERE r.room_number LIKE N'%' + @arama + N'%'
       OR rt.type_name LIKE N'%' + @arama + N'%';
END;
GO
USE HotelAutomationDB;
GO

CREATE OR ALTER PROCEDURE sp_new_search_Table_Reservation
    @arama NVARCHAR(100)
AS
BEGIN
    SELECT
        r.reservation_id,
        r.customer_id,
        r.room_id,
        c.customer_name,
        c.customer_surname,
        o.room_number,
        r.check_in,
        r.check_out,
        r.total_price,
        r.status
    FROM Table_Reservation r
    INNER JOIN Table_Customer c
        ON r.customer_id = c.customer_id
    INNER JOIN Table_Room o
        ON r.room_id = o.room_id
    WHERE c.customer_name LIKE N'%' + @arama + N'%'
       OR c.customer_surname LIKE N'%' + @arama + N'%'
       OR o.room_number LIKE N'%' + @arama + N'%'
       OR r.status LIKE N'%' + @arama + N'%';
END;
GO
USE HotelAutomationDB;
GO

ALTER PROCEDURE sp_new_update_Table_Reservation
    @reservation_id INT,
    @customer_id INT,
    @room_id INT,
    @check_in DATE,
    @check_out DATE,
    @status NVARCHAR(20) = 'Active'
AS
BEGIN
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    IF @status IS NULL OR
       @status NOT IN ('Active', 'Cancelled', 'Completed')
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50005, N'Geçersiz rezervasyon durumu!', 1;
    END;

    IF @check_out <= @check_in
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, N'Tarih hatalı!', 1;
    END;

    DECLARE @daily_price DECIMAL(10,2);

    SELECT @daily_price = t.daily_price
    FROM Table_Room r WITH (UPDLOCK, HOLDLOCK)
    INNER JOIN Table_RoomType t
        ON r.type_id = t.type_id
    WHERE r.room_id = @room_id;

    IF @daily_price IS NULL
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50002, N'Oda bulunamadı!', 1;
    END;

    IF @status = 'Active' AND EXISTS
    (
        SELECT 1 FROM Table_Reservation
        WHERE room_id = @room_id
        AND reservation_id != @reservation_id
        AND status = 'Active'
        AND check_in < @check_out
        AND check_out > @check_in
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50003, N'Oda bu tarihlerde dolu!', 1;
    END;

    UPDATE Table_Reservation
    SET customer_id = @customer_id,
        room_id = @room_id,
        check_in = @check_in,
        check_out = @check_out,
        total_price =
            DATEDIFF(DAY, @check_in, @check_out)
            * @daily_price,
        status = @status
    WHERE reservation_id = @reservation_id;

    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50004, N'Rezervasyon bulunamadı!', 1;
    END;

    COMMIT TRANSACTION;
END;
GO
USE HotelAutomationDB;
GO

CREATE OR ALTER PROCEDURE sp_new_available_Table_Room
    @check_in DATE,
    @check_out DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF @check_out <= @check_in
    BEGIN
        THROW 50001, N'Tarih hatalı!', 1;
    END;

    SELECT
        r.room_id,
        r.room_number,
        t.type_name,
        t.capacity,
        t.daily_price
    FROM Table_Room r
    INNER JOIN Table_RoomType t
        ON r.type_id = t.type_id
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM Table_Reservation res
        WHERE res.room_id = r.room_id
        AND res.status = 'Active'
        AND res.check_in < @check_out
        AND res.check_out > @check_in
    )
    ORDER BY r.room_number;
END;
GO
USE HotelAutomationDB;
GO

-- INDEX OLUSTURMA

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Customer_Name'
    AND object_id = OBJECT_ID('dbo.Table_Customer')
)
CREATE NONCLUSTERED INDEX IX_Customer_Name
ON dbo.Table_Customer(customer_name, customer_surname);
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Room_Number'
    AND object_id = OBJECT_ID('dbo.Table_Room')
)
CREATE NONCLUSTERED INDEX IX_Room_Number
ON dbo.Table_Room(room_number);
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Reservation_Room_Date'
    AND object_id = OBJECT_ID('dbo.Table_Reservation')
)
CREATE NONCLUSTERED INDEX IX_Reservation_Room_Date
ON dbo.Table_Reservation(room_id, status, check_in, check_out);
GO


-- CUSTOMER AFTER TRIGGER

CREATE OR ALTER TRIGGER trg_Customer_Operations
ON dbo.Table_Customer
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted)
       AND EXISTS (SELECT 1 FROM deleted)
        PRINT N'Müşteri güncellendi.';
    ELSE IF EXISTS (SELECT 1 FROM inserted)
        PRINT N'Müşteri eklendi.';
    ELSE IF EXISTS (SELECT 1 FROM deleted)
        PRINT N'Müşteri silindi.';
END;
GO


-- ROOM AFTER TRIGGER

CREATE OR ALTER TRIGGER trg_Room_Operations
ON dbo.Table_Room
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted)
       AND EXISTS (SELECT 1 FROM deleted)
        PRINT N'Oda güncellendi.';
    ELSE IF EXISTS (SELECT 1 FROM inserted)
        PRINT N'Oda eklendi.';
    ELSE IF EXISTS (SELECT 1 FROM deleted)
        PRINT N'Oda silindi.';
END;
GO


-- RESERVATION AFTER TRIGGER

CREATE OR ALTER TRIGGER trg_Reservation_Operations
ON dbo.Table_Reservation
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted)
       AND EXISTS (SELECT 1 FROM deleted)
        PRINT N'Rezervasyon güncellendi.';
    ELSE IF EXISTS (SELECT 1 FROM inserted)
        PRINT N'Rezervasyon eklendi.';
    ELSE IF EXISTS (SELECT 1 FROM deleted)
        PRINT N'Rezervasyon silindi.';
END;
GO


-- CUSTOMER INSTEAD OF DELETE TRIGGER

CREATE OR ALTER TRIGGER trg_Customer_InsteadOfDelete
ON dbo.Table_Customer
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM deleted d
        INNER JOIN dbo.Table_Reservation r
            ON d.customer_id = r.customer_id
    )
    BEGIN
        THROW 50010, N'Rezervasyonu bulunan müşteri silinemez!', 1;
    END;

    DELETE FROM dbo.Table_Customer
    WHERE customer_id IN
    (
        SELECT customer_id FROM deleted
    );
END;
GO