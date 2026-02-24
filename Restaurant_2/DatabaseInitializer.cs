namespace Restaurant_2
{

    using System.Collections.Generic;
    using System.Data.Common;

    public class DatabaseInitializer
    {
        public static void CreateTables()
        {
            // 1. Categories
            Sqlconnect.SqlCommand(@"
            CREATE TABLE IF NOT EXISTS categories (
                category_id SERIAL PRIMARY KEY,
                category_name VARCHAR(50) NOT NULL,
                description TEXT
            );
        ", new List<DbParameter>());

            // 2. Roles
            Sqlconnect.SqlCommand(@"
            CREATE TABLE IF NOT EXISTS roles (
                role_id SERIAL PRIMARY KEY,
                role_name VARCHAR(50) NOT NULL,
                description TEXT
            );
        ", new List<DbParameter>());

            // 3. Suppliers
            Sqlconnect.SqlCommand(@"
            CREATE TABLE IF NOT EXISTS suppliers (
                supplier_id SERIAL PRIMARY KEY,
                supplier_name VARCHAR(100) NOT NULL,
                contact_person VARCHAR(100),
                phone_number VARCHAR(20),
                email VARCHAR(100),
                address VARCHAR(200)
            );
        ", new List<DbParameter>());

            // 4. Products
            Sqlconnect.SqlCommand(@"
            CREATE TABLE IF NOT EXISTS products (
                product_id SERIAL PRIMARY KEY,
                product_name VARCHAR(100) NOT NULL,
                category_id INT REFERENCES categories(category_id) ON DELETE SET NULL,
                unit VARCHAR(20),
                quantity DECIMAL(10,2),
                expiration_date DATE
            );
        ", new List<DbParameter>());

            // 5. Users
            Sqlconnect.SqlCommand(@"
            CREATE TABLE IF NOT EXISTS users (
                user_id SERIAL PRIMARY KEY,
                role_id INT REFERENCES roles(role_id) ON DELETE SET NULL,
                login VARCHAR(50) UNIQUE NOT NULL,
                password VARCHAR(255) NOT NULL,
                registration_date DATE DEFAULT CURRENT_DATE,
                last_login TIMESTAMP,
                phone_number VARCHAR(20),
                email VARCHAR(100)
            );
        ", new List<DbParameter>());

            // 6. Deliveries
            Sqlconnect.SqlCommand(@"
            CREATE TABLE IF NOT EXISTS deliveries (
                delivery_id SERIAL PRIMARY KEY,
                supplier_id INT REFERENCES suppliers(supplier_id) ON DELETE SET NULL,
                delivery_date DATE NOT NULL,
                total_amount DECIMAL(10,2),
                status VARCHAR(30),
                accepted_by INT REFERENCES users(user_id) ON DELETE SET NULL
            );
        ", new List<DbParameter>());

            // 7. Delivery_Items
            Sqlconnect.SqlCommand(@"
            CREATE TABLE IF NOT EXISTS delivery_items (
                item_id SERIAL PRIMARY KEY,
                delivery_id INT REFERENCES deliveries(delivery_id) ON DELETE CASCADE,
                product_id INT REFERENCES products(product_id) ON DELETE SET NULL,
                quantity DECIMAL(10,2),
                unit_price DECIMAL(10,2)
            );
        ", new List<DbParameter>());

            // 8. Stock_Remains
            Sqlconnect.SqlCommand(@"
            CREATE TABLE IF NOT EXISTS stock_remains (
                remain_id SERIAL PRIMARY KEY,
                product_id INT REFERENCES products(product_id) ON DELETE CASCADE,
                current_quantity DECIMAL(10,2),
                updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
            );
        ", new List<DbParameter>());
        }
    }
}
