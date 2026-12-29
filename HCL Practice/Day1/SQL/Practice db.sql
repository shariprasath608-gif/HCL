CREATE DATABASE [Practice db];
GO
USE [Practice db];
GO

-- 1. Find employees earning more than ₹45,000.

 SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary > 45000;


-- 2.Display employees earning between ₹40,000 and ₹60,000

SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary BETWEEN 40000 AND 60000;


-- 3.Find employees whose names start with M

SELECT EmployeeId, EmployeeName
FROM Employees
WHERE EmployeeName LIKE 'M%';

-- 4.Display employees who joined in 2024

SELECT EmployeeId, EmployeeName, JoiningDate
FROM Employees
WHERE YEAR(JoiningDate) = 2024;

-- 5.Find the top three highest-paid employees

SELECT TOP 3 EmployeeId, EmployeeName, Salary
FROM Employees
ORDER BY Salary DESC, EmployeeId ASC;
-- 6.Find employees whose salary is not between ₹35,000 and ₹50,000

SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary NOT BETWEEN 35000 AND 50000;

-- 7.Find employees whose names contain the letter 'a'

SELECT EmployeeId, EmployeeName
FROM Employees
WHERE EmployeeName LIKE '%a%';

-- 8.Find employees who belong to department 1 or department 3

SELECT EmployeeId, EmployeeName, DepartmentId
FROM Employees
WHERE DepartmentId IN (1, 3);

-- 9.Display employees sorted by joining date, newest first

SELECT EmployeeId, EmployeeName, JoiningDate
FROM Employees
ORDER BY JoiningDate DESC;

-- 10.Find the five lowest-paid employees

SELECT TOP 5 EmployeeId, EmployeeName, Salary
FROM Employees
ORDER BY Salary ASC, EmployeeId ASC;
