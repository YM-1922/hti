-- ============================================================================
-- Higher Technological Institute - Beni Suef (المعهد التكنولوجي العالي ببني سويف)
-- Migrated & Extended Database Schema for Microsoft SQL Server (T-SQL)
-- Preserves all 31 MySQL entities, constraints, indexes, and 4 views,
-- plus enterprise extensions for all 15 institute dashboards.
-- ============================================================================

IF DB_ID(N'InstituteManagementDB') IS NULL
BEGIN
    CREATE DATABASE [InstituteManagementDB];
END
GO

USE [InstituteManagementDB];
GO

-- ============================================================================
-- 1. INSTITUTE AND ADMINISTRATION
-- ============================================================================

IF OBJECT_ID(N'dbo.Institute', N'U') IS NULL
CREATE TABLE dbo.Institute (
    Institute_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Institute_Name NVARCHAR(200) NOT NULL,
    Institute_Name_En NVARCHAR(200) NULL,
    Address NVARCHAR(250) NULL,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL,
    Website NVARCHAR(200) NULL,
    Logo_Path NVARCHAR(500) NULL,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Updated_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

IF OBJECT_ID(N'dbo.Administration', N'U') IS NULL
CREATE TABLE dbo.Administration (
    Administration_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Administration_Name NVARCHAR(150) NOT NULL,
    Administration_Code NVARCHAR(50) NULL,
    Head_Name NVARCHAR(150) NULL,
    Location NVARCHAR(150) NULL,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Updated_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Administration_Institute FOREIGN KEY (Institute_ID)
        REFERENCES dbo.Institute(Institute_ID) ON DELETE NO ACTION
);
GO

IF OBJECT_ID(N'dbo.Board_Of_Directors', N'U') IS NULL
CREATE TABLE dbo.Board_Of_Directors (
    Board_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Board_Name NVARCHAR(150) NOT NULL,
    Meeting_Date DATE NULL,
    Description NVARCHAR(MAX) NULL,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Board_Administration FOREIGN KEY (Administration_ID)
        REFERENCES dbo.Administration(Administration_ID) ON DELETE NO ACTION
);
GO

IF OBJECT_ID(N'dbo.Financial_Affairs', N'U') IS NULL
CREATE TABLE dbo.Financial_Affairs (
    Financial_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Department_Name NVARCHAR(150) NOT NULL DEFAULT N'Financial Affairs',
    Budget DECIMAL(14,2) NOT NULL DEFAULT 0.00,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL,
    CONSTRAINT FK_Financial_Administration FOREIGN KEY (Administration_ID)
        REFERENCES dbo.Administration(Administration_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_Financial_Budget CHECK (Budget >= 0)
);
GO

IF OBJECT_ID(N'dbo.Alumni_Affairs', N'U') IS NULL
CREATE TABLE dbo.Alumni_Affairs (
    Alumni_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Department_Name NVARCHAR(150) NOT NULL DEFAULT N'Alumni Affairs',
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL,
    CONSTRAINT FK_Alumni_Administration FOREIGN KEY (Administration_ID)
        REFERENCES dbo.Administration(Administration_ID) ON DELETE NO ACTION
);
GO

IF OBJECT_ID(N'dbo.IT_Department', N'U') IS NULL
CREATE TABLE dbo.IT_Department (
    IT_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Department_Name NVARCHAR(150) NOT NULL DEFAULT N'IT Department',
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL,
    CONSTRAINT FK_IT_Administration FOREIGN KEY (Administration_ID)
        REFERENCES dbo.Administration(Administration_ID) ON DELETE NO ACTION
);
GO

IF OBJECT_ID(N'dbo.General_Administration', N'U') IS NULL
CREATE TABLE dbo.General_Administration (
    General_Admin_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Department_Name NVARCHAR(150) NOT NULL DEFAULT N'General Administration',
    Location NVARCHAR(150) NULL,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL,
    CONSTRAINT FK_GeneralAdmin_Administration FOREIGN KEY (Administration_ID)
        REFERENCES dbo.Administration(Administration_ID) ON DELETE NO ACTION
);
GO

-- ============================================================================
-- 2. ACADEMIC DEPARTMENTS, STUDENTS AND STAFF
-- ============================================================================

IF OBJECT_ID(N'dbo.Department', N'U') IS NULL
CREATE TABLE dbo.Department (
    Dept_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Dept_Code NVARCHAR(30) NULL,
    Dept_Name NVARCHAR(150) NOT NULL,
    Dept_Name_En NVARCHAR(150) NULL,
    Description NVARCHAR(MAX) NULL,
    Is_Deleted BIT NOT NULL DEFAULT 0,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Updated_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Department_Institute_Name UNIQUE (Institute_ID, Dept_Name),
    CONSTRAINT FK_Department_Institute FOREIGN KEY (Institute_ID)
        REFERENCES dbo.Institute(Institute_ID) ON DELETE NO ACTION
);
GO

IF OBJECT_ID(N'dbo.Student', N'U') IS NULL
CREATE TABLE dbo.Student (
    Student_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Dept_ID INT NOT NULL,
    Student_Code NVARCHAR(30) NOT NULL,
    National_ID NVARCHAR(14) NULL,
    Name NVARCHAR(150) NOT NULL,
    Birth_Date DATE NULL,
    Gender NVARCHAR(10) NULL,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL,
    Address NVARCHAR(300) NULL,
    Admission_Date DATE NOT NULL,
    Academic_Year TINYINT NULL,
    Study_Stage NVARCHAR(20) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT N'Active',
    Profile_Picture_Path NVARCHAR(500) NULL,
    User_Id NVARCHAR(450) NULL,
    Is_Deleted BIT NOT NULL DEFAULT 0,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Updated_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Student_Code UNIQUE (Student_Code),
    CONSTRAINT FK_Student_Department FOREIGN KEY (Dept_ID)
        REFERENCES dbo.Department(Dept_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_Student_Gender CHECK (Gender IS NULL OR Gender IN (N'Male', N'Female', N'Other')),
    CONSTRAINT CK_Student_Academic_Year CHECK (Academic_Year IS NULL OR (Academic_Year BETWEEN 1 AND 4)),
    CONSTRAINT CK_Student_Study_Stage CHECK (Study_Stage IS NULL OR Study_Stage IN (N'First Stage', N'Second Stage')),
    CONSTRAINT CK_Student_Status CHECK (Status IN (N'Active', N'Graduated', N'Suspended', N'Withdrawn'))
);
GO

CREATE UNIQUE INDEX UX_Student_Email ON dbo.Student(Email) WHERE Email IS NOT NULL;
CREATE UNIQUE INDEX UX_Student_NationalID ON dbo.Student(National_ID) WHERE National_ID IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.Academic_Staff', N'U') IS NULL
CREATE TABLE dbo.Academic_Staff (
    Academic_Staff_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Dept_ID INT NOT NULL,
    Administration_ID INT NULL,
    Name NVARCHAR(150) NOT NULL,
    Email NVARCHAR(120) NULL,
    Phone NVARCHAR(30) NULL,
    Salary DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    Hire_Date DATE NULL,
    Academic_Rank NVARCHAR(100) NULL,
    Specialization NVARCHAR(150) NULL,
    User_Id NVARCHAR(450) NULL,
    Is_Deleted BIT NOT NULL DEFAULT 0,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Updated_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_AcademicStaff_Institute FOREIGN KEY (Institute_ID)
        REFERENCES dbo.Institute(Institute_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_AcademicStaff_Department FOREIGN KEY (Dept_ID)
        REFERENCES dbo.Department(Dept_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_AcademicStaff_Administration FOREIGN KEY (Administration_ID)
        REFERENCES dbo.Administration(Administration_ID) ON DELETE SET NULL,
    CONSTRAINT CK_AcademicStaff_Salary CHECK (Salary >= 0)
);
GO

CREATE UNIQUE INDEX UX_AcademicStaff_Email ON dbo.Academic_Staff(Email) WHERE Email IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.Cleaning_Staff', N'U') IS NULL
CREATE TABLE dbo.Cleaning_Staff (
    Cleaning_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Name NVARCHAR(150) NOT NULL,
    Email NVARCHAR(120) NULL,
    Phone NVARCHAR(30) NULL,
    Salary DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    Hire_Date DATE NULL,
    Employment_Status NVARCHAR(20) NOT NULL DEFAULT N'Active',
    CONSTRAINT FK_CleaningStaff_Institute FOREIGN KEY (Institute_ID)
        REFERENCES dbo.Institute(Institute_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_CleaningStaff_Salary CHECK (Salary >= 0),
    CONSTRAINT CK_CleaningStaff_Status CHECK (Employment_Status IN (N'Active', N'On Leave', N'Resigned'))
);
GO

CREATE UNIQUE INDEX UX_CleaningStaff_Email ON dbo.Cleaning_Staff(Email) WHERE Email IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.Security_Staff', N'U') IS NULL
CREATE TABLE dbo.Security_Staff (
    Security_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Name NVARCHAR(150) NOT NULL,
    Email NVARCHAR(120) NULL,
    Phone NVARCHAR(30) NULL,
    Salary DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    Hire_Date DATE NULL,
    Shift NVARCHAR(50) NULL,
    Assigned_Gate NVARCHAR(100) NULL,
    Employment_Status NVARCHAR(20) NOT NULL DEFAULT N'Active',
    CONSTRAINT FK_SecurityStaff_Institute FOREIGN KEY (Institute_ID)
        REFERENCES dbo.Institute(Institute_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_SecurityStaff_Salary CHECK (Salary >= 0),
    CONSTRAINT CK_SecurityStaff_Status CHECK (Employment_Status IN (N'Active', N'On Leave', N'Resigned'))
);
GO

CREATE UNIQUE INDEX UX_SecurityStaff_Email ON dbo.Security_Staff(Email) WHERE Email IS NOT NULL;
GO

-- ============================================================================
-- 3. ACADEMIC CALENDAR, COURSES AND ENROLLMENT
-- ============================================================================

IF OBJECT_ID(N'dbo.Academic_Terms', N'U') IS NULL
CREATE TABLE dbo.Academic_Terms (
    Term_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Academic_Year_Label NVARCHAR(20) NOT NULL,
    Semester_Name NVARCHAR(20) NOT NULL,
    Start_Date DATE NULL,
    End_Date DATE NULL,
    Is_Current BIT NOT NULL DEFAULT 0,
    CONSTRAINT UQ_AcademicTerms UNIQUE (Institute_ID, Academic_Year_Label, Semester_Name),
    CONSTRAINT FK_AcademicTerms_Institute FOREIGN KEY (Institute_ID)
        REFERENCES dbo.Institute(Institute_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_AcademicTerms_Semester CHECK (Semester_Name IN (N'First', N'Second', N'Summer')),
    CONSTRAINT CK_AcademicTerms_Dates CHECK (Start_Date IS NULL OR End_Date IS NULL OR End_Date >= Start_Date)
);
GO

IF OBJECT_ID(N'dbo.Course', N'U') IS NULL
CREATE TABLE dbo.Course (
    Course_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Dept_ID INT NOT NULL,
    Course_Code NVARCHAR(30) NOT NULL,
    Course_Name NVARCHAR(150) NOT NULL,
    Credits DECIMAL(4,1) NOT NULL DEFAULT 0,
    Academic_Year TINYINT NULL,
    Description NVARCHAR(MAX) NULL,
    Is_Deleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT UQ_Course_Code UNIQUE (Course_Code),
    CONSTRAINT FK_Course_Department FOREIGN KEY (Dept_ID)
        REFERENCES dbo.Department(Dept_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_Course_Credits CHECK (Credits >= 0)
);
GO

IF OBJECT_ID(N'dbo.Room', N'U') IS NULL
CREATE TABLE dbo.Room (
    Room_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Room_Number NVARCHAR(30) NOT NULL,
    Room_Type NVARCHAR(20) NOT NULL DEFAULT N'Classroom',
    Capacity INT NOT NULL DEFAULT 0,
    CONSTRAINT UQ_Room_Number UNIQUE (Institute_ID, Room_Number),
    CONSTRAINT FK_Room_Institute FOREIGN KEY (Institute_ID)
        REFERENCES dbo.Institute(Institute_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_Room_Type CHECK (Room_Type IN (N'Classroom', N'Lab', N'Office', N'Hall', N'Other')),
    CONSTRAINT CK_Room_Capacity CHECK (Capacity >= 0)
);
GO

IF OBJECT_ID(N'dbo.Course_Section', N'U') IS NULL
CREATE TABLE dbo.Course_Section (
    Section_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Course_ID INT NOT NULL,
    Term_ID INT NOT NULL,
    Academic_Staff_ID INT NOT NULL,
    Room_ID INT NULL,
    Section_Number NVARCHAR(20) NOT NULL,
    Start_Date DATE NULL,
    End_Date DATE NULL,
    Duration INT NULL,
    Degree NVARCHAR(50) NULL,
    CONSTRAINT UQ_CourseSection UNIQUE (Course_ID, Term_ID, Section_Number),
    CONSTRAINT FK_Section_Course FOREIGN KEY (Course_ID)
        REFERENCES dbo.Course(Course_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Section_Term FOREIGN KEY (Term_ID)
        REFERENCES dbo.Academic_Terms(Term_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Section_Staff FOREIGN KEY (Academic_Staff_ID)
        REFERENCES dbo.Academic_Staff(Academic_Staff_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Section_Room FOREIGN KEY (Room_ID)
        REFERENCES dbo.Room(Room_ID) ON DELETE SET NULL,
    CONSTRAINT CK_Section_Duration CHECK (Duration IS NULL OR Duration > 0),
    CONSTRAINT CK_Section_Dates CHECK (Start_Date IS NULL OR End_Date IS NULL OR End_Date >= Start_Date)
);
GO

IF OBJECT_ID(N'dbo.Student_Enrollment', N'U') IS NULL
CREATE TABLE dbo.Student_Enrollment (
    Enrollment_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Student_ID INT NOT NULL,
    Section_ID INT NOT NULL,
    Enrollment_Date DATE NOT NULL,
    Enrollment_Status NVARCHAR(20) NOT NULL DEFAULT N'Enrolled',
    CONSTRAINT UQ_StudentEnrollment UNIQUE (Student_ID, Section_ID),
    CONSTRAINT FK_Enrollment_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Enrollment_Section FOREIGN KEY (Section_ID)
        REFERENCES dbo.Course_Section(Section_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_Enrollment_Status CHECK (Enrollment_Status IN (N'Enrolled', N'Completed', N'Dropped'))
);
GO

-- ============================================================================
-- 4. EXAMS, RESULTS AND ATTENDANCE
-- ============================================================================

IF OBJECT_ID(N'dbo.Exam_Committees', N'U') IS NULL
CREATE TABLE dbo.Exam_Committees (
    Committee_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Term_ID INT NOT NULL,
    Committee_Name NVARCHAR(150) NOT NULL,
    Head_Staff_ID INT NULL,
    Location NVARCHAR(150) NULL,
    Notes NVARCHAR(300) NULL,
    CONSTRAINT FK_Committee_Term FOREIGN KEY (Term_ID)
        REFERENCES dbo.Academic_Terms(Term_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Committee_Head FOREIGN KEY (Head_Staff_ID)
        REFERENCES dbo.Academic_Staff(Academic_Staff_ID) ON DELETE SET NULL
);
GO

IF OBJECT_ID(N'dbo.Exam_Results', N'U') IS NULL
CREATE TABLE dbo.Exam_Results (
    Exam_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Section_ID INT NOT NULL,
    Committee_ID INT NULL,
    Exam_Date DATE NOT NULL,
    Max_Mark DECIMAL(6,2) NOT NULL,
    Exam_Type NVARCHAR(20) NOT NULL,
    Is_Published BIT NOT NULL DEFAULT 0,
    Published_At DATETIME2 NULL,
    Published_By_User_Id NVARCHAR(450) NULL,
    CONSTRAINT FK_ExamResults_Section FOREIGN KEY (Section_ID)
        REFERENCES dbo.Course_Section(Section_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_ExamResults_Committee FOREIGN KEY (Committee_ID)
        REFERENCES dbo.Exam_Committees(Committee_ID) ON DELETE SET NULL,
    CONSTRAINT CK_ExamResults_MaxMark CHECK (Max_Mark > 0),
    CONSTRAINT CK_ExamResults_Type CHECK (Exam_Type IN (N'Midterm', N'Practical', N'Final', N'Quiz', N'Other'))
);
GO

IF OBJECT_ID(N'dbo.Student_Results', N'U') IS NULL
CREATE TABLE dbo.Student_Results (
    Result_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Exam_ID INT NOT NULL,
    Student_ID INT NOT NULL,
    Practical_Mark DECIMAL(6,2) NOT NULL DEFAULT 0,
    Theoretical_Mark DECIMAL(6,2) NOT NULL DEFAULT 0,
    Mark DECIMAL(6,2) NOT NULL DEFAULT 0,
    Grade NVARCHAR(10) NULL,
    Result_Status NVARCHAR(20) NOT NULL DEFAULT N'Pending',
    CONSTRAINT UQ_StudentResults UNIQUE (Exam_ID, Student_ID),
    CONSTRAINT FK_StudentResults_Exam FOREIGN KEY (Exam_ID)
        REFERENCES dbo.Exam_Results(Exam_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_StudentResults_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_StudentResults_Mark CHECK (Mark >= 0 AND Practical_Mark >= 0 AND Theoretical_Mark >= 0),
    CONSTRAINT CK_StudentResults_Status CHECK (Result_Status IN (N'Pass', N'Fail', N'Absent', N'Pending'))
);
GO

IF OBJECT_ID(N'dbo.Attendance', N'U') IS NULL
CREATE TABLE dbo.Attendance (
    Attendance_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Enrollment_ID INT NOT NULL,
    Attendance_Date DATE NOT NULL,
    Attendance_Status NVARCHAR(20) NOT NULL,
    Notes NVARCHAR(255) NULL,
    CONSTRAINT UQ_Attendance UNIQUE (Enrollment_ID, Attendance_Date),
    CONSTRAINT FK_Attendance_Enrollment FOREIGN KEY (Enrollment_ID)
        REFERENCES dbo.Student_Enrollment(Enrollment_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_Attendance_Status CHECK (Attendance_Status IN (N'Present', N'Absent', N'Late', N'Excused'))
);
GO

-- ============================================================================
-- 5. STUDENT FINANCIAL AFFAIRS AND DOCUMENTS
-- ============================================================================

IF OBJECT_ID(N'dbo.Student_Fees', N'U') IS NULL
CREATE TABLE dbo.Student_Fees (
    Fee_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Student_ID INT NOT NULL,
    Term_ID INT NULL,
    Fee_Title NVARCHAR(150) NOT NULL,
    Total_Amount DECIMAL(12,2) NOT NULL,
    Paid_Amount DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    Due_Date DATE NULL,
    Fee_Status NVARCHAR(20) NOT NULL DEFAULT N'Pending',
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_StudentFees_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_StudentFees_Term FOREIGN KEY (Term_ID)
        REFERENCES dbo.Academic_Terms(Term_ID) ON DELETE SET NULL,
    CONSTRAINT CK_StudentFees_Amounts CHECK (Total_Amount > 0 AND Paid_Amount >= 0),
    CONSTRAINT CK_StudentFees_Status CHECK (Fee_Status IN (N'Pending', N'Partial', N'Paid', N'Cancelled'))
);
GO

IF OBJECT_ID(N'dbo.Student_Payments', N'U') IS NULL
CREATE TABLE dbo.Student_Payments (
    Payment_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Student_ID INT NOT NULL,
    Financial_ID INT NULL,
    Fee_ID INT NULL,
    Payment_Date DATE NOT NULL,
    Amount DECIMAL(12,2) NOT NULL,
    Payment_Type NVARCHAR(100) NOT NULL,
    Payment_Method NVARCHAR(50) NOT NULL DEFAULT N'Cash',
    Payment_Status NVARCHAR(20) NOT NULL DEFAULT N'Paid',
    Receipt_Number NVARCHAR(50) NULL,
    Notes NVARCHAR(255) NULL,
    Recorded_By_User_Id NVARCHAR(450) NULL,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_StudentPayments_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_StudentPayments_Financial FOREIGN KEY (Financial_ID)
        REFERENCES dbo.Financial_Affairs(Financial_ID) ON DELETE SET NULL,
    CONSTRAINT FK_StudentPayments_Fee FOREIGN KEY (Fee_ID)
        REFERENCES dbo.Student_Fees(Fee_ID) ON DELETE SET NULL,
    CONSTRAINT CK_StudentPayments_Amount CHECK (Amount > 0),
    CONSTRAINT CK_StudentPayments_Status CHECK (Payment_Status IN (N'Paid', N'Pending', N'Refunded'))
);
GO

CREATE UNIQUE INDEX UX_StudentPayments_Receipt ON dbo.Student_Payments(Receipt_Number) WHERE Receipt_Number IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.Student_Documents', N'U') IS NULL
CREATE TABLE dbo.Student_Documents (
    Document_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Student_ID INT NOT NULL,
    Document_Type NVARCHAR(100) NOT NULL,
    File_Name NVARCHAR(250) NULL,
    File_Path NVARCHAR(500) NULL,
    Upload_Date DATE NOT NULL,
    Document_Status NVARCHAR(20) NOT NULL DEFAULT N'Submitted',
    CONSTRAINT FK_StudentDocuments_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_StudentDocuments_Status CHECK (Document_Status IN (N'Submitted', N'Missing', N'Under Review', N'Approved', N'Rejected'))
);
GO

-- ============================================================================
-- 6. LIBRARY AND BORROWING
-- ============================================================================

IF OBJECT_ID(N'dbo.Library', N'U') IS NULL
CREATE TABLE dbo.Library (
    Library_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Library_Name NVARCHAR(150) NOT NULL,
    Location NVARCHAR(150) NULL,
    CONSTRAINT UQ_Library_Name UNIQUE (Institute_ID, Library_Name),
    CONSTRAINT FK_Library_Institute FOREIGN KEY (Institute_ID)
        REFERENCES dbo.Institute(Institute_ID) ON DELETE NO ACTION
);
GO

IF OBJECT_ID(N'dbo.Book', N'U') IS NULL
CREATE TABLE dbo.Book (
    Book_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Library_ID INT NOT NULL,
    ISBN NVARCHAR(30) NULL,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(150) NULL,
    Publisher NVARCHAR(150) NULL,
    Publication_Year SMALLINT NULL,
    Category NVARCHAR(100) NULL,
    Is_Deleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Book_Library FOREIGN KEY (Library_ID)
        REFERENCES dbo.Library(Library_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_Book_Year CHECK (Publication_Year IS NULL OR (Publication_Year BETWEEN 1900 AND 2100))
);
GO

CREATE UNIQUE INDEX UX_Book_ISBN ON dbo.Book(Library_ID, ISBN) WHERE ISBN IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.Book_Copies', N'U') IS NULL
CREATE TABLE dbo.Book_Copies (
    Copy_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Book_ID INT NOT NULL,
    Shelf_Number NVARCHAR(30) NULL,
    Barcode NVARCHAR(50) NULL,
    Copy_Status NVARCHAR(20) NOT NULL DEFAULT N'Available',
    CONSTRAINT FK_BookCopies_Book FOREIGN KEY (Book_ID)
        REFERENCES dbo.Book(Book_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_BookCopies_Status CHECK (Copy_Status IN (N'Available', N'Borrowed', N'Lost', N'Damaged', N'Reserved'))
);
GO

IF OBJECT_ID(N'dbo.Student_Borrowings', N'U') IS NULL
CREATE TABLE dbo.Student_Borrowings (
    Borrow_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Student_ID INT NOT NULL,
    Copy_ID INT NOT NULL,
    Borrow_Date DATE NOT NULL,
    Due_Date DATE NOT NULL,
    Return_Date DATE NULL,
    Borrow_Status NVARCHAR(20) NOT NULL DEFAULT N'Borrowed',
    CONSTRAINT FK_Borrowings_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Borrowings_Copy FOREIGN KEY (Copy_ID)
        REFERENCES dbo.Book_Copies(Copy_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_Borrowings_DueDate CHECK (Due_Date >= Borrow_Date),
    CONSTRAINT CK_Borrowings_ReturnDate CHECK (Return_Date IS NULL OR Return_Date >= Borrow_Date),
    CONSTRAINT CK_Borrowings_Status CHECK (Borrow_Status IN (N'Borrowed', N'Returned', N'Overdue', N'Lost'))
);
GO

-- ============================================================================
-- 7. FACILITIES, LABORATORIES AND EQUIPMENT
-- ============================================================================

IF OBJECT_ID(N'dbo.Laboratory', N'U') IS NULL
CREATE TABLE dbo.Laboratory (
    Lab_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Room_ID INT NOT NULL,
    Dept_ID INT NULL,
    Lab_Name NVARCHAR(150) NOT NULL,
    Lab_Type NVARCHAR(100) NULL,
    CONSTRAINT UQ_Laboratory_Room UNIQUE (Room_ID),
    CONSTRAINT FK_Laboratory_Room FOREIGN KEY (Room_ID)
        REFERENCES dbo.Room(Room_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Laboratory_Department FOREIGN KEY (Dept_ID)
        REFERENCES dbo.Department(Dept_ID) ON DELETE SET NULL
);
GO

IF OBJECT_ID(N'dbo.Equipment', N'U') IS NULL
CREATE TABLE dbo.Equipment (
    Equipment_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Lab_ID INT NOT NULL,
    Equipment_Name NVARCHAR(150) NOT NULL,
    Equipment_Type NVARCHAR(100) NULL,
    Serial_Number NVARCHAR(80) NULL,
    Equipment_Condition NVARCHAR(30) NOT NULL DEFAULT N'Good',
    Purchase_Date DATE NULL,
    Last_Maintenance_Date DATE NULL,
    CONSTRAINT FK_Equipment_Laboratory FOREIGN KEY (Lab_ID)
        REFERENCES dbo.Laboratory(Lab_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_Equipment_Condition CHECK (Equipment_Condition IN (N'New', N'Good', N'Needs Maintenance', N'Damaged'))
);
GO

-- ============================================================================
-- 8. CAFETERIA AND PRODUCTS
-- ============================================================================

IF OBJECT_ID(N'dbo.Cafeteria', N'U') IS NULL
CREATE TABLE dbo.Cafeteria (
    Cafeteria_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Name NVARCHAR(150) NOT NULL,
    Location NVARCHAR(150) NULL,
    Address NVARCHAR(250) NULL,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL,
    CONSTRAINT FK_Cafeteria_Institute FOREIGN KEY (Institute_ID)
        REFERENCES dbo.Institute(Institute_ID) ON DELETE NO ACTION
);
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
CREATE TABLE dbo.Products (
    Product_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Cafeteria_ID INT NOT NULL,
    Product_Name NVARCHAR(150) NOT NULL,
    Category NVARCHAR(80) NULL,
    Price DECIMAL(10,2) NOT NULL,
    Availability_Status NVARCHAR(20) NOT NULL DEFAULT N'Available',
    CONSTRAINT FK_Products_Cafeteria FOREIGN KEY (Cafeteria_ID)
        REFERENCES dbo.Cafeteria(Cafeteria_ID) ON DELETE NO ACTION,
    CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    CONSTRAINT CK_Products_Status CHECK (Availability_Status IN (N'Available', N'Unavailable'))
);
GO

-- ============================================================================
-- 9. TRAINING
-- ============================================================================

IF OBJECT_ID(N'dbo.Training', N'U') IS NULL
CREATE TABLE dbo.Training (
    Training_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Student_ID INT NOT NULL,
    Dept_ID INT NOT NULL,
    Supervisor_ID INT NULL,
    Training_Name NVARCHAR(150) NOT NULL,
    Training_Provider NVARCHAR(150) NULL,
    Start_Date DATE NULL,
    End_Date DATE NULL,
    Training_Status NVARCHAR(20) NOT NULL DEFAULT N'Planned',
    CONSTRAINT FK_Training_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Training_Department FOREIGN KEY (Dept_ID)
        REFERENCES dbo.Department(Dept_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Training_Supervisor FOREIGN KEY (Supervisor_ID)
        REFERENCES dbo.Academic_Staff(Academic_Staff_ID) ON DELETE SET NULL,
    CONSTRAINT CK_Training_Dates CHECK (Start_Date IS NULL OR End_Date IS NULL OR End_Date >= Start_Date),
    CONSTRAINT CK_Training_Status CHECK (Training_Status IN (N'Planned', N'In Progress', N'Completed', N'Cancelled'))
);
GO

-- ============================================================================
-- 10. EXTENDED ENTERPRISE TABLES (ALL 15 DASHBOARDS & GOVERNANCE)
-- ============================================================================

IF OBJECT_ID(N'dbo.Student_Guardians', N'U') IS NULL
CREATE TABLE dbo.Student_Guardians (
    Guardian_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Student_ID INT NOT NULL,
    Full_Name NVARCHAR(150) NOT NULL,
    Relationship NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(30) NOT NULL,
    National_ID NVARCHAR(14) NULL,
    Occupation NVARCHAR(100) NULL,
    Address NVARCHAR(250) NULL,
    CONSTRAINT FK_Guardian_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE CASCADE
);
GO

IF OBJECT_ID(N'dbo.Student_Transfers', N'U') IS NULL
CREATE TABLE dbo.Student_Transfers (
    Transfer_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Student_ID INT NOT NULL,
    From_Dept_ID INT NULL,
    To_Dept_ID INT NULL,
    External_Institute NVARCHAR(200) NULL,
    Transfer_Type NVARCHAR(30) NOT NULL,
    Transfer_Date DATE NOT NULL,
    Reason NVARCHAR(300) NULL,
    Approval_Status NVARCHAR(20) NOT NULL DEFAULT N'Pending',
    CONSTRAINT FK_Transfer_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE NO ACTION
);
GO

IF OBJECT_ID(N'dbo.Student_Disciplinary_Records', N'U') IS NULL
CREATE TABLE dbo.Student_Disciplinary_Records (
    Record_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Student_ID INT NOT NULL,
    Incident_Date DATE NOT NULL,
    Violation_Type NVARCHAR(100) NOT NULL,
    Penalty NVARCHAR(200) NULL,
    Notes NVARCHAR(500) NULL,
    CONSTRAINT FK_Disciplinary_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE NO ACTION
);
GO

IF OBJECT_ID(N'dbo.Timetables', N'U') IS NULL
CREATE TABLE dbo.Timetables (
    Timetable_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Section_ID INT NOT NULL,
    Day_Of_Week NVARCHAR(20) NOT NULL,
    Start_Time TIME NOT NULL,
    End_Time TIME NOT NULL,
    Room_ID INT NULL,
    CONSTRAINT FK_Timetable_Section FOREIGN KEY (Section_ID)
        REFERENCES dbo.Course_Section(Section_ID) ON DELETE CASCADE,
    CONSTRAINT FK_Timetable_Room FOREIGN KEY (Room_ID)
        REFERENCES dbo.Room(Room_ID) ON DELETE SET NULL
);
GO

IF OBJECT_ID(N'dbo.Exam_Schedules', N'U') IS NULL
CREATE TABLE dbo.Exam_Schedules (
    Schedule_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Exam_ID INT NOT NULL,
    Room_ID INT NULL,
    Exam_Date DATE NOT NULL,
    Start_Time TIME NOT NULL,
    End_Time TIME NOT NULL,
    Invigilator_Name NVARCHAR(150) NULL,
    CONSTRAINT FK_ExamSchedule_Exam FOREIGN KEY (Exam_ID)
        REFERENCES dbo.Exam_Results(Exam_ID) ON DELETE CASCADE,
    CONSTRAINT FK_ExamSchedule_Room FOREIGN KEY (Room_ID)
        REFERENCES dbo.Room(Room_ID) ON DELETE SET NULL
);
GO

IF OBJECT_ID(N'dbo.Department_Employees', N'U') IS NULL
CREATE TABLE dbo.Department_Employees (
    Employee_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Full_Name NVARCHAR(150) NOT NULL,
    Job_Title NVARCHAR(120) NOT NULL,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL,
    Hire_Date DATE NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT N'Active',
    User_Id NVARCHAR(450) NULL,
    CONSTRAINT FK_DeptEmployee_Administration FOREIGN KEY (Administration_ID)
        REFERENCES dbo.Administration(Administration_ID) ON DELETE NO ACTION
);
GO

IF OBJECT_ID(N'dbo.Public_Announcements', N'U') IS NULL
CREATE TABLE dbo.Public_Announcements (
    Announcement_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    Category NVARCHAR(80) NOT NULL DEFAULT N'General',
    Target_Audience NVARCHAR(80) NOT NULL DEFAULT N'All',
    Event_Date DATE NULL,
    Partner_Organization NVARCHAR(150) NULL,
    Is_Published BIT NOT NULL DEFAULT 1,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

IF OBJECT_ID(N'dbo.Marketing_Campaigns', N'U') IS NULL
CREATE TABLE dbo.Marketing_Campaigns (
    Campaign_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Campaign_Name NVARCHAR(200) NOT NULL,
    Channel NVARCHAR(100) NOT NULL,
    Budget DECIMAL(12,2) NOT NULL DEFAULT 0,
    Leads_Count INT NOT NULL DEFAULT 0,
    Start_Date DATE NOT NULL,
    End_Date DATE NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT N'Active',
    Notes NVARCHAR(500) NULL
);
GO

IF OBJECT_ID(N'dbo.Youth_Activities', N'U') IS NULL
CREATE TABLE dbo.Youth_Activities (
    Activity_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Activity_Name NVARCHAR(200) NOT NULL,
    Activity_Type NVARCHAR(80) NOT NULL,
    Activity_Date DATE NOT NULL,
    Location NVARCHAR(150) NULL,
    Supervisor_Name NVARCHAR(150) NULL,
    Max_Participants INT NOT NULL DEFAULT 50,
    Status NVARCHAR(30) NOT NULL DEFAULT N'Planned'
);
GO

IF OBJECT_ID(N'dbo.Activity_Registrations', N'U') IS NULL
CREATE TABLE dbo.Activity_Registrations (
    Registration_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Activity_ID INT NOT NULL,
    Student_ID INT NOT NULL,
    Registration_Date DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    Attendance_Status NVARCHAR(30) NOT NULL DEFAULT N'Registered',
    Award_Or_Notes NVARCHAR(200) NULL,
    CONSTRAINT UQ_ActivityReg UNIQUE (Activity_ID, Student_ID),
    CONSTRAINT FK_ActivityReg_Activity FOREIGN KEY (Activity_ID)
        REFERENCES dbo.Youth_Activities(Activity_ID) ON DELETE CASCADE,
    CONSTRAINT FK_ActivityReg_Student FOREIGN KEY (Student_ID)
        REFERENCES dbo.Student(Student_ID) ON DELETE CASCADE
);
GO

IF OBJECT_ID(N'dbo.Security_Incidents', N'U') IS NULL
CREATE TABLE dbo.Security_Incidents (
    Incident_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Security_ID INT NULL,
    Title NVARCHAR(200) NOT NULL,
    Severity NVARCHAR(20) NOT NULL DEFAULT N'Low',
    Location NVARCHAR(150) NULL,
    Incident_Date DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Description NVARCHAR(MAX) NULL,
    Resolution_Status NVARCHAR(30) NOT NULL DEFAULT N'Open',
    CONSTRAINT FK_SecurityIncident_Staff FOREIGN KEY (Security_ID)
        REFERENCES dbo.Security_Staff(Security_ID) ON DELETE SET NULL
);
GO

IF OBJECT_ID(N'dbo.Visitor_Logs', N'U') IS NULL
CREATE TABLE dbo.Visitor_Logs (
    Visitor_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Visitor_Name NVARCHAR(150) NOT NULL,
    National_ID NVARCHAR(20) NULL,
    Phone NVARCHAR(30) NULL,
    Purpose NVARCHAR(200) NOT NULL,
    Visited_Department NVARCHAR(120) NULL,
    Check_In DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Check_Out DATETIME2 NULL,
    Recorded_By_Security_ID INT NULL,
    CONSTRAINT FK_Visitor_Security FOREIGN KEY (Recorded_By_Security_ID)
        REFERENCES dbo.Security_Staff(Security_ID) ON DELETE SET NULL
);
GO

IF OBJECT_ID(N'dbo.Maintenance_Requests', N'U') IS NULL
CREATE TABLE dbo.Maintenance_Requests (
    Request_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Equipment_ID INT NULL,
    Room_ID INT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Priority NVARCHAR(20) NOT NULL DEFAULT N'Medium',
    Status NVARCHAR(30) NOT NULL DEFAULT N'Open',
    Requested_Date DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Resolved_Date DATETIME2 NULL,
    CONSTRAINT FK_Maintenance_Equipment FOREIGN KEY (Equipment_ID)
        REFERENCES dbo.Equipment(Equipment_ID) ON DELETE SET NULL,
    CONSTRAINT FK_Maintenance_Room FOREIGN KEY (Room_ID)
        REFERENCES dbo.Room(Room_ID) ON DELETE SET NULL
);
GO

IF OBJECT_ID(N'dbo.Support_Tickets', N'U') IS NULL
CREATE TABLE dbo.Support_Tickets (
    Ticket_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Ticket_Code NVARCHAR(30) NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Category NVARCHAR(80) NOT NULL,
    Priority NVARCHAR(20) NOT NULL DEFAULT N'Medium',
    Status NVARCHAR(30) NOT NULL DEFAULT N'Open',
    Department_Name NVARCHAR(120) NULL,
    Requester_Name NVARCHAR(150) NULL,
    Description NVARCHAR(MAX) NULL,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Resolved_At DATETIME2 NULL
);
GO

IF OBJECT_ID(N'dbo.IT_Assets', N'U') IS NULL
CREATE TABLE dbo.IT_Assets (
    Asset_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IT_ID INT NULL,
    Asset_Name NVARCHAR(150) NOT NULL,
    Asset_Type NVARCHAR(80) NOT NULL,
    Serial_Number NVARCHAR(80) NULL,
    Assigned_Location NVARCHAR(150) NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT N'Operational',
    Purchase_Date DATE NULL,
    CONSTRAINT FK_ITAsset_Dept FOREIGN KEY (IT_ID)
        REFERENCES dbo.IT_Department(IT_ID) ON DELETE SET NULL
);
GO

IF OBJECT_ID(N'dbo.System_Notifications', N'U') IS NULL
CREATE TABLE dbo.System_Notifications (
    Notification_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    User_Id NVARCHAR(450) NULL,
    Target_Role NVARCHAR(80) NULL,
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(500) NOT NULL,
    Notification_Type NVARCHAR(30) NOT NULL DEFAULT N'Info',
    Is_Read BIT NOT NULL DEFAULT 0,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

IF OBJECT_ID(N'dbo.Audit_Logs', N'U') IS NULL
CREATE TABLE dbo.Audit_Logs (
    Audit_ID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    User_Id NVARCHAR(450) NULL,
    User_Name NVARCHAR(150) NULL,
    Action NVARCHAR(80) NOT NULL,
    Entity_Name NVARCHAR(100) NOT NULL,
    Entity_ID NVARCHAR(80) NULL,
    Details NVARCHAR(MAX) NULL,
    Ip_Address NVARCHAR(50) NULL,
    Created_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

IF OBJECT_ID(N'dbo.System_Settings', N'U') IS NULL
CREATE TABLE dbo.System_Settings (
    Setting_ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Setting_Key NVARCHAR(100) NOT NULL UNIQUE,
    Setting_Value NVARCHAR(MAX) NULL,
    Description NVARCHAR(250) NULL,
    Updated_At DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

-- ============================================================================
-- 11. INDEXES FOR DASHBOARD FILTERS
-- ============================================================================

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_student_dept_status')
    CREATE INDEX idx_student_dept_status ON dbo.Student(Dept_ID, Status);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_student_admission_date')
    CREATE INDEX idx_student_admission_date ON dbo.Student(Admission_Date);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_staff_department')
    CREATE INDEX idx_staff_department ON dbo.Academic_Staff(Dept_ID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_course_department')
    CREATE INDEX idx_course_department ON dbo.Course(Dept_ID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_section_term')
    CREATE INDEX idx_section_term ON dbo.Course_Section(Term_ID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_enrollment_section')
    CREATE INDEX idx_enrollment_section ON dbo.Student_Enrollment(Section_ID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_payment_date_status')
    CREATE INDEX idx_payment_date_status ON dbo.Student_Payments(Payment_Date, Payment_Status);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_borrow_due_status')
    CREATE INDEX idx_borrow_due_status ON dbo.Student_Borrowings(Due_Date, Borrow_Status);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_exam_section_date')
    CREATE INDEX idx_exam_section_date ON dbo.Exam_Results(Section_ID, Exam_Date);
GO

-- ============================================================================
-- 12. RECREATED DASHBOARD VIEWS
-- ============================================================================

CREATE OR ALTER VIEW dbo.vw_Dashboard_Overview AS
SELECT
    (SELECT COUNT(*) FROM dbo.Student WHERE Status = N'Active' AND Is_Deleted = 0) AS Active_Students,
    (SELECT COUNT(*) FROM dbo.Department WHERE Is_Deleted = 0) AS Total_Departments,
    (SELECT COUNT(*) FROM dbo.Academic_Staff WHERE Is_Deleted = 0) AS Total_Academic_Staff,
    (SELECT COUNT(*) FROM dbo.Course WHERE Is_Deleted = 0) AS Total_Courses,
    (SELECT COUNT(*) FROM dbo.Library) AS Total_Libraries,
    (SELECT COUNT(*) FROM dbo.Book_Copies WHERE Copy_Status = N'Available') AS Available_Book_Copies,
    (SELECT COUNT(*) FROM dbo.Laboratory) AS Total_Laboratories,
    (SELECT COUNT(*) FROM dbo.Room) AS Total_Rooms;
GO

CREATE OR ALTER VIEW dbo.vw_Department_Student_Count AS
SELECT
    d.Dept_ID,
    d.Dept_Name,
    COUNT(s.Student_ID) AS Student_Count
FROM dbo.Department d
LEFT JOIN dbo.Student s ON s.Dept_ID = d.Dept_ID AND s.Is_Deleted = 0
WHERE d.Is_Deleted = 0
GROUP BY d.Dept_ID, d.Dept_Name;
GO

CREATE OR ALTER VIEW dbo.vw_Student_Payment_Summary AS
SELECT
    s.Student_ID,
    s.Student_Code,
    s.Name,
    COALESCE(SUM(CASE WHEN p.Payment_Status = N'Paid' THEN p.Amount ELSE 0 END), 0) AS Total_Paid,
    COALESCE(SUM(CASE WHEN p.Payment_Status = N'Pending' THEN p.Amount ELSE 0 END), 0) AS Total_Pending
FROM dbo.Student s
LEFT JOIN dbo.Student_Payments p ON p.Student_ID = s.Student_ID
GROUP BY s.Student_ID, s.Student_Code, s.Name;
GO

CREATE OR ALTER VIEW dbo.vw_Overdue_Book_Borrowings AS
SELECT
    b.Borrow_ID,
    s.Student_Code,
    s.Name AS Student_Name,
    bk.Title AS Book_Title,
    bc.Copy_ID,
    b.Borrow_Date,
    b.Due_Date
FROM dbo.Student_Borrowings b
JOIN dbo.Student s ON s.Student_ID = b.Student_ID
JOIN dbo.Book_Copies bc ON bc.Copy_ID = b.Copy_ID
JOIN dbo.Book bk ON bk.Book_ID = bc.Book_ID
WHERE b.Return_Date IS NULL
  AND b.Due_Date < CAST(GETDATE() AS DATE);
GO

-- ============================================================================
-- 13. STORED PROCEDURES (FINANCIAL TRANSACTIONS & DASHBOARD SUMMARY)
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_RecordStudentPayment
    @Student_ID INT,
    @Fee_ID INT = NULL,
    @Amount DECIMAL(12,2),
    @Payment_Type NVARCHAR(100),
    @Payment_Method NVARCHAR(50),
    @Receipt_Number NVARCHAR(50),
    @Notes NVARCHAR(255) = NULL,
    @Recorded_By_User_Id NVARCHAR(450) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Amount <= 0
    BEGIN
        THROW 50001, N'Payment amount must be greater than zero.', 1;
    END

    BEGIN TRANSACTION;

    INSERT INTO dbo.Student_Payments
        (Student_ID, Fee_ID, Payment_Date, Amount, Payment_Type, Payment_Method, Payment_Status, Receipt_Number, Notes, Recorded_By_User_Id)
    VALUES
        (@Student_ID, @Fee_ID, CAST(GETDATE() AS DATE), @Amount, @Payment_Type, @Payment_Method, N'Paid', @Receipt_Number, @Notes, @Recorded_By_User_Id);

    DECLARE @NewPaymentId INT = SCOPE_IDENTITY();

    IF @Fee_ID IS NOT NULL
    BEGIN
        UPDATE dbo.Student_Fees
        SET Paid_Amount = Paid_Amount + @Amount,
            Fee_Status = CASE
                WHEN Paid_Amount + @Amount >= Total_Amount THEN N'Paid'
                WHEN Paid_Amount + @Amount > 0 THEN N'Partial'
                ELSE N'Pending'
            END
        WHERE Fee_ID = @Fee_ID AND Student_ID = @Student_ID;
    END

    COMMIT TRANSACTION;
    SELECT @NewPaymentId AS Payment_ID;
END
GO
