namespace INF04_2023_Czerwiec_Desktopowka
{
    public partial class MainPage : ContentPage
    {
        double price = 1;
        string imageType = "";
        public MainPage()
        {
            InitializeComponent();
        }

        //****************************
        // nazwa funkcji: radio_CheckedChanged
        // parametry wejściowe: sender - obiekt wywołujący funkcje
        //                      e - argumenty wywołującego obiektu
        // wartość zwracana: brak
        // informacje: ustawianie ceny przesyłki po wybranym radiobutton oraz ustawienie zdjęcia przesyłki
        // autor: Paweł
        //****************************
        private void radio_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;
            switch (radioButton.Value)
            {
                case "1":
                    price = 1;
                    imageType = "pocztowka.png";
                    break;
                case "2":
                    price = 1.5;
                    imageType = "list.png";
                    break;
                case "3":
                    price = 10;
                    imageType = "paczka.png";
                    break;
            }
        }

        //****************************
        // nazwa funkcji: priceButton_Clicked
        // parametry wejściowe: sender - obiekt wywołujący funkcje
        //                      e - argumenty wywołującego obiektu
        // wartość zwracana: brak
        // informacje: wyświetlanie ceny przesyłki i zdjęcia typu przesyłki
        // autor: Paweł
        //****************************
        private void priceButton_Clicked(object sender, EventArgs e)
        {
            displayPrice.Text = $"Cena: {price}zł";
            imagePackage.Source = imageType;
        }

        //****************************
        // nazwa funkcji: confirmButton_Clicked
        // parametry wejściowe: sender - obiekt wywołujący funkcje
        //                      e - argumenty wywołującego obiektu
        // wartość zwracana: brak
        // informacje: walidacja kodu pocztowego
        // autor: Paweł
        //****************************
        private void confirmButton_Clicked(object sender, EventArgs e)
        {
            if (postalCode.Text.Trim().Length != 5)
            {
                displayError.Text = "Nieprawidłowa liczba cyfr w kodzie pocztowym";
                return;
            }

            if(!postalCode.Text.Trim().All(char.IsDigit)) 
            {
                displayError.Text = "Kod pocztowy powinien składać się z samych cyfr";
                return;
            }

            displayError.Text = "Dane przesyłki zostały wprowadzone";
        }
    }
}
