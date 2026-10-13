--Test data delete when done with the api
DELETE FROM Products;
DBCC CHECKIDENT ('Products', RESEED, 0);

INSERT INTO Products (Name, Description, Price, Image, UrlSlug) VALUES
('Crucial P310 SSD 1TB', 'M.2 NVMe SSD, 1 TB', 2999.00, 'crucial-p310.jpg', 'crucial-p310-ssd-1tb'),
('Kingston Fury Beast 16GB', 'DDR5-minne, 5600 MHz', 2490.00, 'kingston-fury.jpg', 'kingston-fury-beast-16gb'),
('Corsair RM850x', 'Nätaggregat, 850 W', 1999.00, 'corsair-rm850x.jpg', 'corsair-rm850x');