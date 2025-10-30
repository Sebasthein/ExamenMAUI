using sgudinoExamen.Models;

namespace sgudinoExamen.Views;

public partial class Resumen : ContentPage
{
    private RegistroData _registroData;

    public Resumen(RegistroData registroData)
    {
        InitializeComponent();
        _registroData = registroData;
        UsuarioResumenLabel.Text = $"Usuario Conectado: {_registroData.Usuario}";
    }

    public Resumen()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadResumenData();
    }

    private void LoadResumenData()
    {
        if (_registroData != null)
        {
            NombreLabel.Text = _registroData.Nombre;
            ApellidoLabel.Text = _registroData.Apellido;
            VALabel.Text = _registroData.VA;
            FechaLabel.Text = _registroData.Fecha;
            CiudadLabel.Text = _registroData.Ciudad;
            MontoInicialLabel.Text = $"${_registroData.MontoInicial}";
            CuotaMensualLabel.Text = $"${_registroData.CuotaMensual}";
            PagoTotalLabel.Text = $"${_registroData.PagoTotal}";
        }
    }

    private async void OnCerrarSesionClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Cerrar sesión", "¿Está seguro que desea cerrar sesión?", "Sí", "No");
        if (confirm)
        {
            await Navigation.PopToRootAsync();
        }
    }
}