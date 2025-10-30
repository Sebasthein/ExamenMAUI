namespace sgudinoExamen.Views;

public partial class Login : ContentPage
{
    private string? username;
    private string? password;

    private readonly string[,] userCredentials = new string[3, 2]
    {
        { "estudiante2025", "moviles" },
        { "uisrael", "2025" },
        { "sistemas", "2025_1" }
    };

    public Login()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        username = UsernameEntry.Text;
        password = PasswordEntry.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            DisplayAlert("Error", "Por favor ingrese tanto usuario como contraseña.", "OK");
            return;
        }

        bool isValid = false;
        for (int i = 0; i < userCredentials.GetLength(0); i++)
        {
            if (userCredentials[i, 0] == username && userCredentials[i, 1] == password)
            {
                isValid = true;
                break;
            }
        }

        if (isValid)
        {
            // Navigate to Registro page with user data
            await Navigation.PushAsync(new Registro(username));
        }
        else
        {
            DisplayAlert("Inicio de Sesión Fallido", "Usuario o contraseña inválidos.", "OK");
        }
    }

    private void OnAboutClicked(object sender, EventArgs e)
    {
        DisplayAlert("Acerca de", "Creado por Sebastian Gudiño\nUISRAEL 2025", "OK");
    }
}