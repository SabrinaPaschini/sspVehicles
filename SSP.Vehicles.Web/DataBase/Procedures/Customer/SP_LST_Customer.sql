CREATE OR ALTER PROCEDURE SP_LST_Customer 

AS          
BEGIN
    
SELECT
    Customers.CustomerId,
    Customers.Name,
    Customers.Email,
    Customers.Phone,
    Customers.Address,
    Customers.City
FROM 
    Customers 
ORDER BY 
    Customers.Name
END 
