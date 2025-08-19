CREATE TABLE orders
	(
	id INT PRIMARY KEY IDENTITY(1,1),
	customer_id INT NULL,
	prod_id VARCHAR(MAX) NULL,
	prod_name VARCHAR (MAX) NULL,
	prod_type VARCHAR (MAX) NULL,
	prod_price FLOAT NULL,
	order_date DATE NULL,
	delete_order DATE NULL,
	)

SELECT * FROM orders
SELECT MAX(id) FROM orders