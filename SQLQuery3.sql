CREATE TABLE customers
(
id INT PRIMARY KEY IDENTITY(1,1),
customer_id INT NULL,
total_price FLOAT NULL,
date DATE NULL

)
drop table orders
SELECT * FROM orders
SELECT id, MAX(customer_id) FROM orders

CREATE TABLE orders
	(
	id INT PRIMARY KEY IDENTITY(1,1),
	customer_id INT NULL,
	prod_id VARCHAR(MAX) NULL,
	
	prod_type VARCHAR (MAX) NULL,
	prod_price FLOAT NULL,
	order_date DATE NULL,
	delete_order DATE NULL
	)
	prod_name VARCHAR (MAX) NULL,