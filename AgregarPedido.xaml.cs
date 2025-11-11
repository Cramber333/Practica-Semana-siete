using practSemSiete;
using System;
using System.Windows;

namespace practicaSemSiete
{
    public partial class AgregarPedido : Window
    {
        public Orders NuevoPedido { get; private set; }

        public AgregarPedido(string idCliente)
        {
            InitializeComponent();
            txtCliente.Text = idCliente;
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (!dpPedido.SelectedDate.HasValue || !dpRequerida.SelectedDate.HasValue)
            {
                MessageBox.Show("Debe ingresar ambas fechas (pedido y requerida).", "Error");
                return;
            }

            decimal flete = 0;
            if (!decimal.TryParse(txtFlete.Text, out flete))
            {
                MessageBox.Show("El valor del flete debe ser numérico.", "Error");
                return;
            }

            NuevoPedido = new Orders
            {
                CustomerID = txtCliente.Text,
                OrderDate = dpPedido.SelectedDate.Value,
                RequiredDate = dpRequerida.SelectedDate.Value,
                Freight = flete,
                ShipCity = txtCiudadEnvio.Text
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
