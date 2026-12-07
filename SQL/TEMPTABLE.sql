-- make table manually 
CREATE TEMPORARY TABLE TempEmployees
(
    EmployeeID INT,
    Name VARCHAR(100)
);

INSERT INTO TempEmployees
VALUES
(1,'Hardik'),
(2,'Rahul');

SELECT *
FROM TempEmployees;	


-- directly take data from another table
CREATE TEMPORARY TABLE HighClaims
AS
SELECT *
FROM ExpenseClaims
WHERE Amount > 50000;

SELECT *
FROM HighClaims;

-- Create a temporary summary table
CREATE TEMPORARY TABLE TempDepartmentClaims AS
SELECT
    U.Department,
    COUNT(*) AS TotalClaims,
    SUM(EC.Amount) AS TotalAmount,
    AVG(EC.Amount) AS AverageAmount
FROM Users U
JOIN ExpenseClaims EC
    ON U.UserID = EC.UserID
GROUP BY U.Department;

-- View the summary
SELECT *
FROM TempDepartmentClaims;

-- Find the department with the highest spending
SELECT *
FROM TempDepartmentClaims
ORDER BY TotalAmount DESC
LIMIT 1;

-- Departments whose average claim exceeds ₹10,000
SELECT Department, AverageAmount
FROM TempDepartmentClaims
WHERE AverageAmount > 10000;

-- Clean up explicitly
DROP TEMPORARY TABLE TempDepartmentClaims;