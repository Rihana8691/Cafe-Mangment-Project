ALTER TABLE customers CHANGE amount tax int;

select *from customers


EXEC sp_rename 'customers.price', 'total_price', 'COLUMN';

EXEC sp_rename 'customers.Total_price', 'Amount', 'COLUMN';