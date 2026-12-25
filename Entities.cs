using System.Collections.Generic;

namespace OzonWarehouseApp.Models
{
    public class Warehouse
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

    public class Product
    {
        public long Id { get; set; }
        public string OfferId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class Stock
    {
        public long Id { get; set; }
        public long WarehouseId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public int Reserved { get; set; }
        public int Free => Quantity - Reserved;

        public string WarehouseName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string OfferId { get; set; } = string.Empty;
    }

    public class WarehouseSummary
    {
        public long WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int ProductCount { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalValue { get; set; }
        public bool IsActive { get; set; }
    }

    public class Order
    {
        public long Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string OrderDate { get; set; } = string.Empty;
        public string Status { get; set; } = "Новый";
        public decimal Total { get; set; }
        public string ItemsSummary { get; set; } = string.Empty;
        public long WarehouseId { get; set; }
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages
        {
            get
            {
                if (PageSize <= 0) return 0;
                return (TotalCount + PageSize - 1) / PageSize;
            }
        }
    }
    public class ProductOnSale
    {
        public long ProductId { get; set; }
        public string OfferId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int FreeStock { get; set; } // доступно для продажи (Quantity - Reserved)
        public int TotalStock { get; set; } // всего на складах
    }

    public class CartItem
    {
        public ProductOnSale Product { get; set; }
        public int Quantity { get; set; }
    }
    public class OrderItem
    {
        public long Id { get; set; }
        public long OrderId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
    }
}