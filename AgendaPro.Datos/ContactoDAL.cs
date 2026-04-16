using System;
using System.Data;
using System.Data.SqlClient;
using AgendaPro.Entidades;
namespace AgendaPro.Datos;

public class ContactoDAL
{
    ConexionSQL conexion = new ConexionSQL();

    //Metodo Mostrar
    public DataTable MostrarContactos()
    {
        DataTable tabla = new DataTable();

        SqlCommand cmd = new SqlCommand(
            "sp_MostrarContactos",
            conexion.AbrirConexion());

        cmd.CommandType = CommandType.StoredProcedure;

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(tabla);

        conexion.CerrarConexion();
        return tabla;
    }

    //Metodo Insertar
    public void InsertarContacto(Contacto c)
    {
        SqlCommand cmd = new SqlCommand(
            "sp_InsertarContacto",
            conexion.AbrirConexion());

        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
        cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
        cmd.Parameters.AddWithValue("@Email", c.Email);

        cmd.ExecuteNonQuery();
        conexion.CerrarConexion();
    }

    //Metodo Editar
    public void EditarContacto(Contacto c)
    {
        SqlCommand cmd = new SqlCommand(
            "sp_EditarContacto",
            conexion.AbrirConexion());

        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@Id", c.Id);
        cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
        cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
        cmd.Parameters.AddWithValue("@Email", c.Email);

        cmd.ExecuteNonQuery();
        conexion.CerrarConexion();
    }

    //Metodo Eliminar 
    public void EliminarContacto(int id)
    {
        SqlCommand cmd = new SqlCommand(
            "sp_EliminarContacto",
            conexion.AbrirConexion());

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Id", id);

        cmd.ExecuteNonQuery();
        conexion.CerrarConexion();
    }

    //Metodo Buscar
    public DataTable BuscarContacto(string texto)
    {
        DataTable tabla = new DataTable();

        SqlCommand cmd = new SqlCommand(
            "sp_BuscarContacto",
            conexion.AbrirConexion());

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Texto", texto);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(tabla);

        conexion.CerrarConexion();
        return tabla;
    }
}