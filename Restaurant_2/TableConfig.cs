using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Restaurant_2
{
    // Класс для описания конфигурации таблицы
    public class TableConfig
    {
        public string TableName { get; set; }
        public string PrimaryKey { get; set; }
        public string OrderBy { get; set; }
        public List<string> ReadOnlyColumns { get; set; } = new List<string>();

        public TableConfig(string tableName, string primaryKey, string orderBy = null)
        {
            TableName = tableName;
            PrimaryKey = primaryKey;
            OrderBy = orderBy ?? primaryKey;
            ReadOnlyColumns.Add(primaryKey); // ID всегда ReadOnly
        }
    }

    // Универсальный помощник для работы с таблицами
    public static class DataGridViewHelper
    {
        // Загрузка данных
        public static void LoadData(DataGridView dgv, TableConfig config)
        {
            try
            {
                string sql = $"SELECT * FROM {config.TableName} ORDER BY {config.OrderBy}";
                DataTable dt = Sqlconnect.SqlCommand(sql, new List<DbParameter>());

                // Разрешаем редактирование всех столбцов кроме ReadOnly
                foreach (DataColumn column in dt.Columns)
                {
                    column.ReadOnly = config.ReadOnlyColumns.Contains(column.ColumnName);
                }

                dgv.DataSource = dt;
                dgv.ReadOnly = false;
                dgv.AllowUserToDeleteRows = false;

                // Блокируем ReadOnly столбцы в DataGridView
                foreach (string colName in config.ReadOnlyColumns)
                {
                    if (dgv.Columns.Contains(colName))
                    {
                        dgv.Columns[colName].ReadOnly = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Сохранение данных
        public static void SaveData(DataGridView dgv, TableConfig config)
        {
            dgv.EndEdit();

            try
            {
                DataTable dt = dgv.DataSource as DataTable;
                if (dt == null) return;

                foreach (DataRow row in dt.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;
                    if (row.RowState == DataRowState.Unchanged) continue;

                    object idValue = row[config.PrimaryKey];
                    bool isNew = idValue == null || idValue == DBNull.Value ||
                                 string.IsNullOrEmpty(idValue.ToString()) ||
                                 Convert.ToInt32(idValue) == 0;

                    if (isNew)
                    {
                        InsertRow(row, config);
                    }
                    else
                    {
                        UpdateRow(row, config);
                    }
                }

                MessageBox.Show("Данные успешно сохранены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData(dgv, config);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Добавление новой строки
        public static void AddNewRow(DataGridView dgv, TableConfig config)
        {
            DataTable dt = dgv.DataSource as DataTable;
            if (dt == null) return;

            // Убеждаемся что столбцы редактируемые
            foreach (DataColumn column in dt.Columns)
            {
                column.ReadOnly = config.ReadOnlyColumns.Contains(column.ColumnName);
            }

            DataRow row = dt.NewRow();

            // Устанавливаем значения по умолчанию для всех столбцов
            foreach (DataColumn col in dt.Columns)
            {
                if (config.ReadOnlyColumns.Contains(col.ColumnName)) continue;

                if (col.DataType == typeof(string))
                    row[col.ColumnName] = "";
                else if (col.DataType == typeof(decimal) || col.DataType == typeof(int))
                    row[col.ColumnName] = 0;
                else if (col.DataType == typeof(DateTime))
                    row[col.ColumnName] = DBNull.Value;
                else
                    row[col.ColumnName] = DBNull.Value;
            }

            dt.Rows.Add(row);

            // Находим добавленную строку
            int rowIndex = dgv.Rows.Count - 1;
            if (dgv.AllowUserToAddRows)
                rowIndex = dgv.Rows.Count - 2;

            DataGridViewRow gridRow = dgv.Rows[rowIndex];
            gridRow.ReadOnly = false;

            // Настраиваем редактирование ячеек
            foreach (DataGridViewCell cell in gridRow.Cells)
            {
                cell.ReadOnly = config.ReadOnlyColumns.Contains(cell.OwningColumn.Name);
            }

            // Переходим к первому редактируемому столбцу
            foreach (DataGridViewCell cell in gridRow.Cells)
            {
                if (!cell.ReadOnly)
                {
                    dgv.CurrentCell = cell;
                    dgv.BeginEdit(true);
                    break;
                }
            }
        }

        // Удаление строки
        public static void DeleteRow(DataGridView dgv, TableConfig config)
        {
            if (dgv.CurrentRow == null || dgv.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Выберите строку для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить эту запись?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                object idValue = dgv.CurrentRow.Cells[config.PrimaryKey].Value;
                if (idValue == null || idValue == DBNull.Value) return;

                string sql = $"DELETE FROM {config.TableName} WHERE {config.PrimaryKey} = @id";
                List<DbParameter> parameters = new List<DbParameter>
                {
                    new DbParameter { name = "@id", value = Convert.ToInt32(idValue) }
                };

                Sqlconnect.ExecuteNonQuery(sql, parameters);
                LoadData(dgv, config);

                MessageBox.Show("Запись удалена", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Вставка новой записи
        private static void InsertRow(DataRow row, TableConfig config)
        {
            List<string> columns = new List<string>();
            List<string> values = new List<string>();
            List<DbParameter> parameters = new List<DbParameter>();

            foreach (DataColumn col in row.Table.Columns)
            {
                if (config.ReadOnlyColumns.Contains(col.ColumnName)) continue;

                columns.Add(col.ColumnName);
                values.Add($"@{col.ColumnName}");

                object value = row[col.ColumnName];
                if (value == null || value == DBNull.Value ||
                    (value is string && string.IsNullOrEmpty(value.ToString())))
                {
                    value = DBNull.Value;
                }

                parameters.Add(new DbParameter { name = $"@{col.ColumnName}", value = value });
            }

            string sql = $"INSERT INTO {config.TableName} ({string.Join(", ", columns)}) " +
                        $"VALUES ({string.Join(", ", values)})";

            Sqlconnect.ExecuteNonQuery(sql, parameters);
        }

        // Обновление существующей записи
        private static void UpdateRow(DataRow row, TableConfig config)
        {
            List<string> sets = new List<string>();
            List<DbParameter> parameters = new List<DbParameter>();

            foreach (DataColumn col in row.Table.Columns)
            {
                if (config.ReadOnlyColumns.Contains(col.ColumnName)) continue;

                sets.Add($"{col.ColumnName} = @{col.ColumnName}");

                object value = row[col.ColumnName];
                if (value == null || value == DBNull.Value ||
                    (value is string && string.IsNullOrEmpty(value.ToString())))
                {
                    value = DBNull.Value;
                }

                parameters.Add(new DbParameter { name = $"@{col.ColumnName}", value = value });
            }

            parameters.Add(new DbParameter
            {
                name = "@id",
                value = Convert.ToInt32(row[config.PrimaryKey])
            });

            string sql = $"UPDATE {config.TableName} SET {string.Join(", ", sets)} " +
                        $"WHERE {config.PrimaryKey} = @id";

            Sqlconnect.ExecuteNonQuery(sql, parameters);
        }
    }
}