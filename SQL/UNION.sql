-- List all departments and category names in one result
SELECT Department AS Name
FROM Users

UNION

SELECT CategoryName
FROM Categories;

-- List users involved in IT or Finance
SELECT Name, Department
FROM Users
WHERE Department = 'IT'

UNION

SELECT Name, Department
FROM Users
WHERE Department = 'Finance';

-- Combines results from two queries and keeps duplicate rows.
SELECT Department
FROM Users

UNION ALL

SELECT CategoryName
FROM Categories;

SELECT UserID
FROM ExpenseClaims
WHERE CurrentStatus='Approved'

UNION ALL

SELECT UserID
FROM ExpenseClaims
WHERE CurrentStatus='Reimbursed';

-- UNION with ORDER BY
SELECT Department AS Value
FROM Users

UNION

SELECT CategoryName
FROM Categories

ORDER BY Value;