SET FOREIGN_KEY_CHECKS = 0;

TRUNCATE TABLE ApprovalHistory;
TRUNCATE TABLE Attachments;
TRUNCATE TABLE Reimbursement;
TRUNCATE TABLE ExpenseClaims;
TRUNCATE TABLE Events;
TRUNCATE TABLE Budgets;
TRUNCATE TABLE Users;
TRUNCATE TABLE Categories;
TRUNCATE TABLE Roles;

INSERT INTO Roles (RoleName)
VALUES
('Employee'),
('Manager'),
('HR'),
('Finance'),
('Admin');

SELECT * FROM Roles;

INSERT INTO Categories (CategoryName)
VALUES
('Travel'),
('Hotel'),
('Food'),
('Taxi'),
('Flight'),
('Office Supplies');

SELECT * FROM Categories;

INSERT INTO Users
(Name, Email, PasswordHash, Department, ManagerID, RoleID)
VALUES
('Raj Mehta','raj@company.com','123','IT',NULL,2),
('Neha Shah','neha@company.com','123','HR',NULL,3),
('Amit Patel','amit@company.com','123','Finance',NULL,4),
('Rohan Shah','rohan@company.com','123','Admin',NULL,5);

SELECT UserID,Name,ManagerID,RoleID
FROM Users;

INSERT INTO Users
(Name, Email, PasswordHash, Department, ManagerID, RoleID)
VALUES
('Hardik Hadiya','hardik@company.com','123','IT',1,1),
('Rahul Joshi','rahul@company.com','123','IT',1,1),
('Karan Patel','karan@company.com','123','Sales',1,1),
('Ankit Kumar','ankit@company.com','123','IT',1,1),
('Priya Sharma','priya@company.com','123','HR',2,1),
('Pooja Mehta','pooja@company.com','123','HR',2,1),
('Jay Shah','jay@company.com','123','Finance',3,1),
('Mehul Patel','mehul@company.com','123','Finance',3,1),
('Vivek Singh','vivek@company.com','123','Sales',1,1),
('Riya Desai','riya@company.com','123','Marketing',1,1),
('Nikhil Patel','nikhil@company.com','123','IT',1,1),
('Sneha Joshi','sneha@company.com','123','HR',2,1);


INSERT INTO Events
(UserID,EventName,Location,StartDate,EndDate)
VALUES
(5,'Tech Summit','Ahmedabad','2026-01-10','2026-01-12'),
(6,'Sales Meet','Surat','2026-02-05','2026-02-06'),
(9,'HR Workshop','Vadodara','2026-03-12','2026-03-13'),
(11,'Client Meeting','Mumbai','2026-04-08','2026-04-10'),
(12,'Finance Expo','Delhi','2026-05-02','2026-05-04'),
(13,'Training Camp','Pune','2026-06-10','2026-06-12'),
(14,'Office Conference','Rajkot','2026-07-14','2026-07-15'),
(15,'Hackathon','Bangalore','2026-08-20','2026-08-21');


INSERT INTO ExpenseClaims
(UserID, EventID, CategoryID, Amount, ExpenseDate, CurrentStatus)
VALUES
(5,1,1,1200,'2026-01-10','Approved'),
(5,1,2,2500,'2026-01-11','Reimbursed'),
(5,1,3,800,'2026-01-11','Approved'),

(6,2,1,1200,'2026-02-05','Submitted'),
(6,2,4,500,'2026-02-06','Pending Manager'),
(6,2,2,1800,'2026-02-06','Rejected'),

(7,3,1,3000,'2026-03-12','Approved'),
(7,3,5,4500,'2026-03-13','Pending Accounts'),

(8,4,2,2200,'2026-04-08','Draft'),
(8,4,3,950,'2026-04-09','Submitted'),

(9,3,6,700,'2026-03-12','Approved'),
(9,3,2,1200,'2026-03-13','Reimbursed'),

(10,5,4,650,'2026-05-02','Rejected'),
(10,5,1,2500,'2026-05-03','Approved'),

(11,6,5,5200,'2026-06-10','Pending HR'),
(11,6,2,1700,'2026-06-11','Approved'),

(12,7,3,900,'2026-07-14','Submitted'),
(12,7,1,2800,'2026-07-15','Approved'),

(13,6,4,1300,'2026-06-10','Approved'),
(13,6,5,1800,'2026-06-11','Pending Accounts'),

(14,7,2,2100,'2026-07-14','Rejected'),
(14,7,1,2600,'2026-07-15','Approved'),

(5,5,1,3000,'2026-05-05','Approved'),
(6,5,2,1500,'2026-05-05','Approved'),
(7,2,3,2400,'2026-02-07','Reimbursed'),
(8,2,1,800,'2026-02-06','Approved'),
(9,1,2,2500,'2026-01-12','Pending HR'),
(10,8,6,900,'2026-08-20','Draft'),
(11,8,5,5200,'2026-08-20','Approved'),
(13,8,4,1300,'2026-08-21','Submitted'),
(5,6,2,1700,'2026-06-12','Approved'),
(6,6,1,1200,'2026-06-12','Pending Manager'),
(7,7,3,2400,'2026-07-16','Approved'),
(8,5,4,650,'2026-05-04','Rejected'),
(9,4,5,4500,'2026-04-10','Approved'),
(10,3,2,2200,'2026-03-14','Approved'),
(11,2,1,3000,'2026-02-08','Submitted'),
(12,1,6,700,'2026-01-12','Approved'),
(13,5,2,1800,'2026-05-04','Approved'),
(14,6,3,950,'2026-06-12','Pending HR');

INSERT INTO ApprovalHistory
(ClaimID, ApproverID, ApprovalLevel, Status, Remarks)
VALUES
(1,1,'Manager','Approved','Approved by Manager'),
(2,3,'Accounts','Approved','Payment Cleared'),
(3,1,'Manager','Approved','Approved'),
(4,1,'Manager','Rejected','Missing Bills'),
(5,1,'Manager','Approved','Approved'),
(6,2,'HR','Rejected','Policy Violation'),
(7,1,'Manager','Approved','Approved'),
(8,3,'Accounts','Approved','Verified'),
(9,2,'HR','Approved','HR Approved'),
(10,1,'Manager','Approved','Approved'),
(15,2,'HR','Approved','Training Approved'),
(16,3,'Accounts','Approved','Finance Approved'),
(20,3,'Accounts','Approved','Expense Verified'),
(25,1,'Manager','Approved','OK'),
(30,2,'HR','Approved','Final Approval');


INSERT INTO Attachments
(ClaimID, FileName, FilePath)
VALUES
(1,'HotelBill.pdf','/docs/hotel1.pdf'),
(2,'FlightTicket.pdf','/docs/flight1.pdf'),
(3,'TaxiBill.pdf','/docs/taxi1.pdf'),
(5,'FoodBill.pdf','/docs/food1.pdf'),
(7,'HotelInvoice.pdf','/docs/hotel2.pdf'),
(9,'MedicalBill.pdf','/docs/medical1.pdf'),
(10,'Receipt.pdf','/docs/receipt1.pdf'),
(15,'TrainingInvoice.pdf','/docs/training.pdf'),
(20,'OfficeBill.pdf','/docs/office.pdf'),
(25,'TravelBill.pdf','/docs/travel.pdf'),
(30,'Expense.pdf','/docs/expense.pdf'),
(35,'MiscBill.pdf','/docs/misc.pdf');

INSERT INTO Budgets
(EventID, CategoryID, BudgetAmount)
VALUES
(1,1,25000),
(1,2,12000),
(1,3,30000),

(2,1,18000),
(2,2,9000),
(2,3,15000),

(3,4,10000),
(3,5,8000),
(3,6,5000),

(4,1,22000),
(4,2,14000),
(4,3,27000);

INSERT INTO Reimbursement
(ClaimID, PaymentDate, PaymentReference, Status)
VALUES
(2,'2026-01-20','PAY1001','Paid'),
(8,'2026-03-20','PAY1002','Paid'),
(12,'2026-03-25','PAY1003','Paid'),
(14,'2026-05-10','PAY1004','Paid'),
(16,'2026-06-20','PAY1005','Paid'),
(18,'2026-07-25','PAY1006','Paid'),
(20,'2026-06-25','PAY1007','Paid'),
(24,'2026-05-15','PAY1008','Paid'),
(30,'2026-06-30','PAY1009','Paid'),
(35,'2026-08-30','PAY1010','Paid');