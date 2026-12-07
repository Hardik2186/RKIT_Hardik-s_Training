-- why we use it? - it make our work momre easy like if we use sae query for multiple time then it is better to have one view of it that we use multiple time by just executing single line of query. 

-- use is active or not check table
CREATE VIEW ActiveEmployees AS
SELECT *
FROM Users
WHERE IsActive=1;

DROP VIEW   ActiveEmployees;
SELECT * FROM ActiveEmployees;

-- it Hide coplex join, Security(not including password hash in view table), Reusability, Easy Maintance, Cleaner code


-- Complete Claim Details View
CREATE VIEW ClaimDetailsView AS
SELECT
    ec.ClaimID,
    u.Name AS Employee,
    ev.EventName,
    c.CategoryName,
    ec.Amount,
    ec.ExpenseDate,
    ec.CurrentStatus
FROM ExpenseClaims ec
JOIN Users u
ON ec.UserID=u.UserID
JOIN Events ev
ON ec.EventID=ev.EventID
JOIN Categories c
ON ec.CategoryID=c.CategoryID;

SELECT *
FROM ClaimDetailsView;

-- Pending Approval View
CREATE VIEW PendingClaimsView AS
SELECT
ClaimID,
UserID,
Amount,
ExpenseDate,
CurrentStatus
FROM ExpenseClaims
WHERE CurrentStatus='Pending Manager';

SELECT *
FROM PendingClaimsView;

-- Budget usage View
CREATE VIEW BudgetUsageView AS
SELECT
c.CategoryName,
SUM(ec.Amount) AS TotalSpent
FROM ExpenseClaims ec
JOIN Categories c
ON ec.CategoryID=c.CategoryID
GROUP BY c.CategoryName;

SELECT *
FROM BudgetUsageView;


SELECT VERSION();
SHOW DATABASES;
USE expense_db;
SHOW TABLES;

-- insertion in view
CREATE VIEW EmployeeView AS
SELECT
Name,
Email,
Department
FROM Users;

use expense_db;
drop view EmployeeView;

ALTER TABLE USERS
RENAME COLUMN Name TO UserName;

-- it does not work  because in our user table passwordHash and roleId has not null value so when we insert it at that time it autoatically try to store it in user table so it throw error.
INSERT INTO EmployeeView
(Name,Email,Department)
VALUES
('Amit','amit@gmail.com','IT');

DESC Users;
DROP VIEW EmployeeView;


-- It works
CREATE OR REPLACE VIEW EmployeeView AS
SELECT
Name,
Email,
Department,
PasswordHash,
RoleID
FROM Users;

INSERT INTO EmployeeView
VALUES
('Amit','amit@gmail.com','IT', '123', '2'); 
