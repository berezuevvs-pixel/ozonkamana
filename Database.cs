using System;
using System.Collections.Generic;
using System.Data.SQLite;
using OzonWarehouseApp.Models;

namespace OzonWarehouseApp.Data
{
    public static class Database
    {
        private const string ConnectionString = "Data Source=warehouse.db;Version=3;";

        public static void Initialize()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Warehouses (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            Address TEXT,
                            IsActive INTEGER NOT NULL DEFAULT 1
                        );
                        CREATE TABLE IF NOT EXISTS Products (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            OfferId TEXT NOT NULL UNIQUE,
                            Name TEXT NOT NULL,
                            Price REAL NOT NULL DEFAULT 0
                        );
                        CREATE TABLE IF NOT EXISTS Stocks (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            WarehouseId INTEGER NOT NULL,
                            ProductId INTEGER NOT NULL,
                            Quantity INTEGER NOT NULL DEFAULT 0,
                            Reserved INTEGER NOT NULL DEFAULT 0,
                            UNIQUE(WarehouseId, ProductId)
                        );
                        CREATE TABLE IF NOT EXISTS Orders (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            OrderNumber TEXT NOT NULL UNIQUE,
                            OrderDate TEXT NOT NULL,
                            Status TEXT NOT NULL DEFAULT 'Новый',
                            Total REAL NOT NULL DEFAULT 0,
                            WarehouseId INTEGER NOT NULL DEFAULT 1
                        );
                        CREATE TABLE IF NOT EXISTS OrderItems (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            OrderId INTEGER NOT NULL,
                            ProductId INTEGER NOT NULL,
                            Quantity INTEGER NOT NULL DEFAULT 1
                        );";

                    cmd.ExecuteNonQuery();
                    try
                    {
                        using (var m = conn.CreateCommand())
                        {
                            m.CommandText = "ALTER TABLE Orders ADD COLUMN WarehouseId INTEGER NOT NULL DEFAULT 1";
                            m.ExecuteNonQuery();
                        }
                    }
                    catch { /* колонка уже есть — ничего не делаем */ }

                    cmd.CommandText = "SELECT COUNT(*) FROM Warehouses";
                    long count = (long)cmd.ExecuteScalar();
                    if (count == 0) SeedDemoData(conn);
                }
            }
        }

        private static void SeedDemoData(SQLiteConnection conn)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO Warehouses (Name, Address, IsActive) VALUES
                        ('Основной склад', 'ул. Складская, 1', 1),
                        ('Резервный склад', 'ул. Запасная, 5', 1),
                        ('Транзитный склад', 'пр. Логистический, 10', 0);
                    INSERT INTO Products (OfferId, Name, Price) VALUES
                        ('SKU-001', 'Наушники беспроводные', 2490),
                        ('SKU-002', 'Клавиатура механическая', 5490),
                        ('SKU-003', 'Мышь игровая', 1990),
                        ('SKU-004', 'Монитор 27 дюймов', 18990),
                        ('SKU-005', 'Веб-камера HD', 3290);
                    INSERT INTO Stocks (WarehouseId, ProductId, Quantity, Reserved) VALUES
                        (1, 1, 120, 15),
                        (1, 2, 45, 5),
                        (1, 3, 200, 30),
                        (2, 4, 12, 2),
                        (2, 5, 60, 8),
                        (1, 4, 8, 0);
                    INSERT INTO Orders (OrderNumber, OrderDate, Status, Total) VALUES
                        ('ORD-2024-001', '2024-12-01', 'Доставлен', 12450),
                        ('ORD-2024-002', '2024-12-05', 'В сборке', 5490),
                        ('ORD-2024-003', '2024-12-10', 'Новый', 3980);
                    INSERT INTO OrderItems (OrderId, ProductId, Quantity) VALUES
                        (1, 1, 5),
                        (2, 2, 1),
                        (3, 3, 2);";
                cmd.ExecuteNonQuery();
            }
        }

        // ===== СПРАВОЧНИКИ ДЛЯ COMBOBOX (маленькие, их можно грузить целиком) =====

        public static List<Warehouse> GetAllWarehousesForCombo()
        {
            var list = new List<Warehouse>();
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Name FROM Warehouses ORDER BY Name";
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(new Warehouse { Id = r.GetInt64(0), Name = r.GetString(1) });
                    }
                }
            }
            return list;
        }

        public static List<Product> GetAllProductsForCombo()
        {
            var list = new List<Product>();
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, OfferId, Name, Price FROM Products ORDER BY Name";
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(new Product
                            {
                                Id = r.GetInt64(0),
                                OfferId = r.GetString(1),
                                Name = r.GetString(2),
                                Price = (decimal)r.GetDouble(3)
                            });
                    }
                }
            }
            return list;
        }

        // ===== СКЛАДЫ С ПАГИНАЦИЕЙ И ПОИСКОМ В SQL =====

        public static PagedResult<Warehouse> GetWarehousesPage(string search, int page, int pageSize)
        {
            var result = new PagedResult<Warehouse> { Page = page, PageSize = pageSize };
            string where = "";
            if (!string.IsNullOrWhiteSpace(search))
                where = " WHERE Name LIKE @q OR Address LIKE @q ";

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                using (var ccmd = conn.CreateCommand())
                {
                    ccmd.CommandText = "SELECT COUNT(*) FROM Warehouses" + where;
                    if (where.Length > 0) ccmd.Parameters.AddWithValue("@q", "%" + search.Trim() + "%");
                    result.TotalCount = Convert.ToInt32(ccmd.ExecuteScalar());
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Name, Address, IsActive FROM Warehouses" + where +
                                      " ORDER BY Id LIMIT @limit OFFSET @offset";
                    if (where.Length > 0) cmd.Parameters.AddWithValue("@q", "%" + search.Trim() + "%");
                    cmd.Parameters.AddWithValue("@limit", pageSize);
                    cmd.Parameters.AddWithValue("@offset", (page - 1) * pageSize);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            result.Items.Add(new Warehouse
                            {
                                Id = r.GetInt64(0),
                                Name = r.GetString(1),
                                Address = r.IsDBNull(2) ? "" : r.GetString(2),
                                IsActive = r.GetInt64(3) == 1
                            });
                        }
                    }
                }
            }
            return result;
        }

        public static void AddWarehouse(string name, string address, bool isActive)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Warehouses (Name, Address, IsActive) VALUES (@n, @a, @i)";
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@a", address ?? "");
                    cmd.Parameters.AddWithValue("@i", isActive ? 1 : 0);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteWarehouse(long id)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Stocks WHERE WarehouseId = @id; DELETE FROM Warehouses WHERE Id = @id;";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ===== ТОВАРЫ С ПАГИНАЦИЕЙ И ПОИСКОМ В SQL =====

        public static PagedResult<Product> GetProductsPage(string search, int page, int pageSize)
        {
            var result = new PagedResult<Product> { Page = page, PageSize = pageSize };
            string where = "";
            if (!string.IsNullOrWhiteSpace(search))
                where = " WHERE OfferId LIKE @q OR Name LIKE @q ";

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                using (var ccmd = conn.CreateCommand())
                {
                    ccmd.CommandText = "SELECT COUNT(*) FROM Products" + where;
                    if (where.Length > 0) ccmd.Parameters.AddWithValue("@q", "%" + search.Trim() + "%");
                    result.TotalCount = Convert.ToInt32(ccmd.ExecuteScalar());
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, OfferId, Name, Price FROM Products" + where +
                                      " ORDER BY Id LIMIT @limit OFFSET @offset";
                    if (where.Length > 0) cmd.Parameters.AddWithValue("@q", "%" + search.Trim() + "%");
                    cmd.Parameters.AddWithValue("@limit", pageSize);
                    cmd.Parameters.AddWithValue("@offset", (page - 1) * pageSize);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            result.Items.Add(new Product
                            {
                                Id = r.GetInt64(0),
                                OfferId = r.GetString(1),
                                Name = r.GetString(2),
                                Price = (decimal)r.GetDouble(3)
                            });
                        }
                    }
                }
            }
            return result;
        }

        public static void AddProduct(string offerId, string name, decimal price)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Products (OfferId, Name, Price) VALUES (@o, @n, @p)";
                    cmd.Parameters.AddWithValue("@o", offerId);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@p", (double)price);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteProduct(long id)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Stocks WHERE ProductId = @id; DELETE FROM Products WHERE Id = @id;";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ===== ОСТАТКИ (не нужны пользователю, но пусть будут с пагинацией) =====

        public static PagedResult<Stock> GetStocksPage(int page, int pageSize)
        {
            var result = new PagedResult<Stock> { Page = page, PageSize = pageSize };
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var ccmd = conn.CreateCommand())
                {
                    ccmd.CommandText = "SELECT COUNT(*) FROM Stocks";
                    result.TotalCount = Convert.ToInt32(ccmd.ExecuteScalar());
                }
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT s.Id, s.WarehouseId, s.ProductId, s.Quantity, s.Reserved,
                               w.Name, p.Name, p.OfferId
                        FROM Stocks s
                        JOIN Warehouses w ON w.Id = s.WarehouseId
                        JOIN Products p ON p.Id = s.ProductId
                        ORDER BY s.Id
                        LIMIT @limit OFFSET @offset";
                    cmd.Parameters.AddWithValue("@limit", pageSize);
                    cmd.Parameters.AddWithValue("@offset", (page - 1) * pageSize);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            result.Items.Add(new Stock
                            {
                                Id = r.GetInt64(0),
                                WarehouseId = r.GetInt64(1),
                                ProductId = r.GetInt64(2),
                                Quantity = r.GetInt32(3),
                                Reserved = r.GetInt32(4),
                                WarehouseName = r.GetString(5),
                                ProductName = r.GetString(6),
                                OfferId = r.GetString(7)
                            });
                        }
                    }
                }
            }
            return result;
        }

        // ===== ДАШБОРД БЕЗ ЗАГРУЗКИ ВСЕЙ БАЗЫ =====

        public class DashboardStats
        {
            public int WarehouseCount { get; set; }
            public int ActiveWarehouseCount { get; set; }
            public int ProductCount { get; set; }
            public int TotalUnits { get; set; }
            public int TotalReserved { get; set; }
            public decimal TotalValue { get; set; }
        }

        public static DashboardStats GetDashboardStats()
        {
            var s = new DashboardStats();
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*), SUM(CASE WHEN IsActive=1 THEN 1 ELSE 0 END) FROM Warehouses";
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            s.WarehouseCount = r.GetInt32(0);
                            s.ActiveWarehouseCount = r.IsDBNull(1) ? 0 : r.GetInt32(1);
                        }
                    }
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM Products";
                    s.ProductCount = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COALESCE(SUM(Quantity),0), COALESCE(SUM(Reserved),0) FROM Stocks";
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            s.TotalUnits = r.GetInt32(0);
                            s.TotalReserved = r.GetInt32(1);
                        }
                    }
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT COALESCE(SUM(s.Quantity * p.Price), 0)
                        FROM Stocks s
                        JOIN Products p ON p.Id = s.ProductId";
                    object val = cmd.ExecuteScalar();
                    s.TotalValue = val == null || val == System.DBNull.Value
                        ? 0
                        : (decimal)Convert.ToDouble(val);
                }
            }
            return s;
        }

        public static List<WarehouseSummary> GetWarehouseSummaries()
        {
            var list = new List<WarehouseSummary>();
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT w.Id, w.Name, w.IsActive,
                               COUNT(s.Id),
                               COALESCE(SUM(s.Quantity), 0),
                               COALESCE(SUM(s.Quantity * p.Price), 0)
                        FROM Warehouses w
                        LEFT JOIN Stocks s ON s.WarehouseId = w.Id
                        LEFT JOIN Products p ON p.Id = s.ProductId
                        GROUP BY w.Id
                        ORDER BY w.Id";
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new WarehouseSummary
                            {
                                WarehouseId = r.GetInt64(0),
                                WarehouseName = r.GetString(1),
                                IsActive = r.GetInt64(2) == 1,
                                ProductCount = r.GetInt32(3),
                                TotalQuantity = r.GetInt32(4),
                                TotalValue = (decimal)r.GetDouble(5)
                            });
                        }
                    }
                }
            }
            return list;
        }

        // ===== ЗАКАЗЫ С ПАГИНАЦИЕЙ И ПОИСКОМ В SQL =====

        public static PagedResult<Order> GetOrdersPage(string search, int page, int pageSize)
        {
            var result = new PagedResult<Order> { Page = page, PageSize = pageSize };
            string where = "";
            if (!string.IsNullOrWhiteSpace(search))
                where = " WHERE o.OrderNumber LIKE @q OR o.Status LIKE @q ";

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                using (var ccmd = conn.CreateCommand())
                {
                    ccmd.CommandText = "SELECT COUNT(*) FROM Orders o" + where;
                    if (where.Length > 0) ccmd.Parameters.AddWithValue("@q", "%" + search.Trim() + "%");
                    result.TotalCount = Convert.ToInt32(ccmd.ExecuteScalar());
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT o.Id, o.OrderNumber, o.OrderDate, o.Status, o.Total,
                               COALESCE(GROUP_CONCAT(p.Name || ' x' || oi.Quantity, ', '), '')
                        FROM Orders o
                        LEFT JOIN OrderItems oi ON oi.OrderId = o.Id
                        LEFT JOIN Products p ON p.Id = oi.ProductId" + where + @"
                        GROUP BY o.Id
                        ORDER BY o.Id DESC
                        LIMIT @limit OFFSET @offset";
                    if (where.Length > 0) cmd.Parameters.AddWithValue("@q", "%" + search.Trim() + "%");
                    cmd.Parameters.AddWithValue("@limit", pageSize);
                    cmd.Parameters.AddWithValue("@offset", (page - 1) * pageSize);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            result.Items.Add(new Order
                            {
                                Id = r.GetInt64(0),
                                OrderNumber = r.GetString(1),
                                OrderDate = r.GetString(2),
                                Status = r.GetString(3),
                                Total = (decimal)r.GetDouble(4),
                                ItemsSummary = r.IsDBNull(5) ? "" : r.GetString(5)
                            });
                        }
                    }
                }
            }
            return result;
        }

        public static void AddOrder(string orderNumber, string orderDate,
                                    string status, long productId, int quantity)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                decimal price = 0;
                using (var pcmd = conn.CreateCommand())
                {
                    pcmd.CommandText = "SELECT Price FROM Products WHERE Id = @id";
                    pcmd.Parameters.AddWithValue("@id", productId);
                    object val = pcmd.ExecuteScalar();
                    if (val != null && val != System.DBNull.Value)
                        price = (decimal)Convert.ToDouble(val);
                }

                decimal total = price * quantity;

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO Orders (OrderNumber, OrderDate, Status, Total)
                        VALUES (@n, @d, @s, @t);
                        SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("@n", orderNumber);
                    cmd.Parameters.AddWithValue("@d", orderDate);
                    cmd.Parameters.AddWithValue("@s", status);
                    cmd.Parameters.AddWithValue("@t", (double)total);
                    long orderId = (long)cmd.ExecuteScalar();

                    using (var icmd = conn.CreateCommand())
                    {
                        icmd.CommandText = @"
                            INSERT INTO OrderItems (OrderId, ProductId, Quantity)
                            VALUES (@o, @p, @q)";
                        icmd.Parameters.AddWithValue("@o", orderId);
                        icmd.Parameters.AddWithValue("@p", productId);
                        icmd.Parameters.AddWithValue("@q", quantity);
                        icmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public static void UpdateOrderStatus(long orderId, string newStatus)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE Orders SET Status = @s WHERE Id = @id";
                    cmd.Parameters.AddWithValue("@s", newStatus);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteOrder(long id)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        DELETE FROM OrderItems WHERE OrderId = @id;
                        DELETE FROM Orders WHERE Id = @id;";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ===== ВИТРИНА И ОСТАТКИ ДЛЯ КЛИЕНТА =====

        /// <summary>Получить список всех товаров с суммарным свободным остатком</summary>
        public static List<ProductOnSale> GetProductsOnSale()
        {
            var list = new List<ProductOnSale>();
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT p.Id, p.OfferId, p.Name, p.Price,
                               COALESCE(SUM(s.Quantity - s.Reserved), 0) AS FreeStock,
                               COALESCE(SUM(s.Quantity), 0) AS TotalStock
                        FROM Products p
                        LEFT JOIN Stocks s ON s.ProductId = p.Id
                        GROUP BY p.Id
                        ORDER BY p.Name";
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new ProductOnSale
                            {
                                ProductId = r.GetInt64(0),
                                OfferId = r.GetString(1),
                                Name = r.GetString(2),
                                Price = (decimal)r.GetDouble(3),
                                FreeStock = r.GetInt32(4),
                                TotalStock = r.GetInt32(5)
                            });
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>Проверить, сколько свободно товара на складе (для валидации)</summary>
        public static int GetFreeStockByProduct(long productId)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT COALESCE(SUM(Quantity - Reserved), 0)
                        FROM Stocks WHERE ProductId = @p";
                    cmd.Parameters.AddWithValue("@p", productId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>Оформить заказ клиента: проверить остаток, списать со склада, создать заказ</summary>
        public static string PlaceClientOrder(List<CartItem> cart, string clientName)
        {
            if (cart == null || cart.Count == 0)
                return "Корзина пуста";

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Проверка наличия
                        foreach (var item in cart)
                        {
                            using (var chk = conn.CreateCommand())
                            {
                                chk.Transaction = tx;
                                chk.CommandText = @"
                                    SELECT COALESCE(SUM(Quantity - Reserved), 0)
                                    FROM Stocks WHERE ProductId = @p";
                                chk.Parameters.AddWithValue("@p", item.Product.ProductId);
                                int free = Convert.ToInt32(chk.ExecuteScalar());
                                if (free < item.Quantity)
                                    return "Недостаточно товара «" + item.Product.Name +
                                           "»: доступно " + free + ", запрошено " + item.Quantity;
                            }
                        }

                        // 2. Создаём заказ
                        string orderNumber = "ORD-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                        string orderDate = DateTime.Now.ToString("yyyy-MM-dd");
                        decimal total = 0;
                        foreach (var item in cart)
                            total += item.Product.Price * item.Quantity;

                        long orderId;
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = @"
                                INSERT INTO Orders (OrderNumber, OrderDate, Status, Total)
                                VALUES (@n, @d, 'Новый', @t);
                                SELECT last_insert_rowid();";
                            cmd.Parameters.AddWithValue("@n", orderNumber);
                            cmd.Parameters.AddWithValue("@d", orderDate);
                            cmd.Parameters.AddWithValue("@t", (double)total);
                            orderId = (long)cmd.ExecuteScalar();
                        }

                        // 3. Позиции и списание со склада (резервируем)
                        foreach (var item in cart)
                        {
                            using (var icmd = conn.CreateCommand())
                            {
                                icmd.Transaction = tx;
                                icmd.CommandText = @"
                                    INSERT INTO OrderItems (OrderId, ProductId, Quantity)
                                    VALUES (@o, @p, @q)";
                                icmd.Parameters.AddWithValue("@o", orderId);
                                icmd.Parameters.AddWithValue("@p", item.Product.ProductId);
                                icmd.Parameters.AddWithValue("@q", item.Quantity);
                                icmd.ExecuteNonQuery();
                            }

                            // Списываем со складов (увеличиваем Reserved на нужное количество)
                            int toReserve = item.Quantity;
                            var stocks = new List<long>();
                            using (var scmd = conn.CreateCommand())
                            {
                                scmd.Transaction = tx;
                                scmd.CommandText = @"
                                    SELECT Id, Quantity - Reserved AS Free
                                    FROM Stocks
                                    WHERE ProductId = @p AND Quantity - Reserved > 0
                                    ORDER BY Id";
                                scmd.Parameters.AddWithValue("@p", item.Product.ProductId);
                                using (var r = scmd.ExecuteReader())
                                {
                                    while (r.Read())
                                        stocks.Add(r.GetInt64(0));
                                }
                            }

                            foreach (var stockId in stocks)
                            {
                                if (toReserve <= 0) break;
                                using (var ucmd = conn.CreateCommand())
                                {
                                    ucmd.Transaction = tx;
                                    ucmd.CommandText = @"
                                        UPDATE Stocks
                                        SET Reserved = MIN(Quantity, Reserved + @q)
                                        WHERE Id = @id";
                                    ucmd.Parameters.AddWithValue("@q", toReserve);
                                    ucmd.Parameters.AddWithValue("@id", stockId);
                                    ucmd.ExecuteNonQuery();
                                }
                                toReserve = 0; // для упрощения списываем с первого подходящего склада
                            }
                        }

                        tx.Commit();
                        return null; // успех
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        return "Ошибка при оформлении заказа: " + ex.Message;
                    }
                }
            }
        }
    
            /// <summary>Сменить статус заказа с пересчётом остатков на складе.</summary>
        public static void UpdateOrderStatusWithStock(long orderId, string newStatus)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        string oldStatus = "";
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = "SELECT Status FROM Orders WHERE Id = @id";
                            cmd.Parameters.AddWithValue("@id", orderId);
                            object v = cmd.ExecuteScalar();
                            if (v == null) return;
                            oldStatus = v.ToString();
                        }

                        if (oldStatus == newStatus) return;

                        var items = new List<OrderItem>();
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = "SELECT Id, OrderId, ProductId, Quantity FROM OrderItems WHERE OrderId = @id";
                            cmd.Parameters.AddWithValue("@id", orderId);
                            using (var r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                    items.Add(new OrderItem
                                    {
                                        Id = r.GetInt64(0),
                                        OrderId = r.GetInt64(1),
                                        ProductId = r.GetInt64(2),
                                        Quantity = r.GetInt32(3)
                                    });
                            }
                        }

                        // Доставлен: списать товар со склада (Quantity и Reserved уменьшаются)
                        if (newStatus == "Доставлен" && oldStatus != "Доставлен")
                        {
                            foreach (var item in items)
                            {
                                using (var u = conn.CreateCommand())
                                {
                                    u.Transaction = tx;
                                    u.CommandText = @"
                                        UPDATE Stocks
                                        SET Quantity = MAX(0, Quantity - @q),
                                            Reserved = MAX(0, Reserved - @q)
                                        WHERE ProductId = @p AND Reserved >= @q
                                        LIMIT 1";
                                    // Примечание: LIMIT в UPDATE не работает в старых SQLite,
                                    // поэтому обновляем одну строку через Id
                                    u.CommandText = @"
                                        UPDATE Stocks
                                        SET Quantity = MAX(0, Quantity - @q),
                                            Reserved = MAX(0, Reserved - @q)
                                        WHERE Id = (
                                            SELECT Id FROM Stocks
                                            WHERE ProductId = @p AND Reserved >= @q
                                            ORDER BY Id LIMIT 1
                                        )";
                                    u.Parameters.AddWithValue("@q", item.Quantity);
                                    u.Parameters.AddWithValue("@p", item.ProductId);
                                    u.ExecuteNonQuery();
                                }
                            }
                        }
                        // Отменён: вернуть товар на склад
                        else if (newStatus == "Отменён" && oldStatus != "Отменён")
                        {
                            foreach (var item in items)
                            {
                                using (var u = conn.CreateCommand())
                                {
                                    u.Transaction = tx;
                                    if (oldStatus == "Доставлен")
                                    {
                                        // Был доставлен — возвращаем и Quantity, и Reserved
                                        u.CommandText = @"
                                            UPDATE Stocks
                                            SET Quantity = Quantity + @q
                                            WHERE Id = (
                                                SELECT Id FROM Stocks
                                                WHERE ProductId = @p
                                                ORDER BY Id LIMIT 1
                                            )";
                                    }
                                    else
                                    {
                                        // Был в резерве (Новый, В сборке, Отправлен) — снимаем только резерв
                                        u.CommandText = @"
                                            UPDATE Stocks
                                            SET Reserved = MAX(0, Reserved - @q)
                                            WHERE Id = (
                                                SELECT Id FROM Stocks
                                                WHERE ProductId = @p AND Reserved >= @q
                                                ORDER BY Id LIMIT 1
                                            )";
                                    }
                                    u.Parameters.AddWithValue("@q", item.Quantity);
                                    u.Parameters.AddWithValue("@p", item.ProductId);
                                    u.ExecuteNonQuery();
                                }
                            }
                        }

                        using (var upd = conn.CreateCommand())
                        {
                            upd.Transaction = tx;
                            upd.CommandText = "UPDATE Orders SET Status = @s WHERE Id = @id";
                            upd.Parameters.AddWithValue("@s", newStatus);
                            upd.Parameters.AddWithValue("@id", orderId);
                            upd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>Добавить остаток товара на выбранный склад.</summary>
        public static void AddStockForWarehouse(long warehouseId, long productId, int quantity)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO Stocks (WarehouseId, ProductId, Quantity, Reserved)
                        VALUES (@w, @p, @q, 0)
                        ON CONFLICT(WarehouseId, ProductId) DO UPDATE SET
                            Quantity = Quantity + excluded.Quantity";
                    cmd.Parameters.AddWithValue("@w", warehouseId);
                    cmd.Parameters.AddWithValue("@p", productId);
                    cmd.Parameters.AddWithValue("@q", quantity);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}