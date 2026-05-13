using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutopartsSystem
{
    public class MainForm : Form
    {
        private readonly TabControl tabs = new TabControl();

        private readonly DataGridView suppliersGrid = new DataGridView();
        private readonly TextBox supplierNameBox = new TextBox();
        private readonly TextBox supplierAddressBox = new TextBox();
        private readonly TextBox supplierPhoneBox = new TextBox();

        private readonly DataGridView partsGrid = new DataGridView();
        private readonly TextBox partNameBox = new TextBox();
        private readonly TextBox partArticleBox = new TextBox();

        private readonly DataGridView suppliedPartsGrid = new DataGridView();
        private readonly ComboBox suppliedSupplierBox = new ComboBox();
        private readonly ComboBox suppliedPartBox = new ComboBox();
        private readonly NumericUpDown suppliedPriceBox = new NumericUpDown();
        private readonly DateTimePicker suppliedStartDatePicker = new DateTimePicker();

        private readonly DataGridView purchasesGrid = new DataGridView();
        private readonly ComboBox purchaseSupplierBox = new ComboBox();
        private readonly ComboBox purchasePartBox = new ComboBox();
        private readonly DateTimePicker purchaseDatePicker = new DateTimePicker();
        private readonly NumericUpDown purchaseQuantityBox = new NumericUpDown();

        private readonly DataGridView priceHistoryGrid = new DataGridView();
        private readonly ComboBox priceSupplierBox = new ComboBox();
        private readonly ComboBox pricePartBox = new ComboBox();
        private readonly NumericUpDown newPriceBox = new NumericUpDown();
        private readonly DateTimePicker notificationDatePicker = new DateTimePicker();
        private readonly DateTimePicker priceStartDatePicker = new DateTimePicker();

        public MainForm()
        {
            Text = "Информационная система учета автозапчастей";
            Width = 1100;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;

            DataStore.Load();

            tabs.Dock = DockStyle.Fill;
            Controls.Add(tabs);

            CreateSuppliersTab();
            CreatePartsTab();
            CreateSuppliedPartsTab();
            CreatePurchasesTab();
            CreatePriceHistoryTab();

            RefreshAll();
        }

        private void CreateSuppliersTab()
        {
            var page = new TabPage("Поставщики");
            tabs.TabPages.Add(page);

            suppliersGrid.Dock = DockStyle.Top;
            suppliersGrid.Height = 350;
            suppliersGrid.ReadOnly = true;
            suppliersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            page.Controls.Add(suppliersGrid);

            int y = 370;

            AddLabel(page, "Название:", 20, y);
            supplierNameBox.SetBounds(200, y, 250, 25);
            page.Controls.Add(supplierNameBox);

            y += 35;
            AddLabel(page, "Адрес:", 20, y);
            supplierAddressBox.SetBounds(200, y, 250, 25);
            page.Controls.Add(supplierAddressBox);

            y += 35;
            AddLabel(page, "Телефон:", 20, y);
            supplierPhoneBox.SetBounds(200, y, 250, 25);
            page.Controls.Add(supplierPhoneBox);

            y += 45;
            var addButton = new Button();
            addButton.Text = "Добавить поставщика";
            addButton.SetBounds(200, y, 250, 35);
            addButton.Click += AddSupplier;
            page.Controls.Add(addButton);

            var clearButton = new Button();
            clearButton.Text = "Очистить все данные";
            clearButton.SetBounds(470, y, 250, 35);
            clearButton.Click += ClearAllData;
            page.Controls.Add(clearButton);
        }

        private void CreatePartsTab()
        {
            var page = new TabPage("Детали");
            tabs.TabPages.Add(page);

            partsGrid.Dock = DockStyle.Top;
            partsGrid.Height = 350;
            partsGrid.ReadOnly = true;
            partsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            page.Controls.Add(partsGrid);

            int y = 370;

            AddLabel(page, "Наименование:", 20, y);
            partNameBox.SetBounds(200, y, 250, 25);
            page.Controls.Add(partNameBox);

            y += 35;
            AddLabel(page, "Артикул:", 20, y);
            partArticleBox.SetBounds(200, y, 250, 25);
            page.Controls.Add(partArticleBox);

            y += 45;
            var addButton = new Button();
            addButton.Text = "Добавить деталь";
            addButton.SetBounds(200, y, 250, 35);
            addButton.Click += AddPart;
            page.Controls.Add(addButton);
        }

        private void CreateSuppliedPartsTab()
        {
            var page = new TabPage("Поставляемые детали");
            tabs.TabPages.Add(page);

            suppliedPartsGrid.Dock = DockStyle.Top;
            suppliedPartsGrid.Height = 350;
            suppliedPartsGrid.ReadOnly = true;
            suppliedPartsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            page.Controls.Add(suppliedPartsGrid);

            int y = 370;

            AddLabel(page, "Поставщик:", 20, y);
            suppliedSupplierBox.SetBounds(200, y, 300, 25);
            page.Controls.Add(suppliedSupplierBox);

            y += 35;
            AddLabel(page, "Деталь:", 20, y);
            suppliedPartBox.SetBounds(200, y, 300, 25);
            page.Controls.Add(suppliedPartBox);

            y += 35;
            AddLabel(page, "Текущая цена:", 20, y);
            suppliedPriceBox.SetBounds(200, y, 300, 25);
            suppliedPriceBox.Maximum = 100000000;
            suppliedPriceBox.DecimalPlaces = 2;
            page.Controls.Add(suppliedPriceBox);

            y += 35;
            AddLabel(page, "Дата начала цены:", 20, y);
            suppliedStartDatePicker.SetBounds(200, y, 300, 25);
            page.Controls.Add(suppliedStartDatePicker);

            y += 45;
            var addButton = new Button();
            addButton.Text = "Добавить поставляемую деталь";
            addButton.SetBounds(200, y, 300, 35);
            addButton.Click += AddSuppliedPart;
            page.Controls.Add(addButton);
        }

        private void CreatePurchasesTab()
        {
            var page = new TabPage("Закупки");
            tabs.TabPages.Add(page);

            purchasesGrid.Dock = DockStyle.Top;
            purchasesGrid.Height = 350;
            purchasesGrid.ReadOnly = true;
            purchasesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            page.Controls.Add(purchasesGrid);

            int y = 370;

            AddLabel(page, "Поставщик:", 20, y);
            purchaseSupplierBox.SetBounds(200, y, 300, 25);
            purchaseSupplierBox.SelectedIndexChanged += (s, e) => RefreshPurchaseParts();
            page.Controls.Add(purchaseSupplierBox);

            y += 35;
            AddLabel(page, "Деталь:", 20, y);
            purchasePartBox.SetBounds(200, y, 300, 25);
            page.Controls.Add(purchasePartBox);

            y += 35;
            AddLabel(page, "Дата закупки:", 20, y);
            purchaseDatePicker.SetBounds(200, y, 300, 25);
            page.Controls.Add(purchaseDatePicker);

            y += 35;
            AddLabel(page, "Количество:", 20, y);
            purchaseQuantityBox.SetBounds(200, y, 300, 25);
            purchaseQuantityBox.Minimum = 1;
            purchaseQuantityBox.Maximum = 100000;
            page.Controls.Add(purchaseQuantityBox);

            y += 45;
            var addButton = new Button();
            addButton.Text = "Зарегистрировать закупку";
            addButton.SetBounds(200, y, 300, 35);
            addButton.Click += AddPurchase;
            page.Controls.Add(addButton);
        }

        private void CreatePriceHistoryTab()
        {
            var page = new TabPage("История цен");
            tabs.TabPages.Add(page);

            priceHistoryGrid.Dock = DockStyle.Top;
            priceHistoryGrid.Height = 350;
            priceHistoryGrid.ReadOnly = true;
            priceHistoryGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            page.Controls.Add(priceHistoryGrid);

            int y = 370;

            AddLabel(page, "Поставщик:", 20, y);
            priceSupplierBox.SetBounds(200, y, 300, 25);
            priceSupplierBox.SelectedIndexChanged += (s, e) =>
            {
                RefreshPriceParts();
                RefreshPriceHistoryGrid();
            };
            page.Controls.Add(priceSupplierBox);

            y += 35;
            AddLabel(page, "Деталь:", 20, y);
            pricePartBox.SetBounds(200, y, 300, 25);
            pricePartBox.SelectedIndexChanged += (s, e) => RefreshPriceHistoryGrid();
            page.Controls.Add(pricePartBox);

            y += 35;
            AddLabel(page, "Новая цена:", 20, y);
            newPriceBox.SetBounds(200, y, 300, 25);
            newPriceBox.Maximum = 100000000;
            newPriceBox.DecimalPlaces = 2;
            page.Controls.Add(newPriceBox);

            y += 35;
            AddLabel(page, "Дата уведомления:", 20, y);
            notificationDatePicker.SetBounds(200, y, 300, 25);
            page.Controls.Add(notificationDatePicker);

            y += 35;
            AddLabel(page, "Дата начала действия:", 20, y);
            priceStartDatePicker.SetBounds(200, y, 300, 25);
            page.Controls.Add(priceStartDatePicker);

            y += 45;
            var addButton = new Button();
            addButton.Text = "Добавить изменение цены";
            addButton.SetBounds(200, y, 300, 35);
            addButton.Click += AddPriceChange;
            page.Controls.Add(addButton);
        }

        private void AddSupplier(object? sender, EventArgs e)
        {
            string name = supplierNameBox.Text.Trim();
            string address = supplierAddressBox.Text.Trim();
            string phone = supplierPhoneBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Заполните все поля поставщика");
                return;
            }

            var supplier = new Supplier
            {
                Id = DataStore.GetNextSupplierId(),
                Name = name,
                Address = address,
                Phone = phone
            };

            DataStore.Data.Suppliers.Add(supplier);
            DataStore.Save();

            supplierNameBox.Clear();
            supplierAddressBox.Clear();
            supplierPhoneBox.Clear();

            RefreshAll();
            MessageBox.Show("Поставщик добавлен");
        }

        private void AddPart(object? sender, EventArgs e)
        {
            string name = partNameBox.Text.Trim();
            string article = partArticleBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(article))
            {
                MessageBox.Show("Заполните наименование и артикул");
                return;
            }

            bool articleExists = DataStore.Data.Parts
                .Any(x => x.Article.Equals(article, StringComparison.OrdinalIgnoreCase));

            if (articleExists)
            {
                MessageBox.Show("Деталь с таким артикулом уже существует");
                return;
            }

            var part = new Part
            {
                Id = DataStore.GetNextPartId(),
                Name = name,
                Article = article
            };

            DataStore.Data.Parts.Add(part);
            DataStore.Save();

            partNameBox.Clear();
            partArticleBox.Clear();

            RefreshAll();
            MessageBox.Show("Деталь добавлена");
        }

        private void AddSuppliedPart(object? sender, EventArgs e)
        {
            if (suppliedSupplierBox.SelectedItem is not Supplier supplier ||
                suppliedPartBox.SelectedItem is not Part part)
            {
                MessageBox.Show("Выберите поставщика и деталь");
                return;
            }

            if (suppliedPriceBox.Value <= 0)
            {
                MessageBox.Show("Цена должна быть больше нуля");
                return;
            }

            bool exists = DataStore.Data.SuppliedParts
                .Any(x => x.SupplierId == supplier.Id && x.PartId == part.Id);

            if (exists)
            {
                MessageBox.Show("Этот поставщик уже поставляет выбранную деталь");
                return;
            }

            var suppliedPart = new SuppliedPart
            {
                Id = DataStore.GetNextSuppliedPartId(),
                SupplierId = supplier.Id,
                PartId = part.Id,
                CurrentPrice = suppliedPriceBox.Value
            };

            DataStore.Data.SuppliedParts.Add(suppliedPart);

            var priceHistory = new PriceHistory
            {
                Id = DataStore.GetNextPriceHistoryId(),
                SuppliedPartId = suppliedPart.Id,
                NewPrice = suppliedPriceBox.Value,
                NotificationDate = DateTime.Today,
                StartDate = suppliedStartDatePicker.Value.Date
            };

            DataStore.Data.PriceHistory.Add(priceHistory);

            DataStore.Save();
            RefreshAll();

            MessageBox.Show("Поставляемая деталь добавлена");
        }

        private void AddPurchase(object? sender, EventArgs e)
        {
            if (purchaseSupplierBox.SelectedItem is not Supplier supplier ||
                purchasePartBox.SelectedItem is not Part part)
            {
                MessageBox.Show("Выберите поставщика и деталь");
                return;
            }

            var suppliedPart = DataStore.Data.SuppliedParts
                .FirstOrDefault(x => x.SupplierId == supplier.Id && x.PartId == part.Id);

            if (suppliedPart == null)
            {
                MessageBox.Show("Выбранная деталь не поставляется выбранным поставщиком");
                return;
            }

            DateTime purchaseDate = purchaseDatePicker.Value.Date;
            int quantity = (int)purchaseQuantityBox.Value;

            var price = DataStore.Data.PriceHistory
                .Where(x => x.SuppliedPartId == suppliedPart.Id && x.StartDate.Date <= purchaseDate)
                .OrderByDescending(x => x.StartDate)
                .FirstOrDefault();

            if (price == null)
            {
                MessageBox.Show("Для выбранной даты цена не найдена");
                return;
            }

            decimal unitPrice = price.NewPrice;
            decimal total = unitPrice * quantity;

            var purchase = new Purchase
            {
                Id = DataStore.GetNextPurchaseId(),
                SuppliedPartId = suppliedPart.Id,
                PurchaseDate = purchaseDate,
                Quantity = quantity,
                UnitPrice = unitPrice,
                TotalSum = total
            };

            DataStore.Data.Purchases.Add(purchase);
            DataStore.Save();

            RefreshAll();
            MessageBox.Show($"Закупка сохранена. Итоговая сумма: {total} руб.");
        }

        private void AddPriceChange(object? sender, EventArgs e)
        {
            if (priceSupplierBox.SelectedItem is not Supplier supplier ||
                pricePartBox.SelectedItem is not Part part)
            {
                MessageBox.Show("Выберите поставщика и деталь");
                return;
            }

            if (newPriceBox.Value <= 0)
            {
                MessageBox.Show("Цена должна быть больше нуля");
                return;
            }

            DateTime notificationDate = notificationDatePicker.Value.Date;
            DateTime startDate = priceStartDatePicker.Value.Date;

            if (notificationDate > startDate)
            {
                MessageBox.Show("Дата уведомления не может быть позже даты начала действия цены");
                return;
            }

            var suppliedPart = DataStore.Data.SuppliedParts
                .FirstOrDefault(x => x.SupplierId == supplier.Id && x.PartId == part.Id);

            if (suppliedPart == null)
            {
                MessageBox.Show("Выбранная деталь не поставляется выбранным поставщиком");
                return;
            }

            bool sameDateExists = DataStore.Data.PriceHistory
                .Any(x => x.SuppliedPartId == suppliedPart.Id && x.StartDate.Date == startDate);

            if (sameDateExists)
            {
                MessageBox.Show("На выбранную дату уже есть изменение цены");
                return;
            }

            var history = new PriceHistory
            {
                Id = DataStore.GetNextPriceHistoryId(),
                SuppliedPartId = suppliedPart.Id,
                NewPrice = newPriceBox.Value,
                NotificationDate = notificationDate,
                StartDate = startDate
            };

            DataStore.Data.PriceHistory.Add(history);

            if (startDate <= DateTime.Today)
            {
                suppliedPart.CurrentPrice = newPriceBox.Value;
            }

            DataStore.Save();
            RefreshAll();

            MessageBox.Show("Изменение цены добавлено");
        }

        private void ClearAllData(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Вы точно хотите удалить все данные? Это действие нельзя отменить.",
                "Очистка данных",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            DataStore.Data.Suppliers.Clear();
            DataStore.Data.Parts.Clear();
            DataStore.Data.SuppliedParts.Clear();
            DataStore.Data.Purchases.Clear();
            DataStore.Data.PriceHistory.Clear();

            DataStore.Save();
            RefreshAll();

            MessageBox.Show("Все данные удалены");
        }

        private void RefreshAll()
        {
            RefreshSuppliersGrid();
            RefreshPartsGrid();
            RefreshComboBoxes();
            RefreshSuppliedPartsGrid();
            RefreshPurchaseParts();
            RefreshPurchasesGrid();
            RefreshPriceParts();
            RefreshPriceHistoryGrid();
        }

        private void RefreshSuppliersGrid()
        {
            suppliersGrid.DataSource = null;
            suppliersGrid.DataSource = DataStore.Data.Suppliers
                .Select(x => new
                {
                    x.Id,
                    Название = x.Name,
                    Адрес = x.Address,
                    Телефон = x.Phone
                })
                .ToList();
        }

        private void RefreshPartsGrid()
        {
            partsGrid.DataSource = null;
            partsGrid.DataSource = DataStore.Data.Parts
                .Select(x => new
                {
                    x.Id,
                    Наименование = x.Name,
                    Артикул = x.Article
                })
                .ToList();
        }

        private void RefreshSuppliedPartsGrid()
        {
            suppliedPartsGrid.DataSource = null;
            suppliedPartsGrid.DataSource = DataStore.Data.SuppliedParts
                .Select(x =>
                {
                    var supplier = DataStore.Data.Suppliers.FirstOrDefault(s => s.Id == x.SupplierId);
                    var part = DataStore.Data.Parts.FirstOrDefault(p => p.Id == x.PartId);

                    return new
                    {
                        x.Id,
                        Поставщик = supplier?.Name ?? "",
                        Деталь = part?.Name ?? "",
                        Артикул = part?.Article ?? "",
                        ТекущаяЦена = x.CurrentPrice
                    };
                })
                .ToList();
        }

        private void RefreshPurchasesGrid()
        {
            purchasesGrid.DataSource = null;
            purchasesGrid.DataSource = DataStore.Data.Purchases
                .Select(x =>
                {
                    var supplied = DataStore.Data.SuppliedParts.FirstOrDefault(sp => sp.Id == x.SuppliedPartId);
                    var supplier = DataStore.Data.Suppliers.FirstOrDefault(s => s.Id == supplied?.SupplierId);
                    var part = DataStore.Data.Parts.FirstOrDefault(p => p.Id == supplied?.PartId);

                    return new
                    {
                        x.Id,
                        Поставщик = supplier?.Name ?? "",
                        Деталь = part?.Name ?? "",
                        Артикул = part?.Article ?? "",
                        Дата = x.PurchaseDate.ToShortDateString(),
                        Количество = x.Quantity,
                        Цена = x.UnitPrice,
                        Сумма = x.TotalSum
                    };
                })
                .ToList();
        }

        private void RefreshPriceHistoryGrid()
        {
            priceHistoryGrid.DataSource = null;

            if (priceSupplierBox.SelectedItem is Supplier supplier &&
                pricePartBox.SelectedItem is Part part)
            {
                var supplied = DataStore.Data.SuppliedParts
                    .FirstOrDefault(x => x.SupplierId == supplier.Id && x.PartId == part.Id);

                if (supplied == null)
                {
                    priceHistoryGrid.DataSource = new List<object>();
                    return;
                }

                priceHistoryGrid.DataSource = DataStore.Data.PriceHistory
                    .Where(x => x.SuppliedPartId == supplied.Id)
                    .OrderBy(x => x.StartDate)
                    .Select(x => new
                    {
                        x.Id,
                        Поставщик = supplier.Name,
                        Деталь = part.Name,
                        Цена = x.NewPrice,
                        ДатаУведомления = x.NotificationDate.ToShortDateString(),
                        ДатаНачалаДействия = x.StartDate.ToShortDateString()
                    })
                    .ToList();
            }
            else
            {
                priceHistoryGrid.DataSource = DataStore.Data.PriceHistory
                    .Select(x =>
                    {
                        var supplied = DataStore.Data.SuppliedParts.FirstOrDefault(sp => sp.Id == x.SuppliedPartId);
                        var supplier = DataStore.Data.Suppliers.FirstOrDefault(s => s.Id == supplied?.SupplierId);
                        var part = DataStore.Data.Parts.FirstOrDefault(p => p.Id == supplied?.PartId);

                        return new
                        {
                            x.Id,
                            Поставщик = supplier?.Name ?? "",
                            Деталь = part?.Name ?? "",
                            Цена = x.NewPrice,
                            ДатаУведомления = x.NotificationDate.ToShortDateString(),
                            ДатаНачалаДействия = x.StartDate.ToShortDateString()
                        };
                    })
                    .ToList();
            }
        }

        private void RefreshComboBoxes()
        {
            FillComboBox(suppliedSupplierBox, DataStore.Data.Suppliers);
            FillComboBox(suppliedPartBox, DataStore.Data.Parts);

            FillComboBox(purchaseSupplierBox, DataStore.Data.Suppliers);
            FillComboBox(priceSupplierBox, DataStore.Data.Suppliers);
        }

        private void RefreshPurchaseParts()
        {
            if (purchaseSupplierBox.SelectedItem is not Supplier supplier)
            {
                FillComboBox(purchasePartBox, new List<Part>());
                return;
            }

            var partIds = DataStore.Data.SuppliedParts
                .Where(x => x.SupplierId == supplier.Id)
                .Select(x => x.PartId)
                .ToList();

            var parts = DataStore.Data.Parts
                .Where(x => partIds.Contains(x.Id))
                .ToList();

            FillComboBox(purchasePartBox, parts);
        }

        private void RefreshPriceParts()
        {
            if (priceSupplierBox.SelectedItem is not Supplier supplier)
            {
                FillComboBox(pricePartBox, new List<Part>());
                return;
            }

            var partIds = DataStore.Data.SuppliedParts
                .Where(x => x.SupplierId == supplier.Id)
                .Select(x => x.PartId)
                .ToList();

            var parts = DataStore.Data.Parts
                .Where(x => partIds.Contains(x.Id))
                .ToList();

            FillComboBox(pricePartBox, parts);
        }

        private void FillComboBox<T>(ComboBox comboBox, List<T> items)
        {
            comboBox.DataSource = null;
            comboBox.DataSource = items;

            if (typeof(T) == typeof(Supplier))
            {
                comboBox.DisplayMember = "Name";
            }

            if (typeof(T) == typeof(Part))
            {
                comboBox.DisplayMember = "Name";
            }
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            var label = new Label();
            label.Text = text;
            label.SetBounds(x, y + 3, 170, 25);
            parent.Controls.Add(label);
        }
    }
}