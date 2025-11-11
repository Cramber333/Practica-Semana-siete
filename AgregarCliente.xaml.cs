using practSemSiete;
using System.Windows;

namespace practicaSemSiete
{
    public partial class AgregarCliente : Window
    {
        public Customers NuevoCliente { get; private set; }

        public AgregarCliente()
        {
            InitializeComponent();
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || txtCodigo.Text.Length != 5)
            {
                MessageBox.Show("El código del cliente debe tener exactamente 5 caracteres.", "Error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmpresa.Text))
            {
                MessageBox.Show("Debe ingresar el nombre de la empresa.", "Error");
                return;
            }

            NuevoCliente = new Customers
            {
                CustomerID = txtCodigo.Text.ToUpper(),
                CompanyName = txtEmpresa.Text,
                ContactName = txtContacto.Text,
                Address = txtDireccion.Text,
                City = txtCiudad.Text
            };

            DialogResult = true;
            Close();
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
