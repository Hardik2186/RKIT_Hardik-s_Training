CREATE DATABASE expense_db
CHARACTER SET  utf8mb4;

USE expense_db;

CREATE TABLE Roles (
	RoleID INT AUTO_INCREMENT PRIMARY KEY,
	RoleName VARCHAR(30) NOT NULL UNIQUE -- 'Employee','Manager','HR','Accountant','Admin'
);

select * from Users;

CREATE TABLE Users (
	UserID INT AUTO_INCREMENT PRIMARY KEY,
	Name VARCHAR(100) NOT NULL,
	Email VARCHAR(150) NOT NULL UNIQUE, -- login identity, must be unique
	PasswordHash VARCHAR(255) NOT NULL,
	Department VARCHAR(60),
	ManagerID INT NULL, 
	RoleID INT NOT NULL,
	IsActive TINYINT NOT NULL DEFAULT 1, -- boolean-style flag
	CreatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (RoleID) REFERENCES Roles(RoleID) ON DELETE RESTRICT,
	FOREIGN KEY (ManagerID) REFERENCES Users(UserID) ON DELETE SET NULL
);

CREATE TABLE Categories (
	CategoryID INT AUTO_INCREMENT PRIMARY KEY,
	CategoryName VARCHAR(60) NOT NULL UNIQUE -- 'Hotel','Food','Taxi','Flight','Medical'
);

CREATE TABLE Events (
EventID INT AUTO_INCREMENT PRIMARY KEY,
UserID INT NOT NULL,
EventName VARCHAR(150) NOT NULL, -- 'Customer Visit - New Delhi'
Location VARCHAR(100),
StartDate DATE NOT NULL,
EndDate DATE NOT NULL,
FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE,
CHECK (EndDate >= StartDate) -- can't end before it starts
);

select * from ExpenseClaims;

SELECT CONCAT('DROP TRIGGER IF EXISTS `', TRIGGER_NAME, '`;')
FROM information_schema.TRIGGERS
WHERE TRIGGER_SCHEMA = 'expensedb';

SELECT CONCAT('DROP TRIGGER IF EXISTS `', TRIGGER_NAME, '`;')
FROM information_schema.TRIGGERS
WHERE TRIGGER_SCHEMA = DATABASE();

SHOW TRIGGERS WHERE `Table` = 'ExpenseClaims';

DROP TRIGGER IF EXISTS `trg_claim_delete`;
DROP TRIGGER IF EXISTS `after_expense_update`;
DROP TRIGGER IF EXISTS `expense_status_trigger`;

CREATE TABLE ExpenseClaims (
	ClaimID INT AUTO_INCREMENT PRIMARY KEY,
	UserID INT NOT NULL,
	EventID INT NOT NULL,
	CategoryID INT NOT NULL,
	Amount DECIMAL(10,2) NOT NULL,
	ExpenseDate DATE NOT NULL,
	CurrentStatus VARCHAR(25) NOT NULL DEFAULT 'Draft',
	CreatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE RESTRICT,
	FOREIGN KEY (EventID) REFERENCES Events(EventID) ON DELETE RESTRICT,
	FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID) ON DELETE RESTRICT,
	CHECK (Amount > 0),
	CHECK (CurrentStatus IN ('Draft','Submitted','Pending Manager','Pending HR',
	'Pending Accounts','Approved','Rejected','Reimbursed'))
);

CREATE TABLE ApprovalHistory ( -- never overwritten, always a new row per approval step
	ApprovalID INT AUTO_INCREMENT PRIMARY KEY,
	ClaimID INT NOT NULL,
	ApproverID INT NOT NULL,
	ApprovalLevel VARCHAR(20) NOT NULL, -- 'Manager' / 'HR' / 'Accounts'
	Status VARCHAR(20) NOT NULL,
	Remarks VARCHAR(255),
	ApprovedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (ClaimID) REFERENCES ExpenseClaims(ClaimID) ON DELETE CASCADE,
	FOREIGN KEY (ApproverID) REFERENCES Users(UserID) ON DELETE RESTRICT,
	CHECK (Status IN ('Approved','Rejected'))
);

select * from ApprovalHistory;

ALTER TABLE ApprovalHistory
DROP CHECK approvalhistory_chk_1;
ALTER TABLE ApprovalHistory
RENAME COLUMN Status TO ApprovalStatus;

ALTER TABLE ApprovalHistory
ADD CONSTRAINT chk_approval_status
CHECK (ApprovalStatus IN ('Approved','Rejected'));

CREATE TABLE Attachments (
	AttachmentID INT AUTO_INCREMENT PRIMARY KEY,
	ClaimID INT NOT NULL,
	FileName VARCHAR(150) NOT NULL,
	FilePath VARCHAR(255) NOT NULL,
	UploadDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (ClaimID) REFERENCES ExpenseClaims(ClaimID) ON DELETE CASCADE
);

CREATE TABLE Budgets (
    BudgetID INT AUTO_INCREMENT PRIMARY KEY,
    EventID INT NOT NULL,
    CategoryID INT NOT NULL,
    BudgetAmount DECIMAL(10,2) NOT NULL,
	FOREIGN KEY (EventID) REFERENCES Events(EventID) ON DELETE RESTRICT,
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID) ON DELETE RESTRICT,
    CHECK (BudgetAmount > 0),
    UNIQUE (EventID, CategoryID)
);


CREATE TABLE Reimbursement (
ReimbursementID INT AUTO_INCREMENT PRIMARY KEY,
ClaimID INT NOT NULL UNIQUE, -- one reimbursement per claim, ever
PaymentDate DATE,
PaymentReference VARCHAR(100),
Status VARCHAR(20) NOT NULL DEFAULT 'Pending',
FOREIGN KEY (ClaimID) REFERENCES ExpenseClaims(ClaimID) ON DELETE RESTRICT
);

select * from Reimbursement;

alter table reimbursement
rename column Status to CurrentStatus;


ALTER TABLE Users 
ADD COLUMN PhoneNumber VARCHAR(15) NULL;

ALTER TABLE Attachments 
MODIFY COLUMN FileName VARCHAR(200) NOT NULL;

ALTER TABLE Users 
RENAME COLUMN Name to UserName;

ALTER TABLE Users
CHANGE Name FullName VARCHAR(100);

ALTER TABLE ExpenseClaims 
ADD CONSTRAINT chk_no_future_date
CHECK (ExpenseDate <= CURDATE());
-- show error because it doesn't support curdate() in check for that we need to use trigger concept

ALTER TABLE Users 
DROP COLUMN PhoneNumber;

-- add constraints and how to delete it
ALTER TABLE Users
ADD CONSTRAINT uq_email UNIQUE (Email);

ALTER TABLE Users
DROP INDEX uq_email;

DROP DATABASE expense_db;

TRUNCATE TABLE ExpenseClaims;

RENAME TABLE users TO Users;





