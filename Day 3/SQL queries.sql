USE [Practice db];
GO

-- Day 3 – SQL Joins

-- 1. Display employee names with their department names using INNER JOIN

SELECT E.EmployeeId,
       E.EmployeeName,
       D.DepartmentName
FROM Employees E
INNER JOIN Departments D
ON E.DepartmentId = D.DepartmentId;

-- 2. Display all employees, including those without a department

SELECT E.EmployeeId,
       E.EmployeeName,
       D.DepartmentName
FROM Employees E
LEFT JOIN Departments D
ON E.DepartmentId = D.DepartmentId
ORDER BY E.EmployeeId;

-- 3. Display all departments, including those without employees
SELECT D.DepartmentName,
       E.EmployeeId,
       E.EmployeeName
FROM Employees E
RIGHT JOIN Departments D
ON E.DepartmentId = D.DepartmentId
ORDER BY D.DepartmentId, E.EmployeeId;

-- 4. Find employees who have not been assigned a department
SELECT E.EmployeeId,
       E.EmployeeName,
       E.Salary
FROM Employees E
LEFT JOIN Departments D
ON E.DepartmentId = D.DepartmentId
WHERE D.DepartmentId IS NULL;

-- 5. Display each department name and its total salary expenditure
SELECT D.DepartmentId,
       D.DepartmentName,
       COALESCE(SUM(E.Salary), 0) AS TotalSalary
FROM Departments D
LEFT JOIN Employees E
ON D.DepartmentId = E.DepartmentId
GROUP BY D.DepartmentId, D.DepartmentName
ORDER BY D.DepartmentId;
