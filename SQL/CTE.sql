/*
CTE (Common Table Expression) is one of the most useful SQL concepts because it 
lets you create a temporary named result set that exists only for the execution of a single SQL statement.
*/
use expense_db;
-- we can say that it is use instead of using FROM SUBQUERY
WITH HighClaims AS
(
    SELECT *
    FROM ExpenseClaims
    WHERE Amount > 5000
)
SELECT *
FROM HighClaims
WHERE currentStatus='Pending';

WITH RankedClaims AS
(
    SELECT *
    FROM ExpenseClaims
    ORDER BY Amount DESC
    LIMIT 3
)
SELECT *
FROM RankedClaims;


-- Multiple CTE
WITH
PendingClaims AS
(
    SELECT *
    FROM ExpenseClaims
    WHERE Status='Pending'
),
HighClaims AS
(
    SELECT *
    FROM PendingClaims
    WHERE Amount > 5000
)
SELECT *
FROM HighClaims;

-- Recursive CTE - we can say that it is used to show hiearachy
WITH RECURSIVE EmployeeHierarchy AS
(
    -- Step 1: Start from the CEO (no manager)
    SELECT
        UserID,
        Name,
        ManagerID,
        1 AS Level
    FROM Users
    WHERE ManagerID IS NULL

    UNION ALL

    -- Step 2: Find employees managed by the previous level
    SELECT
        u.UserID,
        u.Name,
        u.ManagerID,
        eh.Level + 1
    FROM Users u
    JOIN EmployeeHierarchy eh
        ON u.ManagerID = eh.UserID
)

SELECT *
FROM EmployeeHierarchy;