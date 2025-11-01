namespace TallerSemana1.Views;

public partial class LoginPage : ContentPage
{
    const string USER = "admin";
    const string PASS = "admin123";

    public LoginPage() => InitializeComponent();

    async void OnLogin(object sender, EventArgs e)
    {
        if (UserEntry.Text == USER && PassEntry.Text == PASS)
            await Navigation.PushAsync(new InscripcionPage());
        else
            Msg.Text = "Credenciales: admin / admin123";
    }
}
