CREATE OR ALTER PROCEDURE SP_UPD_Customer
    @CustomerId INT,
    @Name VARCHAR(50),
    @Email VARCHAR(100),
    @Phone VARCHAR(50),
    @Address VARCHAR(100),
    @City VARCHAR(100)
AS
BEGIN
    UPDATE Customers
    SET Name = @Name,
        Email = @Email,
        Phone = @Phone,
        Address = @Address,
        City = @City
    WHERE CustomerId = @CustomerId
END
