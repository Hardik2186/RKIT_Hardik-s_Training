use expense_db;

EXPLAIN
SELECT * 
FROM Users;

EXPLAIN
SELECT *
FROM activeEmployees;

EXPLAIN ANALYZE
SELECT Email
FROM Users
WHERE Email='hardik@company.com'; 

EXPLAIN 
SELECT *
FROM ExpenseClaims
WHERE Amount >
(
	SELECT AVG(Amount)
    FROM ExpenseClaims
);

show index
from users;

