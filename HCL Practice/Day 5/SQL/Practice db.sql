-- 1. Find the Highest-Paid Employees in Each Department
USE [Practice db];

;WITH EmployeeRanking AS
(
    SELECT EmployeeId,
           EmployeeName,
           DepartmentId,
           Salary,
           DENSE_RANK() OVER (
               PARTITION BY DepartmentId
               ORDER BY Salary DESC
           ) AS SalaryRank
    FROM Employees
    WHERE DepartmentId IS NOT NULL
)
SELECT EmployeeId,
       EmployeeName,
       DepartmentId,
       Salary,
       SalaryRank
FROM EmployeeRanking
WHERE SalaryRank = 1
ORDER BY DepartmentId, EmployeeId;
GO

-- 2. Calculate the Running Total of Employee Salaries
USE [Practice db];

SELECT EmployeeId,
       EmployeeName,
       Salary,
       SUM(Salary) OVER (
           ORDER BY EmployeeId
           ROWS BETWEEN UNBOUNDED PRECEDING
           AND CURRENT ROW
       ) AS RunningTotal
FROM Employees
ORDER BY EmployeeId;
GO

-- 3. Rank Employees Based on Their Salaries Using RANK()
SELECT EmployeeId,
       EmployeeName,
       Salary,
       RANK() OVER (
           ORDER BY Salary DESC
       ) AS SalaryRank
FROM Employees
ORDER BY SalaryRank, EmployeeId;
