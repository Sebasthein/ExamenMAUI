using sgudinoExamen.Models;

namespace sgudinoExamen.Views;

public partial class Registro : ContentPage
{
    private string _usuario;

    public Registro(string usuario)
    {
        InitializeComponent();
        _usuario = usuario;
        UsuarioLabel.Text = $"Usuario Conectado: {_usuario}";
    }

    public Registro()
    {
        InitializeComponent();
    }

    private async void OnCalcularPagoClicked(object sender, EventArgs e)
    {
        // Monto inicial es 45 (15% de 300)
        double montoInicial = 45;
        double montoTotal = 300;
        double montoRestante = montoTotal - montoInicial; // 300 - 45 = 255
        double cuotaMensualSinInteres = montoRestante / 3; // 255 / 3 = 85
        double CuotaMensualConInteres = cuotaMensualSinInteres * 1.05; // 5% de interés

        ResultadoEntry.Text = CuotaMensualConInteres.ToString("F2");
        await DisplayAlert("Cálculo", $"Cuota mensual calculada: ${CuotaMensualConInteres:F2}", "OK");
    }

    private async void OnVerResumenClicked(object sender, EventArgs e)
    {
        // Calcular pago total: 3 cuotas mensuales + monto inicial
        double cuotaMensual = double.Parse(ResultadoEntry.Text);
        double montoInicial = double.Parse(MontoInicialEntry.Text);
        double pagoTotal = (cuotaMensual * 3) + montoInicial;

        // Recopilar datos del formulario
        var registroData = new RegistroData
        {
            Usuario = _usuario,
            Nombre = NombreEntry.Text,
            Apellido = ApellidoEntry.Text,
            VA = VAPicker.SelectedItem?.ToString(),
            Fecha = FechaPicker.Date.ToString("dd/MM/yyyy"),
            Ciudad = CiudadPicker.SelectedItem?.ToString(),
            MontoInicial = MontoInicialEntry.Text,
            CuotaMensual = ResultadoEntry.Text,
            PagoTotal = pagoTotal.ToString("F2")
        };

        await Navigation.PushAsync(new Resumen(registroData));
    }
    
}