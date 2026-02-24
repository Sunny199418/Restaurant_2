using System;
using System.Windows.Forms;

namespace Restaurant_2
{
    public partial class TablesBD : Form
    {
        // Конфигурации для всех таблиц
        private TableConfig usersConfig;
        private TableConfig rolesConfig;
        private TableConfig deliveriesConfig;
        private TableConfig suppliersConfig;
        private TableConfig deliveryItemsConfig;
        private TableConfig productsConfig;
        private TableConfig categoriesConfig;
        private TableConfig stockRemainsConfig;

        public TablesBD()
        {
            InitializeComponent();
            this.FormClosed += FormName_FormClosed;

            // Инициализация конфигураций
            InitializeTableConfigs();

            // Обработчик ошибок для всех DataGridView
            SetupDataGridViewErrorHandlers();

            // Загрузка данных при открытии формы
            LoadAllData();
        }

        private void InitializeTableConfigs()
        {
            usersConfig = new TableConfig("users", "user_id");
            rolesConfig = new TableConfig("roles", "role_id");
            deliveriesConfig = new TableConfig("deliveries", "delivery_id");
            suppliersConfig = new TableConfig("suppliers", "supplier_id");
            deliveryItemsConfig = new TableConfig("delivery_items", "item_id");
            productsConfig = new TableConfig("products", "product_id");
            categoriesConfig = new TableConfig("categories", "category_id");
            stockRemainsConfig = new TableConfig("stock_remains", "remain_id");
        }

        private void SetupDataGridViewErrorHandlers()
        {
            dataGridViewUsers.DataError += DataGridView_DataError;
            dataGridView1.DataError += DataGridView_DataError;
            dataGridView2.DataError += DataGridView_DataError;
            dataGridView3.DataError += DataGridView_DataError;
            dataGridView4.DataError += DataGridView_DataError;
            dataGridView5.DataError += DataGridView_DataError;
            dataGridView6.DataError += DataGridView_DataError;
            dataGridView7.DataError += DataGridView_DataError;
        }

        private void DataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show($"Ошибка в ячейке [{e.RowIndex}, {e.ColumnIndex}]:\n{e.Exception.Message}",
                "Ошибка редактирования", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.ThrowException = false;
        }

        private void LoadAllData()
        {
            DataGridViewHelper.LoadData(dataGridViewUsers, usersConfig);       // Пользователи
            DataGridViewHelper.LoadData(dataGridView1, rolesConfig);           // Роли
            DataGridViewHelper.LoadData(dataGridView2, deliveriesConfig);      // Поставки
            DataGridViewHelper.LoadData(dataGridView3, suppliersConfig);       // Поставщики
            DataGridViewHelper.LoadData(dataGridView4, deliveryItemsConfig);   // Предметы доставки
            DataGridViewHelper.LoadData(dataGridView5, productsConfig);        // Продукты
            DataGridViewHelper.LoadData(dataGridView6, categoriesConfig);      // Категории
            DataGridViewHelper.LoadData(dataGridView7, stockRemainsConfig);    // Остатки на складе
        }

        private void FormName_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        // ============ ПОЛЬЗОВАТЕЛИ (dataGridViewUsers) ============
        private void btnSaveUsers_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.SaveData(dataGridViewUsers, usersConfig);
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.AddNewRow(dataGridViewUsers, usersConfig);
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.DeleteRow(dataGridViewUsers, usersConfig);
        }

        private void btnUpdateUsers_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.LoadData(dataGridViewUsers, usersConfig);
        }

        // ============ РОЛИ (dataGridView1) ============
        private void btnSaveRoles_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.SaveData(dataGridView1, rolesConfig);
        }

        private void btnAddRole_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.AddNewRow(dataGridView1, rolesConfig);
        }

        private void btnDeleteRole_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.DeleteRow(dataGridView1, rolesConfig);
        }

        private void btnUpdateRoles_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.LoadData(dataGridView1, rolesConfig);
        }

        // ============ ПОСТАВКИ (dataGridView2) ============
        private void btnSaveDeliveries_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.SaveData(dataGridView2, deliveriesConfig);
        }

        private void btnAddDelivery_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.AddNewRow(dataGridView2, deliveriesConfig);
        }

        private void btnDeleteDelivery_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.DeleteRow(dataGridView2, deliveriesConfig);
        }

        private void btnUpdateDeliveries_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.LoadData(dataGridView2, deliveriesConfig);
        }

        // ============ ПОСТАВЩИКИ (dataGridView3) ============
        private void btnSaveSuppliers_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.SaveData(dataGridView3, suppliersConfig);
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.AddNewRow(dataGridView3, suppliersConfig);
        }

        private void btnDeleteSupplier_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.DeleteRow(dataGridView3, suppliersConfig);
        }

        private void btnUpdateSuppliers_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.LoadData(dataGridView3, suppliersConfig);
        }

        // ============ ПРЕДМЕТЫ ДОСТАВКИ (dataGridView4) ============
        private void btnSaveDeliveryItems_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.SaveData(dataGridView4, deliveryItemsConfig);
        }

        private void btnAddDeliveryItem_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.AddNewRow(dataGridView4, deliveryItemsConfig);
        }

        private void btnDeleteDeliveryItem_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.DeleteRow(dataGridView4, deliveryItemsConfig);
        }

        private void btnUpdateDeliveryItems_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.LoadData(dataGridView4, deliveryItemsConfig);
        }

        // ============ ПРОДУКТЫ (dataGridView5) ============
        private void btnSaveProducts_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.SaveData(dataGridView5, productsConfig);
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.AddNewRow(dataGridView5, productsConfig);
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.DeleteRow(dataGridView5, productsConfig);
        }

        private void btnUpdateProducts_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.LoadData(dataGridView5, productsConfig);
        }

        // ============ КАТЕГОРИИ (dataGridView6) ============
        private void btnSaveCategories_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.SaveData(dataGridView6, categoriesConfig);
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.AddNewRow(dataGridView6, categoriesConfig);
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.DeleteRow(dataGridView6, categoriesConfig);
        }

        private void btnUpdateCategories_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.LoadData(dataGridView6, categoriesConfig);
        }

        // ============ ОСТАТКИ НА СКЛАДЕ (dataGridView7) ============
        private void btnSaveStockRemains_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.SaveData(dataGridView7, stockRemainsConfig);
        }

        private void btnAddStockRemain_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.AddNewRow(dataGridView7, stockRemainsConfig);
        }

        private void btnDeleteStockRemain_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.DeleteRow(dataGridView7, stockRemainsConfig);
        }

        private void btnUpdateStockRemains_Click(object sender, EventArgs e)
        {
            DataGridViewHelper.LoadData(dataGridView7, stockRemainsConfig);
        }
    }
}