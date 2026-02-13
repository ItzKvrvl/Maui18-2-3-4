using System.Threading.Tasks;

namespace r18z3
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private async void OnZapiszClicked(object? sender, EventArgs e)
        {
            string Powiadomienia = $"Push: {(PushSwitch.IsToggled ? "włączone" : "wyłączone")}\n" +
                                   $"Email: {(EmailSwitch.IsToggled ? "włączone" : "wyłączone")}\n" +
                                   $"SMS: {(SMSSwitch.IsToggled ? "włączone" : "wyłączone")}\n";

            string Wyglad = $"tryb ciemny: {(modeSwitch.IsToggled ? "Tak" : "Nie")}\n" +
                            $"rozmiar czcionki: {Math.Round(SliderFonts.Value, 2)}\n";

            string boxy = $"pliki cookies: {(UdostepnijCheckBox.IsChecked ? "włączone" : "wyłączone")}\n" +
                          $"reklamy: {(PersonalizujCheckBox.IsChecked ? "włączone" : "wyłączone")}\n";

            string FullMess = $"--Powiadomienia--\n{Powiadomienia}\n\n" +
                          $"--Wyglad--\n{Wyglad}\n\n" +
                          $"--Prywatnosc--\n{boxy}\n\n";

            await DisplayAlert("Udalo sie zapisac twoje ustawienia", FullMess,"ok");
        }
        private void OnSliderValueChanged(object? sender, EventArgs e)
        {
            LabelFontS.Text = $"Aktualny rozmiar czcionki: {Math.Round(SliderFonts.Value, 2)}"; 
            SemanticScreenReader.Announce(LabelFontS.Text);
        }

        private void OnModeToggled(object sender, ToggledEventArgs e)
        {
                Application.Current.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
        }
    }
}

/* ******************************************
nazwa funkcji: OnZapiszClicked
opis funkcji: Funkcja pobiera aktualny stan switchy i checkboxow i wyswietla alert
parametry: object? sender, EventArgs e
zwracany typ i wartosc: brak
autor: Karol S.
****************************************** */

/* ******************************************
nazwa funkcji: OnSliderValueChanged
opis funkcji: Funkcja pobiera aktualny stan suwaka i wyswietla jego wartosc
parametry: object? sender, EventArgs e
zwracany typ i wartosc: brak
autor: Karol S.
****************************************** */

/* ******************************************
nazwa funkcji: OnModeToggled
opis funkcji: Funkcja zmienia wizualny styl strony (ciemny/jasny) po zmianie w switchu
parametry: object? sender, EventArgs e
zwracany typ i wartosc: brak
autor: Karol S.
****************************************** */


