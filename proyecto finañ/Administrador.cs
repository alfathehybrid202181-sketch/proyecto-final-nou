using System;
using System.Collections.Generic;
using System.Data.SqlClient;

class Administrador
{
    private Conexion conexion = new Conexion();
    private int ultimoNCF = 0;

    private string GenerarNCF()
    {
        ultimoNCF++;
        return "B01" + ultimoNCF.ToString("D7");
    }

    public List<string> GetProducts()
    {
        List<string> list = new List<string>();
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT ID, Nombre, Precio, Stock FROM Productos", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string id = r["ID"].ToString();
                string name = r["Nombre"].ToString();
                string price = r["Precio"].ToString();
                string stock = r["Stock"].ToString();
                list.Add($"{id}. {name} - RD${price} (Stock: {stock})");
            }
            conn.Close();
        }
        return list;
    }

    public List<string> GetCustomers()
    {
        List<string> list = new List<string>();
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT ID, Nombre, Telefono FROM Clientes", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string id = r["ID"].ToString();
                string name = r["Nombre"].ToString();
                string phone = r["Telefono"].ToString();
                list.Add($"{id}. {name} - {phone}");
            }
            conn.Close();
        }
        return list;
    }

    public List<string> GetInvoices()
    {
        List<string> list = new List<string>();
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(@"SELECT ID, Fecha, ClienteID, NCF_Numero, Total 
                                              FROM Facturas
                                              ORDER BY ID DESC", conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                string id = r["ID"].ToString();
                string date = r["Fecha"].ToString();
                string clienteId = r["ClienteID"].ToString();
                string ncf = r["NCF_Numero"].ToString();
                string total = r["Total"].ToString();
                list.Add($"#{id} | {date} | Cliente ID: {clienteId} | NCF: {ncf} | RD${total}");
            }
            conn.Close();
        }
        return list;
    }

    private string GetCustomerName(int customerId)
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT Nombre FROM Clientes WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", customerId);
            string name = cmd.ExecuteScalar()?.ToString();
            conn.Close();
            return name;
        }
    }

    private void UpdateProductStock(int productId, int quantity)
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Productos SET Stock = Stock - @qty WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@qty", quantity);
            cmd.Parameters.AddWithValue("@id", productId);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }

    private int SaveInvoice(int customerId, string ncfNumber, decimal total)
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Facturas (Fecha, ClienteID, NCF_Numero, Total) VALUES (GETDATE(), @customer, @ncf, @total); SELECT SCOPE_IDENTITY();", conn);
            cmd.Parameters.AddWithValue("@customer", customerId);
            cmd.Parameters.AddWithValue("@ncf", ncfNumber);
            cmd.Parameters.AddWithValue("@total", total);
            int invoiceId = Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();
            return invoiceId;
        }
    }

    private void SaveDetail(int invoiceId, int productId, int quantity, decimal price)
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Detalles_Factura (FacturaID, ProductoID, Cantidad, Precio) VALUES (@invoice, @product, @qty, @price)", conn);
            cmd.Parameters.AddWithValue("@invoice", invoiceId);
            cmd.Parameters.AddWithValue("@product", productId);
            cmd.Parameters.AddWithValue("@qty", quantity);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }

    private int GetLastInvoiceNumber()
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Facturas", conn);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();
            return count;
        }
    }

    public void Sell(int productId, int quantity, int customerId)
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand("SELECT Nombre, Precio, Stock FROM Productos WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", productId);
            SqlDataReader r = cmd.ExecuteReader();
            string productName = "";
            decimal productPrice = 0;
            int currentStock = 0;
            if (r.Read())
            {
                productName = r["Nombre"].ToString();
                productPrice = Convert.ToDecimal(r["Precio"]);
                currentStock = Convert.ToInt32(r["Stock"]);
            }
            r.Close();

            if (currentStock < quantity)
            {
                Console.WriteLine("Stock insuficiente");
                return;
            }

            UpdateProductStock(productId, quantity);

            int invoiceCount = GetLastInvoiceNumber();
            ultimoNCF = invoiceCount;
            string ncfNumber = GenerarNCF();

            decimal total = productPrice * quantity;
            int invoiceId = SaveInvoice(customerId, ncfNumber, total);
            SaveDetail(invoiceId, productId, quantity, productPrice);

            conn.Close();

            Console.WriteLine($"\nFACTURA #{invoiceId}");
            Console.WriteLine($"   Cliente: {GetCustomerName(customerId)}");
            Console.WriteLine($"   Producto: {productName} x{quantity} = RD${total}");
            Console.WriteLine($"   NCF: {ncfNumber}");
            Console.WriteLine($"   TOTAL: RD${total}");
        }
    }

    public void AddProduct(string name, decimal price, int stock)
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Productos (Nombre, Precio, Stock) VALUES (@name, @price, @stock)", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@stock", stock);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        Console.WriteLine("Producto agregado");
    }

    public void UpdatePrice(int productId, decimal newPrice)
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Productos SET Precio = @price WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@price", newPrice);
            cmd.Parameters.AddWithValue("@id", productId);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        Console.WriteLine("Precio actualizado");
    }

    public void UpdateStock(int productId, int newStock)
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Productos SET Stock = @stock WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@stock", newStock);
            cmd.Parameters.AddWithValue("@id", productId);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        Console.WriteLine("Stock actualizado");
    }

    public void DeleteProduct(int productId)
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Productos WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", productId);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        Console.WriteLine("Producto eliminado");
    }

    public void RegisterCustomer(string name, string phone)
    {
        using (SqlConnection conn = conexion.GetConnection())
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Clientes (Nombre, Telefono) VALUES (@name, @phone)", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        Console.WriteLine("Cliente registrado");
    }
}