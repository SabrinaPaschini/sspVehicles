CREATE OR ALTER PROCEDURE SP_ADD_Customer
    
(
    @Name VARCHAR (50),
    @Email VARCHAR (100),
    @Phone VARCHAR (50),
    @Address VARCHAR (100),
    @City VARCHAR (100)    
)
AS 
BEGIN 
    
INSERT INTO Customers
(
    Name,
    Email,
    Phone,     
    Address,    
    City
)
VALUES
(
@Name,
@Email,
@Phone,
@Address,
@City
)
    SELECT CAST(SCOPE_IDENTITY() AS INT ) AS CustomerId
END    