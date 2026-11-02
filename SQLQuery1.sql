-- Demo data: real products and prices from Inet.se, fetched 2026-10-21 (prices can change)
-- Resets the database first, safe to run again

-- Remove everything and restart the ids at 1 (carts first because of the foreign keys)
DELETE FROM CartItems;
DELETE FROM Carts;
DELETE FROM CategoryProduct;
DELETE FROM Categories;
DELETE FROM Products;
DBCC CHECKIDENT ('CartItems', RESEED, 0);
DBCC CHECKIDENT ('Carts', RESEED, 0);
DBCC CHECKIDENT ('Categories', RESEED, 0);
DBCC CHECKIDENT ('Products', RESEED, 0);

-- Categories (Komponenter holds every product, the others hold one type each)
INSERT INTO Categories (Name, Image, UrlSlug) VALUES
  (N'Komponenter', 'komponenter.jpg', 'komponenter'),
  (N'Processorer', 'processorer.jpg', 'processorer'),
  (N'Grafikkort', 'grafikkort.jpg', 'grafikkort'),
  (N'Moderkort', 'moderkort.jpg', 'moderkort'),
  (N'Internminne', 'internminne.jpg', 'internminne'),
  (N'Lagring', 'lagring.jpg', 'lagring'),
  (N'Nätaggregat', 'nataggregat.jpg', 'nataggregat'),
  (N'Datorlådor', 'datorlador.jpg', 'datorlador'),
  (N'Kylning', 'kylning.jpg', 'kylning');

-- Temporary table: every product with the slug of its category
CREATE TABLE #Seed (
  Name nvarchar(100), Description nvarchar(1000), Price decimal(18,2),
  Image nvarchar(200), UrlSlug nvarchar(120), CategorySlug nvarchar(120));

INSERT INTO #Seed (Name, Description, Price, Image, UrlSlug, CategorySlug) VALUES
  -- Processorer
  (N'AMD Ryzen 5 7600 3.8 GHz 38MB', N'Processor, socket AM5, 6 kärnor', 2219.00, 'ryzen-5-7600.jpg', 'amd-ryzen-5-7600', 'processorer'),
  (N'AMD Ryzen 5 9600X 3.9 GHz 38MB', N'Processor, socket AM5, 6 kärnor', 2790.00, 'ryzen-5-9600x.jpg', 'amd-ryzen-5-9600x', 'processorer'),
  (N'AMD Ryzen 7 7800X3D 4.2GHz 104MB', N'Processor, socket AM5, 8 kärnor, 3D V-Cache', 4399.00, 'ryzen-7-7800x3d.jpg', 'amd-ryzen-7-7800x3d', 'processorer'),
  (N'AMD Ryzen 7 9800X3D 4.7 GHz 104MB', N'Processor, socket AM5, 8 kärnor, 3D V-Cache', 4989.00, 'ryzen-7-9800x3d.jpg', 'amd-ryzen-7-9800x3d', 'processorer'),
  (N'AMD Ryzen 9 9950X3D 4.3GHz 144MB', N'Processor, socket AM5, 16 kärnor, 3D V-Cache', 6889.00, 'ryzen-9-9950x3d.jpg', 'amd-ryzen-9-9950x3d', 'processorer'),
  -- Grafikkort
  (N'ASUS GeForce RTX 5060 8GB Dual OC', N'Grafikkort, 8 GB GDDR7', 5890.00, 'asus-rtx-5060-dual.jpg', 'asus-geforce-rtx-5060-8gb-dual-oc', 'grafikkort'),
  (N'MSI GeForce RTX 5060 8GB Gaming OC', N'Grafikkort, 8 GB GDDR7', 5990.00, 'msi-rtx-5060-gaming.jpg', 'msi-geforce-rtx-5060-8gb-gaming-oc', 'grafikkort'),
  (N'ASUS GeForce RTX 5060 Ti 8GB Dual OC', N'Grafikkort, 8 GB GDDR7', 6990.00, 'asus-rtx-5060-ti-dual.jpg', 'asus-geforce-rtx-5060-ti-8gb-dual-oc', 'grafikkort'),
  (N'Gigabyte GeForce RTX 5070 12GB Windforce OC SFF', N'Grafikkort, 12 GB GDDR7, kompakt modell', 10479.00, 'gigabyte-rtx-5070-windforce.jpg', 'gigabyte-geforce-rtx-5070-12gb-windforce-oc-sff', 'grafikkort'),
  (N'ASUS GeForce RTX 5070 Ti 16GB Prime OC', N'Grafikkort, 16 GB GDDR7', 13990.00, 'asus-rtx-5070-ti-prime.jpg', 'asus-geforce-rtx-5070-ti-16gb-prime-oc', 'grafikkort'),
  (N'ASUS GeForce RTX 5080 16GB Prime OC', N'Grafikkort, 16 GB GDDR7', 19790.00, 'asus-rtx-5080-prime.jpg', 'asus-geforce-rtx-5080-16gb-prime-oc', 'grafikkort'),
  -- Moderkort
  (N'MSI Pro B840-P WIFI', N'Moderkort, socket AM5, ATX, WiFi', 1299.00, 'msi-b840-p.jpg', 'msi-pro-b840-p-wifi', 'moderkort'),
  (N'ASRock B850M Pro-A', N'Moderkort, socket AM5, mATX', 1599.00, 'asrock-b850m-pro-a.jpg', 'asrock-b850m-pro-a', 'moderkort'),
  (N'ASUS TUF Gaming B850-Plus WIFI', N'Moderkort, socket AM5, ATX, WiFi', 1990.00, 'asus-tuf-b850-plus.jpg', 'asus-tuf-gaming-b850-plus-wifi', 'moderkort'),
  (N'ASUS TUF Gaming X870-Plus WIFI', N'Moderkort, socket AM5, ATX, WiFi', 2949.00, 'asus-tuf-x870-plus.jpg', 'asus-tuf-gaming-x870-plus-wifi', 'moderkort'),
  -- Internminne
  (N'Kingston Fury 16GB (2x8GB) DDR4 3200MHz CL16 Beast', N'Internminne, DDR4, 2 moduler', 2490.00, 'kingston-fury-ddr4-16gb.jpg', 'kingston-fury-16gb-ddr4-3200-beast', 'internminne'),
  (N'Corsair 32GB (2x16GB) DDR5 6000MHz CL38 Vengeance RGB', N'Internminne, DDR5, AMD EXPO och Intel XMP 3.0', 6490.00, 'corsair-vengeance-ddr5-32gb.jpg', 'corsair-32gb-ddr5-6000-vengeance-rgb', 'internminne'),
  (N'Kingston 32GB (2x16GB) DDR5 6000MHz CL30 FURY Beast Svart', N'Internminne, DDR5, AMD EXPO och XMP 3.0', 8499.00, 'kingston-fury-ddr5-32gb.jpg', 'kingston-32gb-ddr5-6000-fury-beast-svart', 'internminne'),
  (N'G.Skill 32GB (2x16GB) DDR5 6000MHz CL30 Flare X5 Svart', N'Internminne, DDR5, AMD EXPO', 9490.00, 'gskill-flare-x5-32gb.jpg', 'gskill-32gb-ddr5-6000-flare-x5-svart', 'internminne'),
  (N'Kingston 64GB (2x32GB) DDR5 6000MHz CL30 FURY Beast Svart', N'Internminne, DDR5, AMD EXPO och XMP 3.0', 17999.00, 'kingston-fury-ddr5-64gb.jpg', 'kingston-64gb-ddr5-6000-fury-beast-svart', 'internminne'),
  -- Lagring
  (N'Kingston NV3 M.2 NVMe Gen 4 500GB', N'M.2 NVMe SSD, 500 GB', 1490.00, 'kingston-nv3-500gb.jpg', 'kingston-nv3-m2-nvme-gen4-500gb', 'lagring'),
  (N'Kingston NV3 M.2 NVMe Gen 4 1TB', N'M.2 NVMe SSD, 1 TB', 2049.00, 'kingston-nv3-1tb.jpg', 'kingston-nv3-m2-nvme-gen4-1tb', 'lagring'),
  (N'WD Black SN7100 M.2 NVMe SSD 1TB', N'M.2 NVMe SSD, 1 TB', 2290.00, 'wd-black-sn7100-1tb.jpg', 'wd-black-sn7100-m2-nvme-ssd-1tb', 'lagring'),
  (N'Samsung 990 PRO M.2 NVMe SSD 1TB', N'M.2 NVMe SSD, 1 TB', 3290.00, 'samsung-990-pro-1tb.jpg', 'samsung-990-pro-m2-nvme-ssd-1tb', 'lagring'),
  (N'Crucial T710 2TB M.2 NVMe PCIe Gen 5', N'M.2 NVMe SSD, 2 TB, PCIe 5.0', 4999.00, 'crucial-t710-2tb.jpg', 'crucial-t710-2tb-m2-nvme-pcie-gen5', 'lagring'),
  (N'Samsung 9100 PRO M.2 NVMe Gen5 2TB', N'M.2 NVMe SSD, 2 TB, PCIe 5.0', 6490.00, 'samsung-9100-pro-2tb.jpg', 'samsung-9100-pro-m2-nvme-gen5-2tb', 'lagring'),
  -- Nätaggregat
  (N'Cooler Master MWE 750W Bronze V3 ATX 3.1', N'Nätaggregat, 750 W, 80+ Bronze', 899.00, 'coolermaster-mwe-750.jpg', 'cooler-master-mwe-750w-bronze-v3', 'nataggregat'),
  (N'Corsair RM750e (2025) ATX 3.1', N'Nätaggregat, 750 W', 1299.00, 'corsair-rm750e.jpg', 'corsair-rm750e-2025', 'nataggregat'),
  (N'Corsair RM850e (2025) ATX 3.1', N'Nätaggregat, 850 W', 1499.00, 'corsair-rm850e.jpg', 'corsair-rm850e-2025', 'nataggregat'),
  (N'Corsair RM1000e (2025) ATX 3.1', N'Nätaggregat, 1000 W', 1790.00, 'corsair-rm1000e.jpg', 'corsair-rm1000e-2025', 'nataggregat'),
  -- Datorlådor
  (N'Corsair 2800X RS-R ARGB mATX Svart', N'Datorlåda, mATX, ARGB-fläktar', 899.00, 'corsair-2800x.jpg', 'corsair-2800x-rs-r-argb-matx-svart', 'datorlador'),
  (N'Phanteks XT Pro Ultra Svart', N'Datorlåda, ATX', 949.00, 'phanteks-xt-pro-ultra.jpg', 'phanteks-xt-pro-ultra-svart', 'datorlador'),
  (N'MSI Mag Pano 110R PZ Vit', N'Datorlåda, ATX, vit', 1149.00, 'msi-mag-pano-110r.jpg', 'msi-mag-pano-110r-pz-vit', 'datorlador'),
  (N'Fractal Design North Svart TG', N'Datorlåda, ATX, glassida', 1890.00, 'fractal-north.jpg', 'fractal-design-north-svart-tg', 'datorlador'),
  -- Kylning
  (N'Arctic Kylpasta MX-4 4g', N'Termisk pasta, 4 gram', 99.00, 'arctic-mx4.jpg', 'arctic-kylpasta-mx-4-4g', 'kylning'),
  (N'Arctic P12 Pro PWM Svart PST 120mm', N'Fläkt, 120 mm', 129.00, 'arctic-p12-pro.jpg', 'arctic-p12-pro-pwm-svart-120mm', 'kylning'),
  (N'Thermalright Peerless Assassin 120 SE Svart', N'CPU-kylare, luftkylning', 519.00, 'thermalright-pa120.jpg', 'thermalright-peerless-assassin-120-se-svart', 'kylning'),
  (N'Arctic Liquid Freezer III Pro 360 Svart', N'AIO vattenkylning, 360 mm', 949.00, 'arctic-lf3-360.jpg', 'arctic-liquid-freezer-iii-pro-360-svart', 'kylning'),
  (N'Corsair iCUE Link Titan II 360 RX RGB', N'AIO vattenkylning, 360 mm, RGB', 1999.00, 'corsair-titan-ii-360.jpg', 'corsair-icue-link-titan-ii-360-rx-rgb', 'kylning');

-- Create the products from the temporary table
INSERT INTO Products (Name, Description, Price, Image, UrlSlug)
SELECT Name, Description, Price, Image, UrlSlug FROM #Seed;

-- Link each product to its own category (found by slug, not by id)
INSERT INTO CategoryProduct (CategoriesId, ProductsId)
SELECT c.Id, p.Id
FROM #Seed s
JOIN Categories c ON c.UrlSlug = s.CategorySlug
JOIN Products p ON p.UrlSlug = s.UrlSlug;

-- Komponenter holds all products
INSERT INTO CategoryProduct (CategoriesId, ProductsId)
SELECT c.Id, p.Id FROM Categories c, Products p WHERE c.UrlSlug = 'komponenter';

DROP TABLE #Seed;

-- Quick check: 33 products, 9 categories, 66 links
SELECT (SELECT COUNT(*) FROM Products) AS Products,
       (SELECT COUNT(*) FROM Categories) AS Categories,
       (SELECT COUNT(*) FROM CategoryProduct) AS Links;