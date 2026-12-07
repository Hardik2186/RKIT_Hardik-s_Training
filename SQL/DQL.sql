SELECT *
FROM Users;

SELECT
    UserID,
    Name AS EmployeeName,
    Department
FROM Users;

SELECT DISTINCT Department
FROM Users;

SELECT
    ClaimID,
    UserID,
    Amount,
    CurrentStatus
FROM ExpenseClaims
WHERE Amount > 100
  AND (CurrentStatus = 'Approved'
       OR CurrentStatus = 'Submitted')
  AND NOT Amount > 5000;
  
  
  SELECT
    ClaimID,
    Amount,
    CurrentStatus
FROM ExpenseClaims
WHERE Amount BETWEEN 100 AND 1000
  AND CurrentStatus IN ('Submitted', 'Approved', 'Reimbursed')
  AND CategoryID NOT IN (4, 5);
  
SELECT
    ClaimID,
    CurrentStatus,
    Amount
FROM ExpenseClaims
WHERE CurrentStatus LIKE 'Pending %';

SELECT
    UserID,
    Name,
    ManagerID
FROM Users
WHERE ManagerID IS NULL;

SELECT
    ClaimID,
    UserID,
    Amount,
    ExpenseDate
FROM ExpenseClaims
ORDER BY Amount DESC
LIMIT 5;

SELECT
    ClaimID,
    Amount,
    CurrentStatus
FROM ExpenseClaims
ORDER BY ClaimID
LIMIT 5 OFFSET 10;


-- Aggregation function
SELECT
    COUNT(*) AS TotalClaims,
    SUM(Amount) AS TotalExpense,
    AVG(Amount) AS AverageExpense,
    MIN(Amount) AS MinimumExpense,
    MAX(Amount) AS MaximumExpense
FROM ExpenseClaims;

SELECT
    CategoryID,
    COUNT(*) AS TotalClaims,
    SUM(Amount) AS TotalSpent,
    AVG(Amount) AS AverageClaim
FROM ExpenseClaims
GROUP BY CategoryID;


SELECT
    CategoryID,
    COUNT(*) AS ClaimCount,
    SUM(Amount) AS TotalSpent
FROM ExpenseClaims
WHERE CurrentStatus IN ('Approved', 'Reimbursed')
GROUP BY CategoryID
HAVING SUM(Amount) > 500
ORDER BY TotalSpent DESC;

-- IFNULL()

SELECT
    c.CategoryName,
    b.BudgetAmount,
    IFNULL(SUM(ec.Amount), 0) AS ActualSpent
FROM Budgets b
JOIN Categories c
    ON c.CategoryID = b.CategoryID
LEFT JOIN ExpenseClaims ec
    ON ec.CategoryID = b.CategoryID
GROUP BY
    c.CategoryName,
    b.BudgetAmount;
 
-- COALESCE() - it return first not null value of each row from column that i added in brackets and if all the things are null than it print msg that also i give in brackets
SELECT
    Name,
    COALESCE(ManagerID, 0) AS ManagerID
FROM Users;

-- Case handling
SELECT
    ClaimID,
    Amount,
    CASE
        WHEN Amount >= 1000 THEN 'High'
        WHEN Amount >= 500 THEN 'Medium'
        ELSE 'Low'
    END AS ExpenseLevel
FROM ExpenseClaims;


-- IF condition 
SELECT
    ClaimID,
    Amount,
    IF(Amount >= 1000, 'High', 'Normal') AS ExpenseLevel
FROM ExpenseClaims;

-- String functions
SELECT
    Name,
    UPPER(Name) AS UpperName,
    LOWER(Email) AS LowerEmail,
    LENGTH(Name) AS NameLength,
    CONCAT(Name, ' - ', Department) AS EmployeeInfo
FROM Users;


-- Date functions
SELECT
    ClaimID,
    ExpenseDate,
    YEAR(ExpenseDate) AS ExpenseYear,
    MONTH(ExpenseDate) AS ExpenseMonth,
    DAY(ExpenseDate) AS ExpenseDay,
    DATEDIFF(CURDATE(), ExpenseDate) AS DaysAgo
FROM ExpenseClaims;


-- numeric function
SELECT
    ClaimID,
    Amount,
    ROUND(Amount, 0) AS RoundedAmount
FROM ExpenseClaims;

SELECT
    ClaimID,
    Amount,
    ROUND(Amount, 1)
FROM ExpenseClaims;

SELECT
    ClaimID,
    Amount,
    CEIL(Amount) AS CeilingValue
FROM ExpenseClaims;

SELECT
    ClaimID,
    Amount,
    FLOOR(Amount) AS FloorValue
FROM ExpenseClaims;

-- round off without precision
SELECT
    ClaimID,
    Amount,
    TRUNCATE(Amount, 1) AS TruncatedAmount
FROM ExpenseClaims;

SELECT
    ClaimID,
    Amount,
    FORMAT(Amount,2) AS FormattedAmount
FROM ExpenseClaims;

SELECT ABS(-5000) AS Result;
    
SELECT MOD(Amount,1000) AS Remaining
FROM ExpenseClaims;

SELECT POWER(2,5) AS Result;
    
SELECT SQRT(625) AS Result;
    
SELECT
SIGN(-10),
SIGN(0),
SIGN(25);

SELECT RAND();

SELECT GREATEST(1200,8000,6500);

SELECT
ClaimID,
LEAST(Amount,5000) AS LowestValue
FROM ExpenseClaims;






