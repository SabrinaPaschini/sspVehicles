CREATE OR ALTER PROCEDURE SP_GET_CustomerById
    @CustomerId INT
AS
BEGIN
    SELECT 
        CustomerId, Name, Email, Phone, Address, City, IsActive
    FROM Customers
    WHERE CustomerId = @CustomerId
END
