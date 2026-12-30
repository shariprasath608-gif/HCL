USE [Practice db];
GO

-- Day 2 – SQL Aggregate Functions and GROUP BY

-- 1.Calculate the total salary of all employees
SELECT SUM(Salary) AS TotalSalary
FROM Employees;

-- 2.Find the average salary of each department
SELECT DepartmentId, AVG(Salary) AS AverageSalary
FROM Employees
WHERE DepartmentId IS NOT NULL
GROUP BY DepartmentId
ORDER BY DepartmentId;

-- 3.Count the number of employees in each department

SELECT DepartmentId, COUNT(*) AS TotalEmployees
FROM Employees
WHERE DepartmentId IS NOT NULL
GROUP BY DepartmentId
ORDER BY DepartmentId;

-- 4. Find the maximum and minimum salary in each department

SELECT DepartmentId,
       MAX(Salary) AS MaximumSalary,
       MIN(Salary) AS MinimumSalary
FROM Employees
WHERE DepartmentId IS NOT NULL
GROUP BY DepartmentId
ORDER BY DepartmentId;

-- 5. Find departments having more than two employees

SELECT DepartmentId, COUNT(*) AS TotalEmployees
FROM Employees
WHERE DepartmentId IS NOT NULL
GROUP BY DepartmentId
HAVING COUNT(*) > 2;

-- 6. Find the total salary of each department

SELECT DepartmentId, SUM(Salary) AS TotalSalary
FROM Employees
WHERE DepartmentId IS NOT NULL
GROUP BY DepartmentId
ORDER BY DepartmentId;

-- 7. Find departments whose average salary is greater than ₹45,000

SELECT DepartmentId, AVG(Salary) AS AverageSalary
FROM Employees
WHERE DepartmentId IS NOT NULL
GROUP BY DepartmentId
HAVING AVG(Salary) > 45000
ORDER BY DepartmentId;

-- 8.Find the difference between the maximum and minimum salary in each department

SELECT DepartmentId,
       MAX(Salary) AS MaximumSalary,
       MIN(Salary) AS MinimumSalary,
       MAX(Salary) - MIN(Salary) AS SalaryDifference
FROM Employees
WHERE DepartmentId IS NOT NULL
GROUP BY DepartmentId
ORDER BY DepartmentId;

-- 9. Count employees earning more than ₹40,000 in each department

SELECT DepartmentId, COUNT(*) AS TotalEmployees
FROM Employees
WHERE Salary > 40000
AND DepartmentId IS NOT NULL
GROUP BY DepartmentId
ORDER BY DepartmentId;

-- 10. Find departments whose total salary exceeds ₹1,00,000
SELECT DepartmentId, SUM(Salary) AS TotalSalary
FROM Employees
WHERE DepartmentId IS NOT NULL
GROUP BY DepartmentId
HAVING SUM(Salary) > 100000
ORDER BY DepartmentId;
