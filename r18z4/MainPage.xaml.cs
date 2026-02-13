using Microsoft.Maui.Platform;
using System.Threading.Tasks;

namespace r18z4
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        //swith na wiecej osob
        void OnSwitchToggled(object sender, ToggledEventArgs e)
        {
            bool isOn = e.Value;

            if (isOn)
            {
                NapiwekOsoba.IsVisible = true;
                osoby.IsVisible = true;
            }
            else
            {
                NapiwekOsoba.IsVisible = false;
                osoby.IsVisible = false;
            }
        }

        //szybkie tipy
        private void Btn10_Clicked(object sender, EventArgs e) { SliderFonts.Value = 10; }
        private void Btn15_Clicked(object sender, EventArgs e) { SliderFonts.Value = 15; }
        private void Btn20_Clicked(object sender, EventArgs e) { SliderFonts.Value = 20; }
        
        //obliczenia napiwku, kwot itp
        private async void Obliczenia()
        {
            //slider-----------------------------
            var slider = Math.Round(SliderFonts.Value, 2);
            string sliderValue = slider.ToString();

            if (!string.IsNullOrWhiteSpace(sliderValue))
            {
                sliderValue = sliderValue.Trim();
                AktualnyNapiwek.Text = $"aktualny napiwek: {sliderValue}";
            }

            //obliczenia-------------------------
            if (!double.TryParse(kwota.Text, out double wartoscRachunku)) return;

            double procent = SliderFonts.Value;
            double kwotaNapiwku = wartoscRachunku * (procent / 100);
            double Lacznie = wartoscRachunku + kwotaNapiwku;

            Napiwek.Text = $"Napiwek: {Math.Round(kwotaNapiwku, 2)}";
            Suma.Text = $"Suma: {Math.Round(Lacznie, 2)}";

            if (PodzialSwitch.IsToggled && double.TryParse(osoby.Text, out double liczbaOsob) && liczbaOsob > 0)
            {
                double naOsobe = Lacznie / liczbaOsob;
                NapiwekOsoba.Text = $"Na osobe: {Math.Round(naOsobe, 2)}";
            }
        }
        private void OnChanged(object sender, EventArgs e)
        {
            Obliczenia();
        }
    }
}

/* ******************************************
nazwa funkcji: OnSwitchToggled
opis funkcji: Funkcja odpowiada za wyswietlenie ukrytych elementow po zmianie switcha
parametry: object? sender, EventArgs e
zwracany typ i wartosc: brak
autor: Karol S.
****************************************** */

/* ******************************************
nazwa funkcji: Btn10_Clicked, Btn15_Clicked, Btn20_Clicked
opis funkcji: Funkcje ustawiają wartosc suwaka po kliknieciu
parametry: object? sender, EventArgs e
zwracany typ i wartosc: SliderFonts.Value
autor: Karol S.
****************************************** */

/* ******************************************
nazwa funkcji: Obliczenia
opis funkcji: Glowna funkcja programu. Wyswietla aktualne wartosci pol i odpowiada za wsazystkie obliczenia
parametry: brak
zwracany typ i wartosc: brak
autor: Karol S.
****************************************** */

/* ******************************************
nazwa funkcji: OnChanged
opis funkcji: Funkcja uruchamia glowna czesc programu (f. Obliczenia) przy kazdej zmianie wartosci w polach
parametry: object sender, EventArgs e
zwracany typ i wartosc: brak
autor: Karol S.
****************************************** */