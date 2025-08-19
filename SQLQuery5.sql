CREATE TABLE product(
	id INT PRIMARY KEY IDENTITY(1,1),
	prod_id VARCHAR (MAX) NULL,
	prod_name VARCHAR (MAX) NULL,
	prod_type VARCHAR (MAX) NULL,
	prod_stock VARCHAR (MAX) NULL,
	prod_price FLOAT NULL,
	prod_status VARCHAR (MAX) NULL,
	prod_image VARCHAR (MAX) NULL,
	date_insert DATE NULL,
		date_update DATE NULL,
	date_delete DATE NULL
)

SELECT * FROM product
drop table product