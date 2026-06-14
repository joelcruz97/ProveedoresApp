using ProveedoresApp.ViewModels;

namespace ProveedoresApp.Views;

public partial class ProveedorView : ContentPage
{
    public ProveedorView()
    {
        InitializeComponent();

        BindingContext = new ProveedorViewModel();
    }
}