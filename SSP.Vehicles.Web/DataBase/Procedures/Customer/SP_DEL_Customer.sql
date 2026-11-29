CREATE OR ALTER PROCEDURE SP_DEL_Customer
    @CustomerId INT
AS
BEGIN
    DELETE FROM Customers
    WHERE CustomerId = @CustomerId
END
