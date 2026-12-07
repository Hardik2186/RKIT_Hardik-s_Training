-- It does calculations without removing rows.
-- GROUP BY reduces rows. Window Functions keep rows.
USE expense_db;

-- ROW_NUMBER()
SELECT
ClaimID,
UserID,
Amount,
ROW_NUMBER() OVER(ORDER BY Amount DESC) AS RowNo
FROM ExpenseClaims;

-- RANK()
SELECT
ClaimID,
Amount,
RANK() OVER(ORDER BY Amount DESC) AS Ranking
FROM ExpenseClaims;

-- DENSE_RANK()
SELECT
ClaimID,
Amount,
DENSE_RANK() OVER(ORDER BY Amount DESC) AS Ranking
FROM ExpenseClaims;

-- SUM()
SELECT
ClaimID,
UserID,
Amount,
SUM(Amount)
OVER(PARTITION BY UserID)
AS TotalExpense
FROM ExpenseClaims;

-- AVG()
SELECT
ClaimID,
UserID,
Amount,
AVG(Amount)
OVER(PARTITION BY UserID)
AS AvgExpense
FROM ExpenseClaims;

-- COUNT()
SELECT
ClaimID,
UserID,
COUNT(*)
OVER(PARTITION BY UserID)
AS TotalClaims
FROM ExpenseClaims;

-- MIN()
SELECT
ClaimID,
UserID,
Amount,
MIN(Amount)
OVER(PARTITION BY UserID)
AS MinimumExpense
FROM ExpenseClaims;

-- MAX()
SELECT
ClaimID,
UserID,
Amount,
MAX(Amount)
OVER(PARTITION BY UserID)
AS MaximumExpense
FROM ExpenseClaims;

-- LEAD() - Show next expense.
SELECT
ClaimID,
ExpenseDate,
Amount,
LEAD(Amount)
OVER(ORDER BY ExpenseDate)
AS NextExpense
FROM ExpenseClaims;

-- LAG() - show previous expense
SELECT
ClaimID,
ExpenseDate,
Amount,
LAG(Amount)
OVER(ORDER BY ExpenseDate)
AS PreviousExpense
FROM ExpenseClaims;

-- FIRST_VALUE() - Show every claim along with the first expense submitted by that employee.
SELECT
ClaimID,
UserID,
Amount,
FIRST_VALUE(Amount)
OVER(
PARTITION BY UserID
ORDER BY ExpenseDate
) AS FirstExpense
FROM ExpenseClaims;

-- LAST_VALUE() - Show every claim along with the last expense submitted by that employee.
SELECT
ClaimID,
UserID,
Amount,
LAST_VALUE(Amount)
OVER(
PARTITION BY UserID
ORDER BY ExpenseDate
ROWS BETWEEN UNBOUNDED PRECEDING
AND UNBOUNDED FOLLOWING
) AS LastExpense
FROM ExpenseClaims;

-- NTILE() - Divide employees into groups.
SELECT
ClaimID,
Amount,
NTILE(4)
OVER(ORDER BY Amount DESC)
AS Quartile
FROM ExpenseClaims;


use expense_db;
select *
from ExpenseClaims;
