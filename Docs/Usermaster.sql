USE CollegeDB;

CREATE TABLE Usermaster
(
    userid VARCHAR(50) PRIMARY KEY,
    password VARCHAR(255) NOT NULL
);
INSERT INTO Usermaster VALUES('admin', 'admin123');
SELECT * FROM Usermaster;