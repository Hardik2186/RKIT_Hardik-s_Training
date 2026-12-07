DROP DATABASE IF EXISTS ExpenseDb;

CREATE DATABASE ExpenseDb
CHARACTER SET utf8mb4;

USE ExpenseDb;


CREATE TABLE Roles (
    roleId INT AUTO_INCREMENT PRIMARY KEY,
    roleName VARCHAR(30) NOT NULL UNIQUE
);


CREATE TABLE Users (
    userId INT AUTO_INCREMENT PRIMARY KEY,
    userName VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    passwordHash VARCHAR(255) NOT NULL,
    department VARCHAR(60),
    managerId INT NULL,
    roleId INT NOT NULL,
    isActive TINYINT NOT NULL DEFAULT 1,
    createdDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

select * from users;

CREATE TABLE Categories (
    categoryId INT AUTO_INCREMENT PRIMARY KEY,
    categoryName VARCHAR(60) NOT NULL UNIQUE
);


CREATE TABLE Events (
    eventId INT AUTO_INCREMENT PRIMARY KEY,
    createdByUserId INT NOT NULL,
    eventName VARCHAR(150) NOT NULL,
    location VARCHAR(100),
    startDate DATE NOT NULL,
    endDate DATE NOT NULL
);

CREATE TABLE ExpenseClaims (
    claimId INT AUTO_INCREMENT PRIMARY KEY,
    userId INT NOT NULL,
    eventId INT NOT NULL,
    categoryId INT NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    expenseDate DATE NOT NULL,
    currentStatus ENUM(
        'Draft',
        'Pending HR',
        'Pending Accounts',
        'Rejected',
        'Reimbursed'
    ) NOT NULL DEFAULT 'Draft',
    createdDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE EventEmployees (
    eventEmployeeId INT AUTO_INCREMENT PRIMARY KEY,
    eventId INT NOT NULL,
    employeeId INT NOT NULL,
    UNIQUE (eventId, employeeId)
);

select * from reimbursement;

CREATE TABLE ApprovalHistory (
    approvalId INT AUTO_INCREMENT PRIMARY KEY,
    claimId INT NOT NULL,
    approverId INT NOT NULL,
    approvalLevel ENUM(
        'HR',
        'Accounts'
    ) NOT NULL,
    approvalStatus ENUM(
        'Approved',
        'Rejected'
    ) NOT NULL,
    remarks VARCHAR(255),
    approvedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

SHOW COLUMNS FROM ApprovalHistory LIKE 'approvalLevel';
CREATE TABLE Attachments (
    attachmentId INT AUTO_INCREMENT PRIMARY KEY,
    claimId INT NOT NULL,
    fileName VARCHAR(200) NOT NULL,
    filePath VARCHAR(255) NOT NULL,
    uploadDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);


CREATE TABLE Budgets (
    budgetId INT AUTO_INCREMENT PRIMARY KEY,
    eventId INT NOT NULL,
    categoryId INT NOT NULL,
    budgetAmount DECIMAL(10,2) NOT NULL,
    UNIQUE (eventId, categoryId)
);


CREATE TABLE Reimbursement (
    reimbursementId INT AUTO_INCREMENT PRIMARY KEY,
    claimId INT NOT NULL UNIQUE,
    paymentDate DATE,
    paymentReference VARCHAR(100),
    currentStatus ENUM(
        'Pending',
        'Paid'
    ) NOT NULL DEFAULT 'Pending'
);