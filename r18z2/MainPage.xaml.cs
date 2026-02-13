namespace r18z2
{
    public partial class MainPage : ContentPage
    {
        int correct = 0;
        char emailChar = '@';
        public MainPage()
        {
            InitializeComponent();
        }
        private async void OnClicked(object? sender, EventArgs e)
        {
            if (ImieNazwisko.Text != string.Empty) { correct++; }
            if (Email.Text != string.Empty && Email.Text.Contains(emailChar)) { correct++; }
            if (Temat.Text != string.Empty) { correct++; }
            if (Tresc.Text != string.Empty) { correct++; }

            if (correct == 4) { await DisplayAlert("Formularz został przesłany", "Wszystko się zgadza", "ok"); }
            else if (correct <= 3) { await DisplayAlert("Formularz nie zostal przeslany", "Podane Dane sa niewlasciwe", "ok"); }
            correct = 0;
        }
    }
}

/* ******************************************
nazwa funkcji: OnClicked
opis funkcji: Funkcja sprawdza czy wszystkie dane są poprawnie wprowadzone i wyswietla odpowiedni alert
parametry: object? sender, EventArgs e
zwracany typ i wartosc: brak
autor: Karol S.
****************************************** */
