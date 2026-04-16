using System;
using System.Windows.Forms;
using AgendaPro.Negocio;
using AgendaPro.Entidades;

namespace AgendaPro.Presentacion;

public partial class Form1 : Form
{
    ContactoBL bl = new ContactoBL();
    int idSeleccionado = 0;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        dgvContactos.DataSource = bl.Mostrar();
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        Contacto c = new Contacto();
        c.Nombre = txtNombre.Text;
        c.Telefono = txtTelefono.Text;
        c.Email = txtEmail.Text;

        bl.Insertar(c);
        dgvContactos.DataSource = bl.Mostrar();
        MessageBox.Show("Contacto guardado");
    }

    private void dgvContactos_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        idSeleccionado = Convert.ToInt32(dgvContactos.CurrentRow.Cells["Id"].Value);
        txtNombre.Text = dgvContactos.CurrentRow.Cells["Nombre"].Value.ToString();
        txtTelefono.Text = dgvContactos.CurrentRow.Cells["Telefono"].Value.ToString();
        txtEmail.Text = dgvContactos.CurrentRow.Cells["Email"].Value.ToString();
    }

    private void btnEditar_Click(object sender, EventArgs e)
    {
        Contacto c = new Contacto();
        c.Id = idSeleccionado;
        c.Nombre = txtNombre.Text;
        c.Telefono = txtTelefono.Text;
        c.Email = txtEmail.Text;

        bl.Editar(c);
        dgvContactos.DataSource = bl.Mostrar();
        MessageBox.Show("Contacto actualizado");
    }

    private void btnEliminar_Click(object sender, EventArgs e)
    {
        bl.Eliminar(idSeleccionado);
        dgvContactos.DataSource = bl.Mostrar();
        MessageBox.Show("Contacto eliminado");
    }

    private void btnBuscar_Click(object sender, EventArgs e)
    {
        dgvContactos.DataSource = bl.Buscar(txtBuscar.Text);
    }

    private void Form1_Load_1(object sender, EventArgs e)
    {
        dgvContactos.DataSource = bl.Mostrar();

    }

    private void btnGuardar_Click_1(object sender, EventArgs e)
    {

    }
}