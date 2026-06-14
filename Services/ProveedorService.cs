using System.Collections.Generic;
using ProveedoresApp.Models;

namespace ProveedoresApp.Services
{
    public class ProveedorService
    {
        private List<Proveedor> proveedores = new();
        public List<Proveedor> ObtenerProveedores()
        {
            return proveedores;
        }

    }
}