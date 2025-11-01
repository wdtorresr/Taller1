using System.Text.RegularExpressions;

namespace TallerSemana1.Views;

public partial class InscripcionPage : ContentPage
{
    public InscripcionPage()
    {
        InitializeComponent();
        TipoPicker.ItemsSource = new List<string> { "CI", "RUC", "Pasaporte" };
    }


    
    void SoloNumeros_SiNoPasaporte(object sender, TextChangedEventArgs e)
    {
        if (TipoPicker.SelectedItem?.ToString() == "Pasaporte") return;
        var s = new string((e.NewTextValue ?? "").Where(char.IsDigit).ToArray());
        if (s != e.NewTextValue) ((Entry)sender).Text = s;
    }

    void SoloLetras(object sender, TextChangedEventArgs e)
    {
        var s = new string((e.NewTextValue ?? "")
            .Where(c => char.IsLetter(c) || c == ' ' || "ÁÉÍÓÚÜÑáéíóúüñ".Contains(c)).ToArray());
        if (s != e.NewTextValue) ((Entry)sender).Text = s;
    }

    bool EsCorreo(string s) =>
        Regex.IsMatch(s ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    // --- BOTONES ---
    async void OnGuardar(object sender, EventArgs e)
    {
        Msg.Text = "";

        var tipo = TipoPicker.SelectedItem?.ToString();
        if (string.IsNullOrEmpty(tipo)) { Msg.Text = "Seleccione tipo de identificación."; return; }

        var id = IdentEntry.Text?.Trim() ?? "";
        if (tipo != "Pasaporte" && id == "") { Msg.Text = "Ingrese identificación (solo números)."; return; }
        if (tipo == "CI" && id.Length != 10) { Msg.Text = "CI debe tener 10 dígitos."; return; }
        if (tipo == "RUC" && id.Length != 13) { Msg.Text = "RUC debe tener 13 dígitos."; return; }

        if (string.IsNullOrWhiteSpace(NombresEntry.Text)) { Msg.Text = "Ingrese nombres."; return; }
        if (string.IsNullOrWhiteSpace(ApellidosEntry.Text)) { Msg.Text = "Ingrese apellidos."; return; }

        if (!EsCorreo(CorreoEntry.Text)) { Msg.Text = "Correo inválido."; return; }
        if (CorreoEntry.Text?.Trim() != Correo2Entry.Text?.Trim()) { Msg.Text = "Los correos no coinciden."; return; }

        // Crear texto y guardar
        var texto = $@"=== INSCRIPCIÓN UISRAEL ===
Fecha: {DateTime.Now:yyyy-MM-dd HH:mm}
Tipo: {tipo}
Identificación: {id}
Nombres: {NombresEntry.Text}
Apellidos: {ApellidosEntry.Text}
Fecha: {FechaPicker.Date:yyyy-MM-dd}
Correo: {CorreoEntry.Text}";

        var path = Path.Combine(FileSystem.AppDataDirectory, $"inscripcion_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        File.WriteAllText(path, texto);

        await DisplayAlert("OK", $"Guardado en:\n{path}", "Aceptar");
    }

    void OnLimpiar(object sender, EventArgs e)
    {
        TipoPicker.SelectedIndex = -1;
        IdentEntry.Text = NombresEntry.Text = ApellidosEntry.Text = "";
        CorreoEntry.Text = Correo2Entry.Text = "";
        FechaPicker.Date = DateTime.Today;
        Msg.Text = "";
    }
}
