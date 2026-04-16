namespace AgendaPro.Negocio;
using System.Data;
using AgendaPro.Datos;
using AgendaPro.Entidades;

public class ContactoBL
{
    ContactoDAL dal = new ContactoDAL();

    public DataTable Mostrar()
    {
        return dal.MostrarContactos();
    }

    public void Insertar(Contacto c)
    {
        dal.InsertarContacto(c);
    }

    public void Editar(Contacto c)
    {
        dal.EditarContacto(c);
    }

    public void Eliminar(int id)
    {
        dal.EliminarContacto(id);
    }

    public DataTable Buscar(string texto)
    {
        return dal.BuscarContacto(texto);
    }
}
