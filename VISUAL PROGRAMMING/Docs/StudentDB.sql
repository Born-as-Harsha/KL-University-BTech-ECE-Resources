CREATE DATABASE StudentDB;
USE StudentDB;
CREATE TABLE Student (
    StudentID INT PRIMARY KEY,
    StudentName VARCHAR(100),
    Gender VARCHAR(10),
    DateOfBirth DATE,
    Department VARCHAR(50),
    Email VARCHAR(100),
    Phone VARCHAR(15)
);
SHOW DATABASES;
DESCRIBE Student;
USE StudentDB;
SELECT * FROM Student;