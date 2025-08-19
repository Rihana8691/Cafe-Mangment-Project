SELECT MAX(id) FROM customers
select * from customers
customer_id
select * from orders

customer_id

prod_price
select *from users
SELECT COUNT(*) FROM customers

SELECT SUM (prod_price) FROM orders WHERE customer_id= 1

DELETE FROM orders;
TRUNCATE TABLE orders
total_price
date,amount
change
ALTER TABLE orders AUTO_INCREMENT = 1;  

ALTER SEQUENCE orders_customer_id+seq RESTART WITH 1;

DELETE FROM customers;  -- to remove data (optional)  
DBCC CHECKIDENT ('customers', RESEED, 41); -- Resets the seed
