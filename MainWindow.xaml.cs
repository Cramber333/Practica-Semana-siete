using practSemSiete;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace practicaSemSiete
{
    public partial class MainWindow : Window
    {
        NorthwindConnection contexto = new NorthwindConnection();

   
        CollectionViewSource vistaClientes;

        public MainWindow()
        {
            InitializeComponent();
            vistaClientes = (CollectionViewSource)FindResource("vistaClientes");
        }

        
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            contexto.Customers.Load();
            vistaClientes.Source = contexto.Customers.Local; 
        }

        private void ComandoPrimero(object sender, ExecutedRoutedEventArgs e)
        {
            vistaClientes.View.MoveCurrentToFirst();
        }

        private void ComandoAnterior(object sender, ExecutedRoutedEventArgs e)
        {
            vistaClientes.View.MoveCurrentToPrevious();
        }

        private void ComandoSiguiente(object sender, ExecutedRoutedEventArgs e)
        {
            vistaClientes.View.MoveCurrentToNext();
        }

        private void ComandoUltimo(object sender, ExecutedRoutedEventArgs e)
        {
            vistaClientes.View.MoveCurrentToLast();
        }


        private void ComandoAgregar(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                AgregarCliente ventana = new AgregarCliente
                {
                    Owner = this
                };

                if (ventana.ShowDialog() == true)
                {
                    Customers nuevo = ventana.NuevoCliente;
                    contexto.Customers.Add(nuevo);
                    contexto.SaveChanges();
                    vistaClientes.View.Refresh();
                    MessageBox.Show("Cliente agregado correctamente.", "Éxito");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar cliente: " + ex.Message, "Error");
            }
        }


        private void ComandoGuardar(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                contexto.SaveChanges();
                MessageBox.Show("Cambios guardados correctamente.", "Éxito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los cambios: " + ex.Message, "Error");
            }
        }

      
        private void ComandoEliminar(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var cliente = vistaClientes.View.CurrentItem as Customers;
                if (cliente != null)
                {
                    if (MessageBox.Show($"¿Desea eliminar el cliente '{cliente.CompanyName}'?",
                        "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        contexto.Customers.Remove(cliente);
                        contexto.SaveChanges();
                        vistaClientes.View.Refresh();
                        MessageBox.Show("Cliente eliminado correctamente.", "Éxito");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar cliente: " + ex.Message, "Error");
            }
        }

        
        private void ComandoCancelar(object sender, ExecutedRoutedEventArgs e)
        {
            foreach (var entrada in contexto.ChangeTracker.Entries())
            {
                switch (entrada.State)
                {
                    case EntityState.Modified:
                    case EntityState.Deleted:
                        entrada.State = EntityState.Unchanged;
                        break;
                    case EntityState.Added:
                        entrada.State = EntityState.Detached;
                        break;
                }
            }

            vistaClientes.View.Refresh();
            MessageBox.Show("Cambios cancelados.", "Información");
        }

        
        private void ComandoNuevoPedido(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var clienteActual = vistaClientes.View.CurrentItem as Customers;
                if (clienteActual == null)
                {
                    MessageBox.Show("Debe seleccionar un cliente antes de crear un pedido.", "Atención");
                    return;
                }

                AgregarPedido ventana = new AgregarPedido(clienteActual.CustomerID)
                {
                    Owner = this
                };

                if (ventana.ShowDialog() == true)
                {
                    Orders nuevoPedido = ventana.NuevoPedido;
                    contexto.Orders.Add(nuevoPedido);
                    contexto.SaveChanges();
                    vistaClientes.View.Refresh();
                    MessageBox.Show("Pedido agregado correctamente.", "Éxito");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar pedido: " + ex.Message, "Error");
            }
        }
    }
}
