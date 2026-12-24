USE [master]
GO
/****** Object:  Database [ClinicDB]    Script Date: 12/23/2026 11:22:39 PM ******/
CREATE DATABASE [ClinicDB]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'ClinicDB', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\ClinicDB.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'ClinicDB_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\ClinicDB_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [ClinicDB] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [ClinicDB].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [ClinicDB] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [ClinicDB] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [ClinicDB] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [ClinicDB] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [ClinicDB] SET ARITHABORT OFF 
GO
ALTER DATABASE [ClinicDB] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [ClinicDB] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [ClinicDB] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [ClinicDB] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [ClinicDB] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [ClinicDB] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [ClinicDB] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [ClinicDB] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [ClinicDB] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [ClinicDB] SET  ENABLE_BROKER 
GO
ALTER DATABASE [ClinicDB] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [ClinicDB] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [ClinicDB] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [ClinicDB] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [ClinicDB] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [ClinicDB] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [ClinicDB] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [ClinicDB] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [ClinicDB] SET  MULTI_USER 
GO
ALTER DATABASE [ClinicDB] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [ClinicDB] SET DB_CHAINING OFF 
GO
ALTER DATABASE [ClinicDB] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [ClinicDB] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [ClinicDB] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [ClinicDB] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [ClinicDB] SET QUERY_STORE = ON
GO
ALTER DATABASE [ClinicDB] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [ClinicDB]
GO
/****** Object:  Table [dbo].[Appointments]    Script Date: 12/23/2026 11:22:40 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Appointments](
	[AppointmentID] [int] IDENTITY(1,1) NOT NULL,
	[PatientID] [int] NOT NULL,
	[DoctorID] [int] NOT NULL,
	[AppointmentDate] [date] NOT NULL,
	[AppointmentTime] [time](7) NOT NULL,
	[Status] [varchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[AppointmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Billing]    Script Date: 12/23/2026 11:22:40 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Billing](
	[BillID] [int] IDENTITY(1,1) NOT NULL,
	[AppointmentID] [int] NOT NULL,
	[Amount] [decimal](10, 2) NOT NULL,
	[PaymentStatus] [varchar](20) NULL,
	[PaymentDate] [date] NULL,
PRIMARY KEY CLUSTERED 
(
	[BillID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Doctors]    Script Date: 12/23/2026 11:22:40 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Doctors](
	[DoctorID] [int] IDENTITY(1,1) NOT NULL,
	[FullName] [varchar](100) NOT NULL,
	[Specialization] [varchar](100) NULL,
	[Phone] [varchar](20) NULL,
	[Email] [varchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[DoctorID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DoctorSchedule]    Script Date: 12/23/2026 11:22:40 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DoctorSchedule](
	[ScheduleID] [int] IDENTITY(1,1) NOT NULL,
	[DoctorID] [int] NOT NULL,
	[DayOfWeek] [varchar](15) NOT NULL,
	[StartTime] [time](7) NOT NULL,
	[EndTime] [time](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ScheduleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Medicines]    Script Date: 12/23/2026 11:22:40 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Medicines](
	[MedicineID] [int] IDENTITY(1,1) NOT NULL,
	[MedicineName] [varchar](100) NOT NULL,
	[Price] [decimal](10, 2) NOT NULL,
	[Stock] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[MedicineID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Patients]    Script Date: 12/23/2026 11:22:40 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Patients](
	[PatientID] [int] IDENTITY(1,1) NOT NULL,
	[FullName] [varchar](100) NOT NULL,
	[Gender] [varchar](10) NULL,
	[DOB] [date] NULL,
	[Phone] [varchar](20) NULL,
	[Address] [varchar](200) NULL,
PRIMARY KEY CLUSTERED 
(
	[PatientID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Prescriptions]    Script Date: 12/23/2026 11:22:40 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Prescriptions](
	[PrescriptionID] [int] IDENTITY(1,1) NOT NULL,
	[AppointmentID] [int] NOT NULL,
	[MedicineID] [int] NOT NULL,
	[Dosage] [varchar](100) NULL,
	[Duration] [varchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[PrescriptionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 12/23/2026 11:22:40 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[Username] [varchar](50) NOT NULL,
	[Password] [varchar](50) NOT NULL,
	[Role] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Appointments] ON 
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (1, 1, 1, CAST(N'2026-01-10' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (2, 1, 1, CAST(N'2026-02-12' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (3, 1, 1, CAST(N'2026-02-20' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (4, 1, 1, CAST(N'2026-03-05' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (5, 1, 1, CAST(N'2026-04-18' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (6, 1, 1, CAST(N'2026-04-22' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (7, 1, 1, CAST(N'2026-04-25' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (8, 1, 1, CAST(N'2026-05-09' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (9, 1, 1, CAST(N'2026-06-14' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (10, 1, 1, CAST(N'2026-07-03' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (11, 1, 1, CAST(N'2026-08-11' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (12, 1, 1, CAST(N'2026-09-07' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (13, 1, 1, CAST(N'2026-09-21' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (14, 1, 1, CAST(N'2026-10-15' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (15, 1, 1, CAST(N'2026-11-02' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (16, 1, 1, CAST(N'2026-12-10' AS Date), CAST(N'10:00:00' AS Time), N'Completed')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (17, 1, 1, CAST(N'2026-12-19' AS Date), CAST(N'09:00:00' AS Time), N'Pending')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (18, 1, 1, CAST(N'2026-12-19' AS Date), CAST(N'11:30:00' AS Time), N'Pending')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (19, 1, 1, CAST(N'2026-12-19' AS Date), CAST(N'14:00:00' AS Time), N'Pending')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (21, 3, 1, CAST(N'2026-12-22' AS Date), CAST(N'09:00:00' AS Time), N'Pending')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (22, 3, 4, CAST(N'2026-12-23' AS Date), CAST(N'09:00:00' AS Time), N'Pending')
GO
INSERT [dbo].[Appointments] ([AppointmentID], [PatientID], [DoctorID], [AppointmentDate], [AppointmentTime], [Status]) VALUES (23, 3, 4, CAST(N'2026-12-23' AS Date), CAST(N'05:00:00' AS Time), N'Completed')
GO
SET IDENTITY_INSERT [dbo].[Appointments] OFF
GO
SET IDENTITY_INSERT [dbo].[Billing] ON 
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (1, 1, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-01-10' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (2, 2, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-02-12' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (3, 3, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-02-20' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (4, 4, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-03-05' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (5, 5, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-04-18' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (6, 6, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-04-22' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (7, 7, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-04-25' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (8, 8, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-05-09' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (9, 9, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-06-14' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (10, 10, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-07-03' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (11, 11, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-08-11' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (12, 12, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-09-07' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (13, 13, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-09-21' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (14, 14, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-10-15' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (15, 15, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-11-02' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (16, 16, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-12-10' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (17, 17, CAST(1500.00 AS Decimal(10, 2)), N'Unpaid', CAST(N'2026-12-19' AS Date))
GO
INSERT [dbo].[Billing] ([BillID], [AppointmentID], [Amount], [PaymentStatus], [PaymentDate]) VALUES (22, 18, CAST(2000.00 AS Decimal(10, 2)), N'Paid', CAST(N'2026-12-22' AS Date))
GO
SET IDENTITY_INSERT [dbo].[Billing] OFF
GO
SET IDENTITY_INSERT [dbo].[Doctors] ON 
GO
INSERT [dbo].[Doctors] ([DoctorID], [FullName], [Specialization], [Phone], [Email]) VALUES (1, N'Dr. Ayesha Khan', N'Cardiologist', N'03001234567', N'ayesha@clinic.com')
GO
INSERT [dbo].[Doctors] ([DoctorID], [FullName], [Specialization], [Phone], [Email]) VALUES (2, N'Dr. Hussain Ali', N'Dentist', N'03118811222', N'ali@gmail.com')
GO
INSERT [dbo].[Doctors] ([DoctorID], [FullName], [Specialization], [Phone], [Email]) VALUES (4, N'Dr. Anwar Kamal', N'Dermatologist', N'0312345567', N'anwar@gmail.com')
GO
SET IDENTITY_INSERT [dbo].[Doctors] OFF
GO
SET IDENTITY_INSERT [dbo].[DoctorSchedule] ON 
GO
INSERT [dbo].[DoctorSchedule] ([ScheduleID], [DoctorID], [DayOfWeek], [StartTime], [EndTime]) VALUES (1, 1, N'Saturday', CAST(N'09:00:00' AS Time), CAST(N'15:00:00' AS Time))
GO
INSERT [dbo].[DoctorSchedule] ([ScheduleID], [DoctorID], [DayOfWeek], [StartTime], [EndTime]) VALUES (2, 1, N'Monday', CAST(N'09:00:00' AS Time), CAST(N'15:00:00' AS Time))
GO
INSERT [dbo].[DoctorSchedule] ([ScheduleID], [DoctorID], [DayOfWeek], [StartTime], [EndTime]) VALUES (3, 1, N'Tuesday', CAST(N'09:00:00' AS Time), CAST(N'15:00:00' AS Time))
GO
INSERT [dbo].[DoctorSchedule] ([ScheduleID], [DoctorID], [DayOfWeek], [StartTime], [EndTime]) VALUES (4, 1, N'Wednesday', CAST(N'09:00:00' AS Time), CAST(N'15:00:00' AS Time))
GO
INSERT [dbo].[DoctorSchedule] ([ScheduleID], [DoctorID], [DayOfWeek], [StartTime], [EndTime]) VALUES (5, 1, N'Thursday', CAST(N'09:00:00' AS Time), CAST(N'15:00:00' AS Time))
GO
INSERT [dbo].[DoctorSchedule] ([ScheduleID], [DoctorID], [DayOfWeek], [StartTime], [EndTime]) VALUES (6, 1, N'Friday', CAST(N'09:00:00' AS Time), CAST(N'15:00:00' AS Time))
GO
INSERT [dbo].[DoctorSchedule] ([ScheduleID], [DoctorID], [DayOfWeek], [StartTime], [EndTime]) VALUES (7, 1, N'Sunday', CAST(N'09:00:00' AS Time), CAST(N'15:00:00' AS Time))
GO
INSERT [dbo].[DoctorSchedule] ([ScheduleID], [DoctorID], [DayOfWeek], [StartTime], [EndTime]) VALUES (8, 2, N'Wednesday', CAST(N'08:00:00' AS Time), CAST(N'10:00:00' AS Time))
GO
SET IDENTITY_INSERT [dbo].[DoctorSchedule] OFF
GO
SET IDENTITY_INSERT [dbo].[Medicines] ON 
GO
INSERT [dbo].[Medicines] ([MedicineID], [MedicineName], [Price], [Stock]) VALUES (1, N'Panadol', CAST(50.00 AS Decimal(10, 2)), 100)
GO
INSERT [dbo].[Medicines] ([MedicineID], [MedicineName], [Price], [Stock]) VALUES (2, N'Ibuprofen(Brufen)', CAST(60.00 AS Decimal(10, 2)), 10)
GO
INSERT [dbo].[Medicines] ([MedicineID], [MedicineName], [Price], [Stock]) VALUES (3, N'Diclofenac(Voltaren)', CAST(35.00 AS Decimal(10, 2)), 15)
GO
INSERT [dbo].[Medicines] ([MedicineID], [MedicineName], [Price], [Stock]) VALUES (4, N'Naproxen(Naprosyn)', CAST(40.00 AS Decimal(10, 2)), 18)
GO
INSERT [dbo].[Medicines] ([MedicineID], [MedicineName], [Price], [Stock]) VALUES (5, N'Amoxicillin', CAST(100.00 AS Decimal(10, 2)), 25)
GO
INSERT [dbo].[Medicines] ([MedicineID], [MedicineName], [Price], [Stock]) VALUES (6, N'Cefixime', CAST(35.00 AS Decimal(10, 2)), 35)
GO
INSERT [dbo].[Medicines] ([MedicineID], [MedicineName], [Price], [Stock]) VALUES (7, N'ORS', CAST(30.00 AS Decimal(10, 2)), 1000)
GO
INSERT [dbo].[Medicines] ([MedicineID], [MedicineName], [Price], [Stock]) VALUES (8, N'Insulin', CAST(200.00 AS Decimal(10, 2)), 50)
GO
SET IDENTITY_INSERT [dbo].[Medicines] OFF
GO
SET IDENTITY_INSERT [dbo].[Patients] ON 
GO
INSERT [dbo].[Patients] ([PatientID], [FullName], [Gender], [DOB], [Phone], [Address]) VALUES (1, N'Sara Ali', N'Female', CAST(N'2000-05-10' AS Date), N'03111234567', N'Islamabad')
GO
INSERT [dbo].[Patients] ([PatientID], [FullName], [Gender], [DOB], [Phone], [Address]) VALUES (2, N'Sana Ahmed', N'Male', CAST(N'2010-12-22' AS Date), N'03123456797', N'Lahore')
GO
INSERT [dbo].[Patients] ([PatientID], [FullName], [Gender], [DOB], [Phone], [Address]) VALUES (3, N'Furqan Raza', N'Male', CAST(N'2000-12-05' AS Date), N'03124567934', N'Karachi')
GO
SET IDENTITY_INSERT [dbo].[Patients] OFF
GO
SET IDENTITY_INSERT [dbo].[Prescriptions] ON 
GO
INSERT [dbo].[Prescriptions] ([PrescriptionID], [AppointmentID], [MedicineID], [Dosage], [Duration]) VALUES (1, 19, 1, N'1 tablet twice a day', N'5 days')
GO
INSERT [dbo].[Prescriptions] ([PrescriptionID], [AppointmentID], [MedicineID], [Dosage], [Duration]) VALUES (2, 18, 1, N'1 tablet twice a day', N'5 days')
GO
INSERT [dbo].[Prescriptions] ([PrescriptionID], [AppointmentID], [MedicineID], [Dosage], [Duration]) VALUES (3, 17, 1, N'1 tablet twice a day', N'5 days')
GO
SET IDENTITY_INSERT [dbo].[Prescriptions] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 
GO
INSERT [dbo].[Users] ([UserID], [Username], [Password], [Role]) VALUES (1, N'admin', N'1234', N'Admin')
GO
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Users__536C85E4B87F1F6E]    Script Date: 12/23/2026 11:22:40 PM ******/
ALTER TABLE [dbo].[Users] ADD UNIQUE NONCLUSTERED 
(
	[Username] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Appointments] ADD  DEFAULT ('Scheduled') FOR [Status]
GO
ALTER TABLE [dbo].[Billing] ADD  DEFAULT ('Unpaid') FOR [PaymentStatus]
GO
ALTER TABLE [dbo].[Medicines] ADD  DEFAULT ((0)) FOR [Stock]
GO
ALTER TABLE [dbo].[Appointments]  WITH CHECK ADD FOREIGN KEY([DoctorID])
REFERENCES [dbo].[Doctors] ([DoctorID])
GO
ALTER TABLE [dbo].[Appointments]  WITH CHECK ADD FOREIGN KEY([PatientID])
REFERENCES [dbo].[Patients] ([PatientID])
GO
ALTER TABLE [dbo].[Billing]  WITH CHECK ADD FOREIGN KEY([AppointmentID])
REFERENCES [dbo].[Appointments] ([AppointmentID])
GO
ALTER TABLE [dbo].[DoctorSchedule]  WITH CHECK ADD FOREIGN KEY([DoctorID])
REFERENCES [dbo].[Doctors] ([DoctorID])
GO
ALTER TABLE [dbo].[Prescriptions]  WITH CHECK ADD FOREIGN KEY([AppointmentID])
REFERENCES [dbo].[Appointments] ([AppointmentID])
GO
ALTER TABLE [dbo].[Prescriptions]  WITH CHECK ADD FOREIGN KEY([MedicineID])
REFERENCES [dbo].[Medicines] ([MedicineID])
GO
USE [master]
GO
ALTER DATABASE [ClinicDB] SET  READ_WRITE 
GO
