CREATE DATABASE SEC_51;
USE SEC_51;
CREATE TABLE student (
    StudentID INT PRIMARY KEY,
    StudentName VARCHAR(100),
    Department VARCHAR(50),
    Year INT,
    CGPA DECIMAL(4,2),
    Email VARCHAR(100)
);
INSERT INTO student (StudentID, StudentName, Department, Year, CGPA, Email)
VALUES
(101, 'Rahul', 'CSE', 3, 8.75, 'rahul@gmail.com'),
(102, 'Priya', 'ECE', 3, 9.20, 'priya@gmail.com'),
(103, 'Arjun', 'IT', 2, 8.60, 'arjun@gmail.com'),
(104, 'Sneha', 'CSE', 4, 9.45, 'sneha@gmail.com'),
(105, 'Kiran', 'ECE', 2, 8.90, 'kiran@gmail.com'),
(106, 'Anjali', 'IOT', 3, 9.10, 'anjali@gmail.com'),
(107, 'Vijay', 'CSE', 2, 8.30, 'vijay@gmail.com'),
(108, 'Pooja', 'IT', 4, 9.00, 'pooja@gmail.com');
SELECT * FROM student;
SHOW DATABASES;