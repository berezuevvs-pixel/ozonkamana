using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using OzonWarehouseApp.Data;
using OzonWarehouseApp.Models;

namespace OzonWarehouseApp
{
    public partial class MainWindow : Window
    {
        private const int PageSize = 25;

        private int _warehousePage = 1;
        private int _productPage = 1;
        private int _orderPage = 1;

        private PagedResult<Warehouse> _warehousesPage = new PagedResult<Warehouse>();
        private PagedResult<Product> _productsPage = new PagedResult<Product>();
        private PagedResult<Order> _ordersPage = new PagedResult<Order>();

        private List<Product> _productCombo = new List<Product>();

        public MainWindow()
        {
            InitializeComponent();
            try
            {
                Database.Initialize();
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка инициализации базы: " + ex.Message);
            }
        }

        private void LoadAll()
        {
            _productCombo = Database.GetAllProductsForCombo();

            if (CmbNewOrderStatus.Items.Count == 0)
            {
                CmbNewOrderStatus.Items.Add("Новый");
                CmbNewOrderStatus.Items.Add("В сборке");
                CmbNewOrderStatus.Items.Add("Отправлен");
                CmbNewOrderStatus.Items.Add("Доставлен");
                CmbNewOrderStatus.Items.Add("Отменён");
                CmbNewOrderStatus.SelectedIndex = 0;
            }

            LoadWarehousesPage();
            LoadProductsPage();
            LoadOrdersPage();
            RefreshDashboard();
        }

        private void LoadWarehousesPage()
        {
            _warehousesPage = Database.GetWarehousesPage(TxtSearchWarehouse.Text, _warehousePage, PageSize);
            if (_warehousePage > _warehousesPage.TotalPages && _warehousesPage.TotalPages > 0)
            {
                _warehousePage = _warehousesPage.TotalPages;
                _warehousesPage = Database.GetWarehousesPage(TxtSearchWarehouse.Text, _warehousePage, PageSize);
            }
            GridWarehouses.ItemsSource = _warehousesPage.Items;
            LblWarehousePage.Text = "Стр. " + _warehousePage + " из " + Math.Max(1, _warehousesPage.TotalPages) +
                                    " (всего " + _warehousesPage.TotalCount + ")";
        }

        private void LoadProductsPage()
        {
            _productsPage = Database.GetProductsPage(TxtSearchProduct.Text, _productPage, PageSize);
            if (_productPage > _productsPage.TotalPages && _productsPage.TotalPages > 0)
            {
                _productPage = _productsPage.TotalPages;
                _productsPage = Database.GetProductsPage(TxtSearchProduct.Text, _productPage, PageSize);
            }
            GridProducts.ItemsSource = _productsPage.Items;
            LblProductPage.Text = "Стр. " + _productPage + " из " + Math.Max(1, _productsPage.TotalPages) +
                                  " (всего " + _productsPage.TotalCount + ")";
        }

        private void LoadOrdersPage()
        {
            _ordersPage = Database.GetOrdersPage(TxtSearchOrder.Text, _orderPage, PageSize);
            if (_orderPage > _ordersPage.TotalPages && _ordersPage.TotalPages > 0)
            {
                _orderPage = _ordersPage.TotalPages;
                _ordersPage = Database.GetOrdersPage(TxtSearchOrder.Text, _orderPage, PageSize);
            }
            GridOrders.ItemsSource = _ordersPage.Items;
            LblOrderPage.Text = "Стр. " + _orderPage + " из " + Math.Max(1, _ordersPage.TotalPages) +
                                " (всего " + _ordersPage.TotalCount + ")";
        }

        private void RefreshDashboard()
        {
            Database.DashboardStats stats = Database.GetDashboardStats();

            StatWarehouses.Text = stats.WarehouseCount.ToString();
            StatWarehousesActive.Text = "активных " + stats.ActiveWarehouseCount;
            StatProducts.Text = stats.ProductCount.ToString();
            StatUnits.Text = stats.TotalUnits.ToString();
            StatReserved.Text = "в резерве " + stats.TotalReserved;
            StatValue.Text = stats.TotalValue.ToString("N0") + " ₽";

            GridSummary.ItemsSource = Database.GetWarehouseSummaries();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAll();
            TxtLog.Text = "Данные обновлены";
        }

        // ===== ПОИСК =====

        private void TxtSearchWarehouse_TextChanged(object sender, TextChangedEventArgs e)
        {
            _warehousePage = 1;
            LoadWarehousesPage();
        }

        private void TxtSearchProduct_TextChanged(object sender, TextChangedEventArgs e)
        {
            _productPage = 1;
            LoadProductsPage();
        }

        private void TxtSearchOrder_TextChanged(object sender, TextChangedEventArgs e)
        {
            _orderPage = 1;
            LoadOrdersPage();
        }

        // ===== ПАГИНАЦИЯ =====

        private void BtnWarehousePrev_Click(object sender, RoutedEventArgs e)
        {
            if (_warehousePage > 1) { _warehousePage--; LoadWarehousesPage(); }
        }
        private void BtnWarehouseNext_Click(object sender, RoutedEventArgs e)
        {
            if (_warehousePage < _warehousesPage.TotalPages) { _warehousePage++; LoadWarehousesPage(); }
        }

        private void BtnProductPrev_Click(object sender, RoutedEventArgs e)
        {
            if (_productPage > 1) { _productPage--; LoadProductsPage(); }
        }
        private void BtnProductNext_Click(object sender, RoutedEventArgs e)
        {
            if (_productPage < _productsPage.TotalPages) { _productPage++; LoadProductsPage(); }
        }

        private void BtnOrderPrev_Click(object sender, RoutedEventArgs e)
        {
            if (_orderPage > 1) { _orderPage--; LoadOrdersPage(); }
        }
        private void BtnOrderNext_Click(object sender, RoutedEventArgs e)
        {
            if (_orderPage < _ordersPage.TotalPages) { _orderPage++; LoadOrdersPage(); }
        }

        // ===== СКЛАДЫ =====

        private void BtnAddWarehouse_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new AddWarehouseWindow();
            dlg.Owner = this;
            if (dlg.ShowDialog() != true) return;

            Database.AddWarehouse(dlg.WarehouseName, dlg.WarehouseAddress, true);
            _warehousePage = 1;
            LoadWarehousesPage();
            RefreshDashboard();
            TxtLog.Text = "Склад добавлен";
        }

        private void BtnDeleteWarehouse_Click(object sender, RoutedEventArgs e)
        {
            Warehouse w = GridWarehouses.SelectedItem as Warehouse;
            if (w == null)
            {
                TxtLog.Text = "Выберите склад в таблице";
                return;
            }
            MessageBoxResult ok = MessageBox.Show(
                "Удалить склад «" + w.Name + "» и все его остатки?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (ok != MessageBoxResult.Yes) return;

            Database.DeleteWarehouse(w.Id);
            LoadWarehousesPage();
            RefreshDashboard();
            TxtLog.Text = "Склад «" + w.Name + "» удалён";
        }

        // ===== ТОВАРЫ =====

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var warehouses = Database.GetAllWarehousesForCombo();
            var dlg = new AddProductWindow(warehouses);
            dlg.Owner = this;
            if (dlg.ShowDialog() != true) return;

            try
            {
                Database.AddProduct(dlg.OfferId, dlg.ProductName, dlg.Price);
                var products = Database.GetAllProductsForCombo();
                Product created = null;
                foreach (var p in products)
                {
                    if (p.OfferId == dlg.OfferId) { created = p; break; }
                }
                if (created != null && dlg.InitialQuantity > 0)
                    Database.AddStockForWarehouse(dlg.WarehouseId, created.Id, dlg.InitialQuantity);

                _productPage = 1;
                LoadProductsPage();
                RefreshDashboard();
                TxtLog.Text = "Товар добавлен";
            }
            catch (Exception ex)
            {
                TxtLog.Text = "Ошибка: " + ex.Message;
            }
        }
        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            Product p = GridProducts.SelectedItem as Product;
            if (p == null)
            {
                TxtLog.Text = "Выберите товар в таблице";
                return;
            }
            MessageBoxResult ok = MessageBox.Show(
                "Удалить товар «" + p.Name + "» и все его остатки?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (ok != MessageBoxResult.Yes) return;

            Database.DeleteProduct(p.Id);
            _productCombo = Database.GetAllProductsForCombo();
            LoadProductsPage();
            RefreshDashboard();
            TxtLog.Text = "Товар «" + p.Name + "» удалён";
        }

        // ===== ЗАКАЗЫ =====

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            var products = Database.GetAllProductsForCombo();
            if (products.Count == 0)
            {
                TxtLog.Text = "Сначала добавьте хотя бы один товар";
                return;
            }

            var dlg = new AddOrderWindow(products);
            dlg.Owner = this;
            if (dlg.ShowDialog() != true) return;

            try
            {
                Database.AddOrder(dlg.OrderNumber, dlg.OrderDate, dlg.Status, dlg.ProductId, dlg.Quantity);
                _orderPage = 1;
                LoadOrdersPage();
                TxtLog.Text = "Заказ добавлен";
            }
            catch (Exception ex)
            {
                TxtLog.Text = "Ошибка: " + ex.Message;
            }
        }

        private void BtnChangeOrderStatus_Click(object sender, RoutedEventArgs e)
        {
            Order o = GridOrders.SelectedItem as Order;
            if (o == null)
            {
                TxtLog.Text = "Выберите заказ в таблице";
                return;
            }
            if (CmbNewOrderStatus.SelectedItem == null)
            {
                TxtLog.Text = "Выберите статус в выпадающем списке";
                return;
            }

            string newStatus = CmbNewOrderStatus.SelectedItem.ToString();
            Database.UpdateOrderStatusWithStock(o.Id, newStatus);
            LoadOrdersPage();
            RefreshDashboard();
            TxtLog.Text = "Статус заказа " + o.OrderNumber + " изменён на " + newStatus;
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            Order o = GridOrders.SelectedItem as Order;
            if (o == null)
            {
                TxtLog.Text = "Выберите заказ в таблице";
                return;
            }
            MessageBoxResult ok = MessageBox.Show(
                "Удалить заказ «" + o.OrderNumber + "» и все его позиции?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (ok != MessageBoxResult.Yes) return;

            Database.DeleteOrder(o.Id);
            LoadOrdersPage();
            TxtLog.Text = "Заказ «" + o.OrderNumber + "» удалён";
        }

        // ===== ЭКСПОРТ CSV =====

        private void BtnExportCsv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string file = "ozon_export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                var sb = new StringBuilder();

                sb.AppendLine("=== СКЛАДЫ ===");
                sb.AppendLine("ID;Название;Адрес;Активен");
                PagedResult<Warehouse> allW = Database.GetWarehousesPage("", 1, int.MaxValue);
                foreach (var w in allW.Items)
                {
                    sb.AppendLine(w.Id + ";" + w.Name + ";" + w.Address + ";" +
                                  (w.IsActive ? "да" : "нет"));
                }

                sb.AppendLine();
                sb.AppendLine("=== ТОВАРЫ ===");
                sb.AppendLine("ID;Артикул;Название;Цена");
                PagedResult<Product> allP = Database.GetProductsPage("", 1, int.MaxValue);
                foreach (var p in allP.Items)
                {
                    sb.AppendLine(p.Id + ";" + p.OfferId + ";" + p.Name + ";" + p.Price);
                }

                sb.AppendLine();
                sb.AppendLine("=== ЗАКАЗЫ ===");
                sb.AppendLine("ID;Номер;Дата;Статус;Сумма;Состав");
                PagedResult<Order> allO = Database.GetOrdersPage("", 1, int.MaxValue);
                foreach (var o in allO.Items)
                {
                    sb.AppendLine(o.Id + ";" + o.OrderNumber + ";" + o.OrderDate + ";" +
                                  o.Status + ";" + o.Total + ";" + o.ItemsSummary);
                }

                sb.AppendLine();
                sb.AppendLine("=== СВОДКА ПО СКЛАДАМ ===");
                sb.AppendLine("Склад;Товаров;Единиц;Стоимость");
                List<WarehouseSummary> summaries = Database.GetWarehouseSummaries();
                foreach (var s in summaries)
                {
                    sb.AppendLine(s.WarehouseName + ";" + s.ProductCount + ";" +
                                  s.TotalQuantity + ";" + s.TotalValue);
                }

                File.WriteAllText(file, sb.ToString(), new UTF8Encoding(true));
                TxtLog.Text = "Экспорт сохранён: " + file;
            }
            catch (Exception ex)
            {
                TxtLog.Text = "Ошибка экспорта: " + ex.Message;
            }
        }

        private void BtnOpenClientWindow_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new ClientWindow();
            wnd.Owner = this;
            wnd.ShowDialog();
            // После закрытия окна клиента обновляем данные на дашборде и вкладках
            LoadAll();
        }
    }
}