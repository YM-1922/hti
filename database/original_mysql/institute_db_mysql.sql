-- =========================================================
-- Higher Technological Institute - Beni Suef
-- Comprehensive Institute Management Database
-- DBMS: MySQL 8.0+
-- =========================================================

CREATE DATABASE IF NOT EXISTS institute_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE institute_db;

SET FOREIGN_KEY_CHECKS = 0;

DROP TABLE IF EXISTS Attendance;
DROP TABLE IF EXISTS Student_Results;
DROP TABLE IF EXISTS Exam_Results;
DROP TABLE IF EXISTS Student_Enrollment;
DROP TABLE IF EXISTS Course_Section;
DROP TABLE IF EXISTS Academic_Terms;
DROP TABLE IF EXISTS Training;
DROP TABLE IF EXISTS Student_Documents;
DROP TABLE IF EXISTS Student_Borrowings;
DROP TABLE IF EXISTS Student_Payments;
DROP TABLE IF EXISTS Book_Copies;
DROP TABLE IF EXISTS Book;
DROP TABLE IF EXISTS Equipment;
DROP TABLE IF EXISTS Laboratory;
DROP TABLE IF EXISTS Room;
DROP TABLE IF EXISTS Products;
DROP TABLE IF EXISTS Cafeteria;
DROP TABLE IF EXISTS Cleaning_Staff;
DROP TABLE IF EXISTS Security_Staff;
DROP TABLE IF EXISTS Academic_Staff;
DROP TABLE IF EXISTS Student;
DROP TABLE IF EXISTS Course;
DROP TABLE IF EXISTS Department;
DROP TABLE IF EXISTS Library;
DROP TABLE IF EXISTS General_Administration;
DROP TABLE IF EXISTS IT_Department;
DROP TABLE IF EXISTS Alumni_Affairs;
DROP TABLE IF EXISTS Financial_Affairs;
DROP TABLE IF EXISTS Board_Of_Directors;
DROP TABLE IF EXISTS Administration;
DROP TABLE IF EXISTS Institute;

SET FOREIGN_KEY_CHECKS = 1;

-- =========================================================
-- 1. INSTITUTE AND ADMINISTRATION
-- =========================================================

CREATE TABLE Institute (
    Institute_ID INT AUTO_INCREMENT PRIMARY KEY,
    Institute_Name VARCHAR(200) NOT NULL,
    Address VARCHAR(250),
    Phone VARCHAR(30),
    Email VARCHAR(120),
    Website VARCHAR(200)
) ENGINE=InnoDB;

CREATE TABLE Administration (
    Administration_ID INT AUTO_INCREMENT PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Administration_Name VARCHAR(150) NOT NULL,
    Location VARCHAR(150),
    Phone VARCHAR(30),
    Email VARCHAR(120),
    FOREIGN KEY (Institute_ID) REFERENCES Institute(Institute_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE Board_Of_Directors (
    Board_ID INT AUTO_INCREMENT PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Board_Name VARCHAR(150) NOT NULL,
    Meeting_Date DATE,
    Description TEXT,
    FOREIGN KEY (Administration_ID) REFERENCES Administration(Administration_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE Financial_Affairs (
    Financial_ID INT AUTO_INCREMENT PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Department_Name VARCHAR(150) NOT NULL DEFAULT 'Financial Affairs',
    Budget DECIMAL(14,2) NOT NULL DEFAULT 0.00,
    Phone VARCHAR(30),
    Email VARCHAR(120),
    FOREIGN KEY (Administration_ID) REFERENCES Administration(Administration_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Budget >= 0)
) ENGINE=InnoDB;

CREATE TABLE Alumni_Affairs (
    Alumni_ID INT AUTO_INCREMENT PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Department_Name VARCHAR(150) NOT NULL DEFAULT 'Alumni Affairs',
    Phone VARCHAR(30),
    Email VARCHAR(120),
    FOREIGN KEY (Administration_ID) REFERENCES Administration(Administration_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE IT_Department (
    IT_ID INT AUTO_INCREMENT PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Department_Name VARCHAR(150) NOT NULL DEFAULT 'IT Department',
    Phone VARCHAR(30),
    Email VARCHAR(120),
    FOREIGN KEY (Administration_ID) REFERENCES Administration(Administration_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE General_Administration (
    General_Admin_ID INT AUTO_INCREMENT PRIMARY KEY,
    Administration_ID INT NOT NULL,
    Department_Name VARCHAR(150) NOT NULL DEFAULT 'General Administration',
    Location VARCHAR(150),
    Phone VARCHAR(30),
    Email VARCHAR(120),
    FOREIGN KEY (Administration_ID) REFERENCES Administration(Administration_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- =========================================================
-- 2. ACADEMIC DEPARTMENTS, STUDENTS AND STAFF
-- =========================================================

CREATE TABLE Department (
    Dept_ID INT AUTO_INCREMENT PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Dept_Name VARCHAR(150) NOT NULL,
    Description TEXT,
    UNIQUE (Institute_ID, Dept_Name),
    FOREIGN KEY (Institute_ID) REFERENCES Institute(Institute_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE Student (
    Student_ID INT AUTO_INCREMENT PRIMARY KEY,
    Dept_ID INT NOT NULL,
    Student_Code VARCHAR(30) NOT NULL UNIQUE,
    Name VARCHAR(150) NOT NULL,
    Birth_Date DATE,
    Gender ENUM('Male','Female','Other') ,
    Phone VARCHAR(30),
    Email VARCHAR(120) UNIQUE,
    Admission_Date DATE NOT NULL,
    Academic_Year TINYINT,
    Study_Stage ENUM('First Stage','Second Stage'),
    Status ENUM('Active','Graduated','Suspended','Withdrawn') NOT NULL DEFAULT 'Active',
    FOREIGN KEY (Dept_ID) REFERENCES Department(Dept_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Academic_Year IS NULL OR Academic_Year BETWEEN 1 AND 4)
) ENGINE=InnoDB;

CREATE TABLE Academic_Staff (
    Academic_Staff_ID INT AUTO_INCREMENT PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Dept_ID INT NOT NULL,
    Administration_ID INT NULL,
    Name VARCHAR(150) NOT NULL,
    Email VARCHAR(120) UNIQUE,
    Phone VARCHAR(30),
    Salary DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    Hire_Date DATE,
    Academic_Rank VARCHAR(100),
    Specialization VARCHAR(150),
    FOREIGN KEY (Institute_ID) REFERENCES Institute(Institute_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Dept_ID) REFERENCES Department(Dept_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Administration_ID) REFERENCES Administration(Administration_ID)
        ON UPDATE CASCADE ON DELETE SET NULL,
    CHECK (Salary >= 0)
) ENGINE=InnoDB;

CREATE TABLE Cleaning_Staff (
    Cleaning_ID INT AUTO_INCREMENT PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Name VARCHAR(150) NOT NULL,
    Email VARCHAR(120) UNIQUE,
    Phone VARCHAR(30),
    Salary DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    Hire_Date DATE,
    Employment_Status ENUM('Active','On Leave','Resigned') NOT NULL DEFAULT 'Active',
    FOREIGN KEY (Institute_ID) REFERENCES Institute(Institute_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Salary >= 0)
) ENGINE=InnoDB;

CREATE TABLE Security_Staff (
    Security_ID INT AUTO_INCREMENT PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Name VARCHAR(150) NOT NULL,
    Email VARCHAR(120) UNIQUE,
    Phone VARCHAR(30),
    Salary DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    Hire_Date DATE,
    Employment_Status ENUM('Active','On Leave','Resigned') NOT NULL DEFAULT 'Active',
    FOREIGN KEY (Institute_ID) REFERENCES Institute(Institute_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Salary >= 0)
) ENGINE=InnoDB;

-- =========================================================
-- 3. ACADEMIC CALENDAR, COURSES AND ENROLLMENT
-- =========================================================

CREATE TABLE Academic_Terms (
    Term_ID INT AUTO_INCREMENT PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Academic_Year_Label VARCHAR(20) NOT NULL,
    Semester_Name ENUM('First','Second','Summer') NOT NULL,
    Start_Date DATE,
    End_Date DATE,
    UNIQUE (Institute_ID, Academic_Year_Label, Semester_Name),
    FOREIGN KEY (Institute_ID) REFERENCES Institute(Institute_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Start_Date IS NULL OR End_Date IS NULL OR End_Date >= Start_Date)
) ENGINE=InnoDB;

CREATE TABLE Course (
    Course_ID INT AUTO_INCREMENT PRIMARY KEY,
    Dept_ID INT NOT NULL,
    Course_Code VARCHAR(30) NOT NULL UNIQUE,
    Course_Name VARCHAR(150) NOT NULL,
    Credits DECIMAL(4,1) NOT NULL DEFAULT 0,
    Description TEXT,
    FOREIGN KEY (Dept_ID) REFERENCES Department(Dept_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Credits >= 0)
) ENGINE=InnoDB;

CREATE TABLE Room (
    Room_ID INT AUTO_INCREMENT PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Room_Number VARCHAR(30) NOT NULL,
    Room_Type ENUM('Classroom','Lab','Office','Hall','Other') NOT NULL DEFAULT 'Classroom',
    Capacity INT NOT NULL DEFAULT 0,
    UNIQUE (Institute_ID, Room_Number),
    FOREIGN KEY (Institute_ID) REFERENCES Institute(Institute_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Capacity >= 0)
) ENGINE=InnoDB;

CREATE TABLE Course_Section (
    Section_ID INT AUTO_INCREMENT PRIMARY KEY,
    Course_ID INT NOT NULL,
    Term_ID INT NOT NULL,
    Academic_Staff_ID INT NOT NULL,
    Room_ID INT NULL,
    Section_Number VARCHAR(20) NOT NULL,
    Start_Date DATE,
    End_Date DATE,
    Duration INT,
    Degree VARCHAR(50),
    UNIQUE (Course_ID, Term_ID, Section_Number),
    FOREIGN KEY (Course_ID) REFERENCES Course(Course_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Term_ID) REFERENCES Academic_Terms(Term_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Academic_Staff_ID) REFERENCES Academic_Staff(Academic_Staff_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Room_ID) REFERENCES Room(Room_ID)
        ON UPDATE CASCADE ON DELETE SET NULL,
    CHECK (Duration IS NULL OR Duration > 0),
    CHECK (Start_Date IS NULL OR End_Date IS NULL OR End_Date >= Start_Date)
) ENGINE=InnoDB;

CREATE TABLE Student_Enrollment (
    Enrollment_ID INT AUTO_INCREMENT PRIMARY KEY,
    Student_ID INT NOT NULL,
    Section_ID INT NOT NULL,
    Enrollment_Date DATE NOT NULL,
    Enrollment_Status ENUM('Enrolled','Completed','Dropped') NOT NULL DEFAULT 'Enrolled',
    UNIQUE (Student_ID, Section_ID),
    FOREIGN KEY (Student_ID) REFERENCES Student(Student_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Section_ID) REFERENCES Course_Section(Section_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- =========================================================
-- 4. EXAMS, RESULTS AND ATTENDANCE
-- =========================================================

CREATE TABLE Exam_Results (
    Exam_ID INT AUTO_INCREMENT PRIMARY KEY,
    Section_ID INT NOT NULL,
    Exam_Date DATE NOT NULL,
    Max_Mark DECIMAL(6,2) NOT NULL,
    Exam_Type ENUM('Midterm','Practical','Final','Quiz','Other') NOT NULL,
    FOREIGN KEY (Section_ID) REFERENCES Course_Section(Section_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Max_Mark > 0)
) ENGINE=InnoDB;

CREATE TABLE Student_Results (
    Result_ID INT AUTO_INCREMENT PRIMARY KEY,
    Exam_ID INT NOT NULL,
    Student_ID INT NOT NULL,
    Mark DECIMAL(6,2) NOT NULL,
    Result_Status ENUM('Pass','Fail','Absent','Pending') NOT NULL DEFAULT 'Pending',
    UNIQUE (Exam_ID, Student_ID),
    FOREIGN KEY (Exam_ID) REFERENCES Exam_Results(Exam_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Student_ID) REFERENCES Student(Student_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Mark >= 0)
) ENGINE=InnoDB;

CREATE TABLE Attendance (
    Attendance_ID INT AUTO_INCREMENT PRIMARY KEY,
    Enrollment_ID INT NOT NULL,
    Attendance_Date DATE NOT NULL,
    Attendance_Status ENUM('Present','Absent','Late','Excused') NOT NULL,
    Notes VARCHAR(255),
    UNIQUE (Enrollment_ID, Attendance_Date),
    FOREIGN KEY (Enrollment_ID) REFERENCES Student_Enrollment(Enrollment_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- =========================================================
-- 5. STUDENT FINANCIAL AFFAIRS AND DOCUMENTS
-- =========================================================

CREATE TABLE Student_Payments (
    Payment_ID INT AUTO_INCREMENT PRIMARY KEY,
    Student_ID INT NOT NULL,
    Financial_ID INT NULL,
    Payment_Date DATE NOT NULL,
    Amount DECIMAL(12,2) NOT NULL,
    Payment_Type VARCHAR(100) NOT NULL,
    Payment_Status ENUM('Paid','Pending','Refunded') NOT NULL DEFAULT 'Paid',
    Receipt_Number VARCHAR(50) UNIQUE,
    Notes VARCHAR(255),
    FOREIGN KEY (Student_ID) REFERENCES Student(Student_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Financial_ID) REFERENCES Financial_Affairs(Financial_ID)
        ON UPDATE CASCADE ON DELETE SET NULL,
    CHECK (Amount > 0)
) ENGINE=InnoDB;

CREATE TABLE Student_Documents (
    Document_ID INT AUTO_INCREMENT PRIMARY KEY,
    Student_ID INT NOT NULL,
    Document_Type VARCHAR(100) NOT NULL,
    File_Path VARCHAR(500),
    Upload_Date DATE NOT NULL,
    Document_Status ENUM('Submitted','Missing','Under Review','Approved','Rejected')
        NOT NULL DEFAULT 'Submitted',
    FOREIGN KEY (Student_ID) REFERENCES Student(Student_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- =========================================================
-- 6. LIBRARY AND BORROWING
-- =========================================================

CREATE TABLE Library (
    Library_ID INT AUTO_INCREMENT PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Library_Name VARCHAR(150) NOT NULL,
    Location VARCHAR(150),
    UNIQUE (Institute_ID, Library_Name),
    FOREIGN KEY (Institute_ID) REFERENCES Institute(Institute_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE Book (
    Book_ID INT AUTO_INCREMENT PRIMARY KEY,
    Library_ID INT NOT NULL,
    ISBN VARCHAR(30),
    Title VARCHAR(200) NOT NULL,
    Author VARCHAR(150),
    Publisher VARCHAR(150),
    Publication_Year YEAR,
    UNIQUE (Library_ID, ISBN),
    FOREIGN KEY (Library_ID) REFERENCES Library(Library_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE Book_Copies (
    Copy_ID INT AUTO_INCREMENT PRIMARY KEY,
    Book_ID INT NOT NULL,
    Shelf_Number VARCHAR(30),
    Copy_Status ENUM('Available','Borrowed','Lost','Damaged','Reserved')
        NOT NULL DEFAULT 'Available',
    FOREIGN KEY (Book_ID) REFERENCES Book(Book_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE Student_Borrowings (
    Borrow_ID INT AUTO_INCREMENT PRIMARY KEY,
    Student_ID INT NOT NULL,
    Copy_ID INT NOT NULL,
    Borrow_Date DATE NOT NULL,
    Due_Date DATE NOT NULL,
    Return_Date DATE NULL,
    Borrow_Status ENUM('Borrowed','Returned','Overdue','Lost')
        NOT NULL DEFAULT 'Borrowed',
    FOREIGN KEY (Student_ID) REFERENCES Student(Student_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Copy_ID) REFERENCES Book_Copies(Copy_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Due_Date >= Borrow_Date),
    CHECK (Return_Date IS NULL OR Return_Date >= Borrow_Date)
) ENGINE=InnoDB;

-- =========================================================
-- 7. FACILITIES, LABORATORIES AND EQUIPMENT
-- =========================================================

CREATE TABLE Laboratory (
    Lab_ID INT AUTO_INCREMENT PRIMARY KEY,
    Room_ID INT NOT NULL,
    Lab_Name VARCHAR(150) NOT NULL,
    Lab_Type VARCHAR(100),
    UNIQUE (Room_ID),
    FOREIGN KEY (Room_ID) REFERENCES Room(Room_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE Equipment (
    Equipment_ID INT AUTO_INCREMENT PRIMARY KEY,
    Lab_ID INT NOT NULL,
    Equipment_Name VARCHAR(150) NOT NULL,
    Equipment_Type VARCHAR(100),
    Equipment_Condition ENUM('New','Good','Needs Maintenance','Damaged')
        NOT NULL DEFAULT 'Good',
    Purchase_Date DATE,
    FOREIGN KEY (Lab_ID) REFERENCES Laboratory(Lab_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- =========================================================
-- 8. CAFETERIA AND PRODUCTS
-- =========================================================

CREATE TABLE Cafeteria (
    Cafeteria_ID INT AUTO_INCREMENT PRIMARY KEY,
    Institute_ID INT NOT NULL,
    Name VARCHAR(150) NOT NULL,
    Location VARCHAR(150),
    Address VARCHAR(250),
    Phone VARCHAR(30),
    Email VARCHAR(120),
    FOREIGN KEY (Institute_ID) REFERENCES Institute(Institute_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE Products (
    Product_ID INT AUTO_INCREMENT PRIMARY KEY,
    Cafeteria_ID INT NOT NULL,
    Product_Name VARCHAR(150) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Availability_Status ENUM('Available','Unavailable') NOT NULL DEFAULT 'Available',
    FOREIGN KEY (Cafeteria_ID) REFERENCES Cafeteria(Cafeteria_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CHECK (Price >= 0)
) ENGINE=InnoDB;

-- =========================================================
-- 9. TRAINING
-- =========================================================

CREATE TABLE Training (
    Training_ID INT AUTO_INCREMENT PRIMARY KEY,
    Student_ID INT NOT NULL,
    Dept_ID INT NOT NULL,
    Supervisor_ID INT NULL,
    Training_Name VARCHAR(150) NOT NULL,
    Training_Provider VARCHAR(150),
    Start_Date DATE,
    End_Date DATE,
    Training_Status ENUM('Planned','In Progress','Completed','Cancelled')
        NOT NULL DEFAULT 'Planned',
    FOREIGN KEY (Student_ID) REFERENCES Student(Student_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Dept_ID) REFERENCES Department(Dept_ID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (Supervisor_ID) REFERENCES Academic_Staff(Academic_Staff_ID)
        ON UPDATE CASCADE ON DELETE SET NULL,
    CHECK (Start_Date IS NULL OR End_Date IS NULL OR End_Date >= Start_Date)
) ENGINE=InnoDB;

-- =========================================================
-- 10. INDEXES FOR COMMON DASHBOARD FILTERS
-- =========================================================

CREATE INDEX idx_student_dept_status ON Student(Dept_ID, Status);
CREATE INDEX idx_student_admission_date ON Student(Admission_Date);
CREATE INDEX idx_staff_department ON Academic_Staff(Dept_ID);
CREATE INDEX idx_course_department ON Course(Dept_ID);
CREATE INDEX idx_section_term ON Course_Section(Term_ID);
CREATE INDEX idx_enrollment_section ON Student_Enrollment(Section_ID);
CREATE INDEX idx_payment_date_status ON Student_Payments(Payment_Date, Payment_Status);
CREATE INDEX idx_borrow_due_status ON Student_Borrowings(Due_Date, Borrow_Status);
CREATE INDEX idx_exam_section_date ON Exam_Results(Section_ID, Exam_Date);

-- =========================================================
-- 11. DASHBOARD VIEWS
-- =========================================================

CREATE OR REPLACE VIEW vw_Dashboard_Overview AS
SELECT
    (SELECT COUNT(*) FROM Student WHERE Status = 'Active') AS Active_Students,
    (SELECT COUNT(*) FROM Department) AS Total_Departments,
    (SELECT COUNT(*) FROM Academic_Staff) AS Total_Academic_Staff,
    (SELECT COUNT(*) FROM Course) AS Total_Courses,
    (SELECT COUNT(*) FROM Library) AS Total_Libraries,
    (SELECT COUNT(*) FROM Book_Copies WHERE Copy_Status = 'Available') AS Available_Book_Copies,
    (SELECT COUNT(*) FROM Laboratory) AS Total_Laboratories,
    (SELECT COUNT(*) FROM Room) AS Total_Rooms;

CREATE OR REPLACE VIEW vw_Department_Student_Count AS
SELECT
    d.Dept_ID,
    d.Dept_Name,
    COUNT(s.Student_ID) AS Student_Count
FROM Department d
LEFT JOIN Student s ON s.Dept_ID = d.Dept_ID
GROUP BY d.Dept_ID, d.Dept_Name;

CREATE OR REPLACE VIEW vw_Student_Payment_Summary AS
SELECT
    s.Student_ID,
    s.Student_Code,
    s.Name,
    COALESCE(SUM(CASE WHEN p.Payment_Status = 'Paid' THEN p.Amount ELSE 0 END), 0) AS Total_Paid,
    COALESCE(SUM(CASE WHEN p.Payment_Status = 'Pending' THEN p.Amount ELSE 0 END), 0) AS Total_Pending
FROM Student s
LEFT JOIN Student_Payments p ON p.Student_ID = s.Student_ID
GROUP BY s.Student_ID, s.Student_Code, s.Name;

CREATE OR REPLACE VIEW vw_Overdue_Book_Borrowings AS
SELECT
    b.Borrow_ID,
    s.Student_Code,
    s.Name AS Student_Name,
    bk.Title AS Book_Title,
    bc.Copy_ID,
    b.Borrow_Date,
    b.Due_Date
FROM Student_Borrowings b
JOIN Student s ON s.Student_ID = b.Student_ID
JOIN Book_Copies bc ON bc.Copy_ID = b.Copy_ID
JOIN Book bk ON bk.Book_ID = bc.Book_ID
WHERE b.Return_Date IS NULL
  AND b.Due_Date < CURRENT_DATE();

-- =========================================================
-- 12. INITIAL INSTITUTE RECORD
-- Add departments and other records only after confirming
-- their official names and details with the institute.
-- =========================================================

INSERT INTO Institute (Institute_Name)
SELECT 'المعهد التكنولوجي العالي ببني سويف'
WHERE NOT EXISTS (
    SELECT 1 FROM Institute
    WHERE Institute_Name = 'المعهد التكنولوجي العالي ببني سويف'
);

-- Example dashboard queries:
-- SELECT * FROM vw_Dashboard_Overview;
-- SELECT * FROM vw_Department_Student_Count;
-- SELECT * FROM vw_Student_Payment_Summary;
-- SELECT * FROM vw_Overdue_Book_Borrowings;
