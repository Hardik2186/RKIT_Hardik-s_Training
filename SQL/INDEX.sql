-- Create a Single Column Index
CREATE INDEX idx_user_email
ON Users(Email);
SELECT *
FROM Users
WHERE Email='hardik@company.com';

-- Create a Composite (Multi-column) Index
CREATE INDEX idx_user_department_role
ON Users(Department, RoleID) invisible; -- but it follow left-prefix rule
SELECT *
FROM Users
WHERE Department='IT'
AND RoleID=1;

-- Show Existing Indexes
SHOW INDEX
FROM Users;

-- Drop an Index
DROP INDEX idx_user_email
ON Users;

-- Unique Index
-- A unique index does not allow duplicate values.
CREATE UNIQUE INDEX idx_unique_email
ON Users(Email);
INSERT INTO Users
(Name,Email,PasswordHash,Department,ManagerID,RoleID)
VALUES
('ABC','hardik@company.com','123','IT',1,1);


-- functional index
CREATE INDEX idx_lower_email
ON Users ((LOWER(Email)));
SELECT *
FROM Users
WHERE LOWER(Email) = 'hardik@company.com';


-- full text


-- Invisible/visible
ALTER  TABLE Users
ALTER INDEX idx_lower_email INVISIBLE;