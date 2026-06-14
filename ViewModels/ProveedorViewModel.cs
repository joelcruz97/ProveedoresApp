using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProveedoresApp.Models;
using ProveedoresApp.Services;
using System.Collections.ObjectModel;

namespace ProveedoresApp.ViewModels
{
    public partial class ProveedorViewModel : ObservableObject
    {
        private readonly ProveedorService _service;
        public ProveedorViewModel()
        {
            _service = new ProveedorService();
            Proveedores = new ObservableCollection<Proveedor>();
        }
        [ObservableProperty]
        private string nombre = string.Empty;
        [ObservableProperty]
        private string telefono = string.Empty;
        [ObservableProperty]
        private string correo = string.Empty;
        [ObservableProperty]
        private string direccion = string.Empty;
        [ObservableProperty]
        private Proveedor? proveedorSeleccionado;

        public ObservableCollection<Proveedor> Proveedores { get; set; }

        [RelayCommand]
        private void AgregarProveedor()
        {
            var proveedor = new Proveedor
            {
                Nombre = Nombre,
                Telefono = Telefono,
                Correo = Correo,
                Direccion = Direccion
            };
            Proveedores.Add(proveedor);
            LimpiarCampos();
        }

        [RelayCommand]
        private void SeleccionarProveedor(Proveedor proveedor)
        {
            if (proveedor == null)
                return;

            ProveedorSeleccionado = proveedor;

            Nombre = proveedor.Nombre;
            Telefono = proveedor.Telefono;
            Correo = proveedor.Correo;
            Direccion = proveedor.Direccion;
        }

        [RelayCommand]
        private void ActualizarProveedor()
        {
            if (ProveedorSeleccionado == null)
                return;

            int indice = Proveedores.IndexOf(ProveedorSeleccionado);

            if (indice >= 0)
            {
                Proveedores[indice] = new Proveedor
                {
                    Nombre = Nombre,
                    Telefono = Telefono,
                    Correo = Correo,
                    Direccion = Direccion
                };
            }

            LimpiarCampos();
            ProveedorSeleccionado = null;
        }

        [RelayCommand]
        private void EliminarProveedor()
        {
            if (ProveedorSeleccionado == null)
                return;

            Proveedores.Remove(ProveedorSeleccionado);

            LimpiarCampos();

            ProveedorSeleccionado = null;
        }

        partial void OnProveedorSeleccionadoChanged(Proveedor? value)
        {
            if (value == null)
                return;

            Nombre = value.Nombre;
            Telefono = value.Telefono;
            Correo = value.Correo;
            Direccion = value.Direccion;
        }

        private void LimpiarCampos()
        {
            Nombre = string.Empty;
            Telefono = string.Empty;
            Correo = string.Empty;
            Direccion = string.Empty;
        }
    }
}