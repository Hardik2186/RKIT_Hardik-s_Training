-- Scaler subquery
-- Find claims whose amount is greater than the average claim amount.
SELECT *
FROM ExpenseClaims
WHERE Amount >
(
    SELECT AVG(Amount)
    FROM ExpenseClaims
); -- It is also single-row subquery

-- Multi-row subquery
-- Find all claims submitted by users from the IT department.
SELECT *
FROM ExpenseClaims
WHERE UserID IN
(
    SELECT UserID
    FROM Users
    WHERE Department='IT'
);

-- Multi-column Subquery
-- Find claims having the same UserID and CategoryID as claim 1.
SELECT *
FROM ExpenseClaims
WHERE (UserID, CategoryID) =
(
    SELECT UserID, CategoryID
    FROM ExpenseClaims
    WHERE ClaimID = 1
);

-- Nested Subquery (Subquery inside another subquery)
-- Find claims submitted by managers.
SELECT *
FROM ExpenseClaims
WHERE UserID IN
(
    SELECT UserID
    FROM Users
    WHERE RoleID =
    (
        SELECT RoleID
        FROM Roles
        WHERE RoleName='Manager'
    )
);

-- Correlated Subquery - it runs for every row of outer query
-- Find claims whose amount is greater than the average amount of that user's claims.
SELECT *
FROM ExpenseClaims ec
WHERE Amount >
(
    SELECT AVG(e.Amount)
    FROM ExpenseClaims e
    WHERE e.UserID = ec.UserID
);

-- EXISTS
-- Find users who have submitted at least one claim.
SELECT *
FROM Users u
WHERE EXISTS
(
    SELECT *
    FROM ExpenseClaims e
    WHERE e.UserID=u.UserID
);

-- NOT EXISTS
-- Find users who have never submitted a claim.
SELECT *
FROM Users u
WHERE NOT EXISTS
(
    SELECT *
    FROM ExpenseClaims e
    WHERE e.UserID=u.UserID
);

-- ANY
-- Find claims having an amount greater than at least one approved claim.
SELECT *
FROM ExpenseClaims
WHERE Amount > ANY
(
    SELECT Amount
    FROM ExpenseClaims
    WHERE CurrentStatus='Approved'
);

-- ALL
-- Find claims having an amount greater than every rejected claim.
SELECT *
FROM ExpenseClaims
WHERE Amount > ALL
(
    SELECT Amount
    FROM ExpenseClaims
    WHERE CurrentStatus='Rejected'
);

-- Subquery in SELECT
SELECT
    ClaimID,
    Amount,
    (
        SELECT AVG(Amount)
        FROM Users
    ) AS TotalUsers
FROM ExpenseClaims;

-- Subquery in FROM
-- Find the average claim amount for each department.
SELECT
    Department,
    AVG(Amount) AS AverageExpense
FROM
(
    SELECT
        u.Department,
        ec.Amount
    FROM Users u
    JOIN ExpenseClaims ec
    ON u.UserID=ec.UserID
) AS DeptExpense
GROUP BY Department;

-- Subquery in HAVING
-- Find departments whose total expense is greater than the overall average claim amount.
SELECT
    u.Department,
    SUM(ec.Amount) AS TotalExpense
FROM Users u
JOIN ExpenseClaims ec
ON u.UserID=ec.UserID
GROUP BY u.Department
HAVING SUM(ec.Amount) >
(
    SELECT AVG(Amount)
    FROM ExpenseClaims
);

