-- 1. Find Employees Earning More Than the Company Average Salary
USE [Practice db];

SELECT EmployeeId,
       EmployeeName,
       Salary
FROM Employees
WHERE Salary > (
    SELECT AVG(Salary)
    FROM Employees
)
GO

-- 2. Find Employees Earning More Than Their Department's Average Salary
USE [Practice db];

SELECT E.EmployeeId,
       E.EmployeeName,
       E.DepartmentId,
       E.Salary
FROM Employees E
WHERE E.Salary > (
    SELECT AVG(E2.Salary)
    FROM Employees E2
    WHERE E2.DepartmentId = E.DepartmentId
)
ORDER BY E.EmployeeId;
GO

-- 3. Find Employees Receiving the Second-Highest Salary
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary = (
    SELECT MAX(Salary)
    FROM Employees
    WHERE Salary < (
        SELECT MAX(Salary)
        FROM Employees
    )
);
GO

-- 4. Find Employees Receiving the Third-Highest Salary
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary = (
    SELECT MAX(Salary)
    FROM Employees
    WHERE Salary < (
        SELECT MAX(Salary)
        FROM Employees
        WHERE Salary < (
            SELECT MAX(Salary)
            FROM Employees
        )
    )
);
GO

-- 5. Find Departments Without Employees
SELECT D.DepartmentId, D.DepartmentName
FROM Departments D
WHERE NOT EXISTS (
    SELECT 1
    FROM Employees E
    WHERE E.DepartmentId = D.DepartmentId
);
