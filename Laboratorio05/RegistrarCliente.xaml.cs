using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Laboratorio05
{

    public partial class RegistrarCliente : Window
    {
        ClienteDAL dal = new ClienteDAL();

        public RegistrarCliente()
        {
            InitializeComponent();
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) || string.IsNullOrEmpty(txtCompañia.Text))
            {
                MessageBox.Show("El ID y la Compañía son obligatorios.");
                return;
            }

            Cliente nuevoCliente = new Cliente
            {
                IdCliente = txtId.Text,
                NombreCompañia = txtCompañia.Text,
                NombreContacto = txtContacto.Text,
                CargoContacto = txtCargo.Text,
                Direccion = txtDireccion.Text,
                Ciudad = txtCiudad.Text,
                Pais = txtPais.Text,
                Telefono = txtTelefono.Text
            };

            try
            {
                int filasAfectadas = dal.RegistrarCliente(nuevoCliente);

                if (filasAfectadas > 0)
                {
                    MessageBox.Show("Cliente registrado exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo insertar el registro.");
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }
    }
}
