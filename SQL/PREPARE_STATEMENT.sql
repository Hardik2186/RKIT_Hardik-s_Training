-- we use prepare statement for performance optimization, dynamic SQL execution, SQL Injection Prevention

-- basic query of it
PREPARE GetUsers
FROM
'SELECT *
 FROM Users';
 
 EXECUTE GetUsers;
 
 -- this one is dynamic execution of SQL query
 SET @id = 3;

PREPARE stmt
FROM
'SELECT *
 FROM Users
 WHERE UserID = ?';

EXECUTE stmt
USING @id;

DEALLOCATE PREPARE stmt;

-- with Multiple Parameter
SET @uid='5';
SET @status='Approved';
PREPARE stmt
FROM
'SELECT *
 FROM ExpenseClaims
 WHERE UserID = ?
 AND CurrentStatus = ?';

EXECUTE stmt
USING @uid,@status;

-- Dynamic SQL
SET @tbl='Users';
SET @sql= CONCAT('SELECT * FROM ',@tbl);
PREPARE stmt
FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- inside store procedure
DELIMITER $$

CREATE PROCEDURE GetTableData
(
    IN TableName VARCHAR(100)
)
BEGIN

SET @sql=
CONCAT(
'SELECT *
FROM ',
TableName
);

PREPARE stmt
FROM @sql;

EXECUTE stmt;

DEALLOCATE PREPARE stmt;

END $$

DELIMITER ;

CALL GetTableData('ExpenseClaims');



-- Prepared Statements are used to execute the same SQL query multiple times
-- with different input values safely and efficiently.
-- In this Expense Management System, they are used for login, submitting claims,
-- updating claim status, searching/filtering claims, and generating reports.
-- They help prevent SQL Injection and improve performance by reusing the query plan.
