using System.Data.SqlClient;

class Conexion
{
    private string connectionString = "Server=.\\SQLEXPRESS;Database=TIENDAS_CELULARES;Integrated Security=True;";

    public SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }
}