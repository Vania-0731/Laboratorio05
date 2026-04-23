using Laboratorio05;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Laboratorio05
{
    public partial class MainWindow : Window
    {
        ClienteDAL dal = new ClienteDAL();

        public MainWindow()
        {
            InitializeComponent();
            CargarDatos();
        }
        public void CargarDatos()
        {
            try
            {
                dgClientes.ItemsSource = dal.ListarClientes();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            RegistrarCliente ventanaRegistro = new RegistrarCliente();

            bool? resultado = ventanaRegistro.ShowDialog();

            CargarDatos();
        }
    }
}