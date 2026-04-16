using System.Data.SqlClient;
namespace AgendaPro.Datos;
public class ConexionSQL
{
    private SqlConnection conexion = new SqlConnection(
        "Server=.;Database=AgendaProDB;Integrated Security=true");

    public SqlConnection AbrirConexion()
    {
        if (conexion.State == System.Data.ConnectionState.Closed)
            conexion.Open();
        return conexion;
    }

    public SqlConnection CerrarConexion()
    {
        if (conexion.State == System.Data.ConnectionState.Open)
            conexion.Close();
        return conexion;
    }
}