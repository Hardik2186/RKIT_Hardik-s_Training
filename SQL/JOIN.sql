-- Show which user submitted which claim
SELECT
    u.Name,
    e.ClaimID,
    e.Amount,
    e.CurrentStatus
FROM Users u
INNER JOIN ExpenseClaims e
ON u.UserID = e.UserID;

-- Show Event Name with Expense Amount
SELECT
    ev.EventName,
    u.Name,
    ec.Amount
FROM ExpenseClaims ec
INNER JOIN Events ev
ON ec.EventID = ev.EventID
INNER JOIN Users u
ON ec.UserID = u.UserID;

-- Show all users, even if they haven't submitted any claim
SELECT
    u.Name,
    ec.ClaimID,
    ec.Amount
FROM Users u
LEFT JOIN ExpenseClaims ec
ON u.UserID = ec.UserID;

-- Find users who never submitted a claim
SELECT
    u.UserID,
    u.Name
FROM Users u
LEFT JOIN ExpenseClaims ec
ON u.UserID = ec.UserID
WHERE ec.ClaimID IS NULL;

-- Show every expense claim with user details
SELECT
    u.Name,
    ec.ClaimID,
    ec.Amount
FROM Users u
RIGHT JOIN ExpenseClaims ec
ON u.UserID = ec.UserID;

-- Show all Events, even those without any Expense Claims
SELECT
    ev.EventName,
    ec.ClaimID,
    ec.Amount
FROM ExpenseClaims ec
RIGHT JOIN Events ev
ON ec.EventID = ev.EventID;


-- Cartesian Product	
SELECT
    u.Name,
    c.CategoryName
FROM Users u
CROSS JOIN Categories c;