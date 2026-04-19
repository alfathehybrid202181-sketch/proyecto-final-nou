using System;
using System.Collections.Generic;

Administrador admin = new Administrador();

Console.WriteLine("=== TIENDA DE CELULARES ===\n");

Console.Write("Usuario: ");
string user = Console.ReadLine();
Console.Write("Contraseña: ");
string password = Console.ReadLine();

if (user == "admin" && password == "1234")
{
    MenuAdmin(admin);
}
else if (user == "cliente" && password == "1234")
{
    MenuCliente(admin);
}
else
{
    Console.WriteLine("Acceso denegado");
}

void MenuAdmin(Administrador a)
{
    int option;
    do
    {
        Console.WriteLine("\n--- ADMINISTRADOR ---");
        Console.WriteLine("1. Ver productos");
        Console.WriteLine("2. Ver clientes");
        Console.WriteLine("3. Vender");
        Console.WriteLine("4. Agregar producto");
        Console.WriteLine("5. Modificar precio");
        Console.WriteLine("6. Modificar stock");
        Console.WriteLine("7. Eliminar producto");
        Console.WriteLine("8. Registrar cliente");
        Console.WriteLine("9. Ver facturas");
        Console.WriteLine("10. Salir");
        Console.Write("Opcion: ");
        option = int.Parse(Console.ReadLine());

        switch (option)
        {
            case 1:
                Console.WriteLine("\nPRODUCTOS:");
                List<string> products = a.GetProducts();
                foreach (string p in products) Console.WriteLine(p);
                break;
            case 2:
                Console.WriteLine("\nCLIENTES:");
                List<string> customers = a.GetCustomers();
                foreach (string c in customers) Console.WriteLine(c);
                break;
            case 3:
                Vender(a);
                break;
            case 4:
                Console.Write("Nombre: ");
                string name = Console.ReadLine();
                Console.Write("Precio: ");
                decimal price = decimal.Parse(Console.ReadLine());
                Console.Write("Stock: ");
                int stock = int.Parse(Console.ReadLine());
                a.AddProduct(name, price, stock);
                break;
            case 5:
                List<string> prodList = a.GetProducts();
                foreach (string p in prodList) Console.WriteLine(p);
                Console.Write("ID: ");
                int idPrice = int.Parse(Console.ReadLine());
                Console.Write("Nuevo precio: ");
                decimal newPrice = decimal.Parse(Console.ReadLine());
                a.UpdatePrice(idPrice, newPrice);
                break;
            case 6:
                List<string> prodStock = a.GetProducts();
                foreach (string p in prodStock) Console.WriteLine(p);
                Console.Write("ID: ");
                int idStock = int.Parse(Console.ReadLine());
                Console.Write("Nuevo stock: ");
                int newStock = int.Parse(Console.ReadLine());
                a.UpdateStock(idStock, newStock);
                break;
            case 7:
                List<string> prodDel = a.GetProducts();
                foreach (string p in prodDel) Console.WriteLine(p);
                Console.Write("ID a eliminar: ");
                int idDelete = int.Parse(Console.ReadLine());
                a.DeleteProduct(idDelete);
                break;
            case 8:
                Console.Write("Nombre: ");
                string customerName = Console.ReadLine();
                Console.Write("Telefono: ");
                string phone = Console.ReadLine();
                a.RegisterCustomer(customerName, phone);
                break;
            case 9:
                Console.WriteLine("\nFACTURAS:");
                List<string> invoices = a.GetInvoices();
                foreach (string f in invoices) Console.WriteLine(f);
                break;
        }
    } while (option != 10);
}

void MenuCliente(Administrador a)
{
    int option;
    do
    {
        Console.WriteLine("\n--- CLIENTE ---");
        Console.WriteLine("1. Ver productos");
        Console.WriteLine("2. Comprar");
        Console.WriteLine("3. Salir");
        Console.Write("Opcion: ");
        option = int.Parse(Console.ReadLine());

        switch (option)
        {
            case 1:
                Console.WriteLine("\nPRODUCTOS:");
                List<string> products = a.GetProducts();
                foreach (string p in products) Console.WriteLine(p);
                break;
            case 2:
                Vender(a);
                break;
        }
    } while (option != 3);
}

void Vender(Administrador a)
{
    Console.WriteLine("\nPRODUCTOS:");
    List<string> products = a.GetProducts();
    foreach (string p in products) Console.WriteLine(p);
    Console.Write("ID producto: ");
    int productId = int.Parse(Console.ReadLine());
    Console.Write("Cantidad: ");
    int quantity = int.Parse(Console.ReadLine());

    Console.WriteLine("\nCLIENTES:");
    List<string> customers = a.GetCustomers();
    foreach (string c in customers) Console.WriteLine(c);
    Console.Write("ID cliente: ");
    int customerId = int.Parse(Console.ReadLine());

    a.Sell(productId, quantity, customerId);
}