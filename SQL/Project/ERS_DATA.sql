INSERT INTO Roles (roleName)
VALUES
('Employee'),
('HR'),
('Accountant'),
('Admin');

INSERT INTO Users
(userName, email, passwordHash, department, managerId, roleId)
VALUES
('Rahul Sharma', 'rahul@company.com', '1234', 'IT', NULL, 1),
('Priya Patel', 'priya@company.com', '1234', 'HR', NULL, 2),
('Neha Shah', 'neha@company.com', '1234', 'HR', NULL, 2),
('Amit Mehta', 'amit@company.com', '1234', 'Finance', NULL, 3),
('Admin User', 'admin@company.com', '1234', 'Administration', NULL, 4),
('Karan Desai', 'karan@company.com', '1234', 'IT', 1, 1);

INSERT INTO Categories (categoryName)
VALUES
('Hotel'),
('Food'),
('Taxi'),
('Flight'),
('Medical');

INSERT INTO Events
(createdByUserId, eventName, location, startDate, endDate)
VALUES
(2, 'Client Visit - Mumbai', 'Mumbai', '2026-09-10', '2026-09-12'),
(2, 'Technology Conference', 'Bangalore', '2026-09-15', '2026-09-17'),
(2, 'Client Meeting - Delhi', 'New Delhi', '2026-09-20', '2026-09-22'),
(2, 'HR Training Program', 'Ahmedabad', '2026-09-18', '2026-09-19');

INSERT INTO Budgets
(eventId, categoryId, budgetAmount)
VALUES
(1, 1, 10000.00),
(1, 2, 3000.00),
(1, 3, 2500.00),
(2, 4, 15000.00),
(2, 2, 4000.00),
(3, 1, 8000.00),
(3, 3, 3000.00),
(4, 4, 10000.00);

INSERT INTO ExpenseClaims
(userId, eventId, categoryId, amount, expenseDate, currentStatus)
VALUES
(1, 1, 1, 8500.00, '2026-09-10', 'Pending HR'),
(1, 1, 2, 2200.00, '2026-09-11', 'Draft'),
(6, 3, 3, 3500.00, '2026-09-21', 'Pending HR'),
(2, 4, 4, 9500.00, '2026-09-18', 'Pending HR'),
(1, 2, 4, 14000.00, '2026-09-15', 'Pending Accounts'),
(6, 3, 1, 7500.00, '2026-09-20', 'Rejected'),
(1, 1, 3, 1800.00, '2026-09-12', 'Reimbursed');

INSERT INTO ApprovalHistory
(claimId, approverId, approvalLevel, approvalStatus, remarks)
VALUES
(5, 2, 'HR', 'Approved', 'Claim verified and approved.'),
(6, 2, 'HR', 'Rejected', 'Taxi expense exceeds the allowed requirement.'),
(7, 2, 'HR', 'Approved', 'Claim documents verified.');

INSERT INTO Reimbursement
(claimId, paymentDate, paymentReference, currentStatus)
VALUES
(7, '2026-09-18', 'PAY-20260918-001', 'Paid');

INSERT INTO Reimbursement
(claimId, paymentReference, currentStatus)
VALUES
(5, NULL, 'Pending');

INSERT INTO Attachments
(claimId, fileName, filePath)
VALUES
(1, 'hotel_bill_mumbai.pdf', 'C:/ERS/Attachments/hotel_bill_mumbai.pdf'),
(5, 'flight_ticket.pdf', 'C:/ERS/Attachments/flight_ticket.pdf'),
(7, 'taxi_receipt.pdf', 'C:/ERS/Attachments/taxi_receipt.pdf');