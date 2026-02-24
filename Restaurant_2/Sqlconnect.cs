using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;

namespace Restaurant_2
{
    public class DbParameter
    {
        public string name;
        public object value;
    }

    class Sqlconnect
    {
        public static NpgsqlConnection GetConfig() // Подключение к БД
        {
            string host = "localhost";
            int port = 5432;
            string database = "restaurant_storage";
            string username = "postgres";
            string password = "admin";

            string connString = $"Host={host};Port={port};Database={database};Username={username};Password={password}";
            return new NpgsqlConnection(connString);
        }

        //Выполняет SQL-запрос, который возвращает одно значение (одно число или ячейку).
        public static int GetScalar(string sql, List<DbParameter> parameters)
        {
            using (var connect = GetConfig())
            using (var command = new NpgsqlCommand(sql, connect))
            {
                foreach (DbParameter item in parameters)
                    command.Parameters.AddWithValue(item.name, item.value);

                connect.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        //Выполняет SQL-запрос, который возвращает данные из бд
        public static DataTable SqlCommand(string sql, List<DbParameter> parameters)
        {
            using (var connect = GetConfig())
            using (var command = new NpgsqlCommand(sql, connect))
            {
                foreach (DbParameter item in parameters)
                    command.Parameters.AddWithValue(item.name, item.value);

                connect.Open();
                DataTable table = new DataTable();
                using (var reader = command.ExecuteReader())
                    table.Load(reader);

                return table;
            }
        }

        //Выполняет SQL-запрос, который проверяет изменение в бд
        public static bool ExecuteNonQuery(string sql, List<DbParameter> parameters)
        {
            using (var connect = GetConfig())
            using (var command = new NpgsqlCommand(sql, connect))
            {
                foreach (DbParameter item in parameters)
                    command.Parameters.AddWithValue(item.name, item.value);

                connect.Open();
                int result = command.ExecuteNonQuery();
                return result > 0; // true если хотя бы 1 строка изменена
            }
        }


        //Проверяет, работает ли соединение с базой данных
        public static bool TestCon()
        {
            try
            {
                using (var conn = GetConfig())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}

