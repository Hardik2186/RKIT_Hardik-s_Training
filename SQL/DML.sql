INSERT INTO Roles (RoleName) 
VALUES ('Employee'),('Manager'),('HR'),('Accountant'),('Admin');

INSERT INTO Categories (CategoryName) 
VALUES ('Hotel'),('Food'),('Taxi'),('Flight'),('Medical');
INSERT INTO Categories (CategoryName)
VALUES ('Internet');
INSERT INTO Categories (CategoryName)
VALUES ('Office Supplies');

INSERT INTO Users (Name, Email, PasswordHash, Department, ManagerID, RoleID) 
VALUES
('Hardik Shah', 'hardik@company.com', 'HASH1', 'Sales', NULL, 1),
('Priya Mehta', 'priya@company.com', 'HASH2', 'Sales', 1, 2); 

/*
UserID       → AUTO_INCREMENT
ManagerID     → NULL allowed
IsActive      → DEFAULT 1
CreatedDate   → DEFAULT CURRENT_TIMESTAMP
*/
INSERT INTO Users
(Name, Email, PasswordHash, Department, RoleID)
VALUES ('Rahul Patel','rahul@company.com','HASH3','IT',1);

INSERT INTO Events (UserID, EventName, Location, StartDate, EndDate)
VALUES (1, 'Customer Visit - New Delhi', 'New Delhi', '2026-07-10', '2026-07-15');

INSERT INTO ExpenseClaims (UserID, EventID, CategoryID, Amount, ExpenseDate, CurrentStatus)
VALUES
(1, 1, 1, 300.00, '2026-07-10', 'Submitted'), -- Hotel
(1, 1, 2, 90.00, '2026-07-11', 'Submitted'), -- Food
(1, 1, 3, 45.00, '2026-07-11', 'Submitted'); -- Taxi


-- it show duplicate error 
INSERT INTO Roles (RoleName)
VALUES ('Manager');
-- if i want to add it than can use ignore keyword
-- it also not work because i put unique in name column
INSERT IGNORE INTO Roles (RoleName)
VALUES ('Manager');

SELECT * 
FROM roles;


-- dta insert through one table to another table
CREATE TABLE ApprovedClaimsArchive AS
SELECT * FROM ExpenseClaims
WHERE 1 = 0;

INSERT INTO ApprovedClaimsArchive
SELECT *
FROM ExpenseClaims
WHERE CurrentStatus = 'Approved';


-- upsert- it update row if exist other wise it insert row
INSERT INTO Budgets
(CategoryID, Month, Year, BudgetAmount)
VALUES
(1, 7, 2026, 15000.00)
ON DUPLICATE KEY UPDATE
BudgetAmount = VALUES(BudgetAmount);
-- different and new syntex
INSERT INTO Budgets
(CategoryID, Month, Year, BudgetAmount)
VALUES
(1, 7, 2026, 18000.00) AS new
ON DUPLICATE KEY UPDATE
BudgetAmount = new.BudgetAmount;

-- replace - if same primary key exist than it delete it and insert new row or record.
REPLACE INTO Categories
(CategoryID, CategoryName)
VALUES
(1, 'Hotel');

SELECT *
FROM Categories;



select * from expenseclaims;

UPDATE ExpenseClaims
SET Amount = 95.00
WHERE ClaimID = 2 AND CurrentStatus IN ('Draft','Submitted'); 
-- can't edit once approval starts

UPDATE ExpenseClaims
SET
    Amount = 100.00,
    CurrentStatus = 'Submitted'
WHERE ClaimID = 2;

-- update query with cases
UPDATE ExpenseClaims
SET CurrentStatus =
    CASE
        WHEN Amount < 100 THEN 'Draft'
        WHEN Amount <= 500 THEN 'Submitted'
        ELSE 'Pending Manager'
    END;

-- calculation also possible in update
UPDATE ExpenseClaims
SET Amount = Amount * 1.10
WHERE CategoryID = 1;

-- IFNULL()
SELECT IFNULL(Location,'Rajkot') as newLocation
FROM Events;

-- Fine: deleting a draft that was never submitted
DELETE FROM ExpenseClaims 
WHERE ClaimID = 7 AND CurrentStatus = 'Draft';

SET SQL_SAFE_UPDATES=0;
DELETE FROM ExpenseClaims;

-- We do NOT hard-delete Users. Instead:hardik hadiya hardik hadiya 
UPDATE Users SET IsActive = 0 WHERE UserID = 9;
