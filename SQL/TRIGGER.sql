CREATE TABLE ExpenseAudit
(
    AuditID INT AUTO_INCREMENT PRIMARY KEY,
    ClaimID INT,
    ActionType VARCHAR(20),
    OldAmount DECIMAL(10,2),
    NewAmount DECIMAL(10,2),
    ActionDate DATETIME DEFAULT CURRENT_TIMESTAMP
);

use expense_db;
-- AFTER INSERT trigger
DELIMITER $$

CREATE TRIGGER trg_claim_insert
AFTER INSERT
ON ExpenseClaims
FOR EACH ROW
BEGIN
INSERT INTO ExpenseClaims (UserID,EventID,CategoryID,Amount,ExpenseDate)
VALUES (1,1,1,2500,'2026-07-31');

END $$

DELIMITER ;

INSERT INTO ExpenseClaims (UserID,EventID,CategoryID,Amount,ExpenseDate)
VALUES (2,2,2,5500,'2026-07-31');

SELECT *
FROM ExpenseAudit;

-- AFTER UPDATE trigger
DELIMITER $$

CREATE TRIGGER trg_claim_update
AFTER UPDATE
ON ExpenseClaims
FOR EACH ROW
BEGIN

INSERT INTO ExpenseAudit (ClaimID,ActionType,OldAmount,NewAmount)
VALUES (NEW.ClaimID,'UPDATE',OLD.Amount,NEW.Amount);

END $$

DELIMITER ;

UPDATE ExpenseClaims
SET Amount=4000
WHERE ClaimID=1 AND EventID=1;


-- AFTER DELETE trigger
DELIMITER $$

CREATE TRIGGER trg_claim_delete
AFTER DELETE
ON ExpenseClaims
FOR EACH ROW
BEGIN

INSERT INTO ExpenseAudit (ClaimID,ActionType,OldAmount)
VALUES (OLD.ClaimID,'DELETE',OLD.Amount);

END $$

DELIMITER ;

DELETE FROM ExpenseClaims
WHERE ClaimID=1 AND CategoryID=1 AND EventID=1;

-- BEFORE INSERT trigger
DELIMITER $$

CREATE TRIGGER trg_validate_amount
BEFORE INSERT
ON ExpenseClaims
FOR EACH ROW
BEGIN

IF NEW.Amount > 50000 THEN

SIGNAL SQLSTATE '45000'
SET MESSAGE_TEXT='Expense cannot exceed 50000';

END IF;

END $$
DELIMITER ;

INSERT INTO ExpenseClaims
(UserID,EventID,CategoryID,Amount,ExpenseDate)
VALUES
(1,1,1,70000,'2026-07-31');


-- BEFORE UPDATE trigger
DELIMITER $$

CREATE TRIGGER trg_no_update_approved
BEFORE UPDATE
ON ExpenseClaims
FOR EACH ROW
BEGIN

IF OLD.CurrentStatus='Approved' THEN

SIGNAL SQLSTATE '45000' -- this throw exception or error and 45000 means it is user defined error
SET MESSAGE_TEXT='Approved claims cannot be modified';

END IF;

END $$
DELIMITER ;


-- AFTER INSERT trigger project related
DELIMITER $$

CREATE TRIGGER trg_update_claim_status
AFTER INSERT
ON ApprovalHistory
FOR EACH ROW
BEGIN

UPDATE ExpenseClaims
SET CurrentStatus =
CASE
    WHEN NEW.ApprovalStatus = 'Rejected' THEN 'Rejected'
    WHEN NEW.ApprovalLevel = 'Manager' THEN 'Pending HR'
    WHEN NEW.ApprovalLevel = 'HR' THEN 'Pending Accounts'
    WHEN NEW.ApprovalLevel = 'Accounts' THEN 'Approved'
END
WHERE ClaimID = NEW.ClaimID;

END $$
DELIMITER ;

DROP TRIGGER trg_update_claim_status;

select * from ApprovalHistory;

/*
00000	Success
23000	Integrity constraint violation (duplicate key, foreign key, etc.)
42000	Syntax error or access rule violation
45000	User-defined (custom) exception
*/