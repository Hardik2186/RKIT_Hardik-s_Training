
SET autocommit = 0;

START TRANSACTION;

INSERT INTO ExpenseClaims
(UserID,EventID,CategoryID,Amount,ExpenseDate)

VALUES
(3,2,1,6500,'2026-08-04');

SELECT *
FROM expenseClaims
WHERE CreatedDate LIKE '2026-08-05 %';

INSERT INTO ApprovalHistory
(ClaimID,ApproverID,ApprovalLevel,Status)

VALUES
(LAST_INSERT_ID(),5,'Manager','Approved');

COMMIT;

-- .......................................................

START TRANSACTION;

INSERT INTO ExpenseClaims
(UserID,EventID,CategoryID,Amount,ExpenseDate)

VALUES
(3,2,1,6500,'2026-08-04');

UPDATE Budgets
SET BudgetAmount = BudgetAmount - 6500
WHERE CategoryID = 50;

ROLLBACK;

SELECT @@autocommit;


INSERT INTO Users
(Name,Email,PasswordHash,RoleID)

VALUES
('Raj','raj@gmail.com','abc',2);

ROLLBACK;

-- .................................................................
-- full example with savepoint
START TRANSACTION;

INSERT INTO ExpenseClaims
(UserID,EventID,CategoryID,Amount,ExpenseDate)

VALUES
(2,1,3,7000,'2026-08-04');

SAVEPOINT ClaimSaved;

INSERT INTO ApprovalHistory
(ClaimID,ApproverID,ApprovalLevel,Status)

VALUES
(LAST_INSERT_ID(),5,'HR','Approved');

SAVEPOINT HistorySaved;

UPDATE Budgets
SET BudgetAmount = BudgetAmount - 7000
WHERE CategoryID = 3;

-- to release savepoint
RELEASE SAVEPOINT ClaimSaved; -- error happen 

ROLLBACK TO HistorySaved;

COMMIT; 

SELECT *
FROM ApprovalHistory;

