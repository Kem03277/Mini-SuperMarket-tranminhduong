-- =========================================================================
-- Ho ten sinh vien: Tran Minh Duong
-- Ma sinh vien: 2124110223
-- Ngay tao: 26/12/2026
-- Mo ta: Thu tuc luu tru thong ke tong hop doanh thu theo thu ngan (MySQL)
-- =========================================================================

DROP PROCEDURE IF EXISTS sp_GetRevenueByCashier;

DELIMITER //

CREATE PROCEDURE sp_GetRevenueByCashier()
BEGIN
    SELECT 
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END //

DELIMITER ;
