CREATE DATABASE CollegeDB;
USE CollegeDB;

CREATE TABLE Student (
    StudentID INT PRIMARY KEY,
    StudentName VARCHAR(100),
    Department VARCHAR(50),
    Semester INT,
    CGPA DECIMAL(4,2)
);

DESC Student;

INSERT INTO Student
VALUES (101, 'Harshavardhan', 'ECE', 3, 10.00);

INSERT INTO Student
VALUES (102, 'Yeshwanthkumar', 'ECE', 3, 9.99);

INSERT INTO Student
VALUES (103, 'Arun', 'CSE', 4, 8.75);

INSERT INTO Student
VALUES (104, 'Kiran', 'EEE', 3, 8.20);

INSERT INTO Student
VALUES (105, 'Anitha', 'CSE', 2, 9.00);

SELECT * FROM Student;

SELECT StudentID, StudentName, Department FROM Student;

SELECT * FROM Student WHERE CGPA > 9.0;

UPDATE Student SET CGPA = 9.00 WHERE StudentID = 101;

UPDATE Student
SET Department = 'CSE',
    CGPA = 9.20
WHERE StudentID = 102;

SELECT * FROM Student;

DELETE FROM Student WHERE StudentID = 105;

ALTER TABLE Student
ADD Email VARCHAR(100);

ALTER TABLE Student
ADD Mobile VARCHAR(20);

ALTER TABLE Student
MODIFY StudentName VARCHAR(150);

ALTER TABLE Student
RENAME COLUMN StudentName TO Name;

ALTER TABLE Student
DROP COLUMN Mobile;

DESC Student;

SELECT * FROM Student WHERE CGPA > (
    SELECT AVG(CGPA)
    FROM Student
);

SELECT * FROM Student WHERE CGPA = (
    SELECT MAX(CGPA)
    FROM Student
);

SELECT * FROM Student WHERE Department = (
    SELECT Department
    FROM Student
    WHERE Name = 'Harshavardhan'
);

SELECT * FROM Student WHERE Department IN (
    SELECT Department
    FROM Student
    GROUP BY Department
    HAVING COUNT(*) > 1
);

