using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace cwiczeniaWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void slMotywacja_ValueChanged(object sender, RoutedPropertyChangedEventArgs
<double> e)
        {
            if (txtMotywacja != null)
            {
                txtMotywacja.Text = slMotywacja.Value.ToString();
            }
        }

        private void BtnZapisz_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImie.Text) ||
                string.IsNullOrWhiteSpace(txtNazwisko.Text) ||
                string.IsNullOrWhiteSpace(txtKlasa.Text))
            {
                MessageBox.Show("Proszę wypełnić wszystkie pola tekstowe (Imię, Nazwisko, Klasa).", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbKolo.SelectedItem == null)
            {
                MessageBox.Show("Proszę wybrać koło zainteresowań.", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpDataUrodzenia.SelectedDate == null)
            {
                MessageBox.Show("Proszę wybrać datę urodzenia.", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (rbBrak.IsChecked == false && rbPoczatkujacy.IsChecked == false &&
                rbSredni.IsChecked == false && rbZaawansowany.IsChecked == false)
            {
                MessageBox.Show("Proszę wybrać poziom doświadczenia.", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbZgoda.IsChecked == false)
            {
                MessageBox.Show("Zgoda rodziców/opiekunów jest wymagana do rejestracji!", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (lbDni.SelectedItems.Count == 0)
            {
                MessageBox.Show("Proszę wybrać co najmniej jeden preferowany dzień spotkań z listy.", "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            StringBuilder wynik = new StringBuilder();
            wynik.AppendLine("DANE UCZNIA:");
            wynik.AppendLine($"Imię i nazwisko: {txtImie.Text} {txtNazwisko.Text}");
            wynik.AppendLine($"Klasa: {txtKlasa.Text}");
            wynik.AppendLine($"Data urodzenia: {dpDataUrodzenia.SelectedDate.Value.ToShortDateString()}");

            wynik.AppendLine("\nSZCZEGÓŁY KOŁA:");
            wynik.AppendLine($"Wybrane koło: {((ComboBoxItem)cmbKolo.SelectedItem).Content}");

            string poziom = "";
            if (rbBrak.IsChecked == true) poziom = "Brak doświadczenia";
            else if (rbPoczatkujacy.IsChecked == true) poziom = "Początkujący";
            else if (rbSredni.IsChecked == true) poziom = "Średniozaawansowany";
            else if (rbZaawansowany.IsChecked == true) poziom = "Zaawansowany";
            wynik.AppendLine($"Poziom doświadczenia: {poziom}");

            wynik.AppendLine($"Poziom motywacji: {slMotywacja.Value}/10");

            wynik.AppendLine("\nOPCJE DODATKOWE:");
            wynik.AppendLine($"- Własny sprzęt: {(cbSprzet.IsChecked == true ? "Tak" : "Nie")}");
            wynik.AppendLine($"- Chęć udziału w zawodach: {(cbZawody.IsChecked == true ? "Tak" : "Nie")}");
            wynik.AppendLine($"- Powiadomienia e-mail: {(cbPowiadomienia.IsChecked == true ? "Tak" : "Nie")}");

            wynik.AppendLine("\nPREFEROWANE DNI:");
            foreach (ListBoxItem item in lbDni.SelectedItems)
            {
                wynik.AppendLine($"- {item.Content}");
            }

            txtWynik.Text = wynik.ToString();
            MessageBox.Show("Uczeń został pomyślnie zarejestrowany!", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnWyczysc_Click(object sender, RoutedEventArgs e)
        {
            txtImie.Clear();
            txtNazwisko.Clear();
            txtKlasa.Clear();

            cmbKolo.SelectedIndex = -1;
            dpDataUrodzenia.SelectedDate = null;

            rbBrak.IsChecked = false;
            rbPoczatkujacy.IsChecked = false;
            rbSredni.IsChecked = false;
            rbZaawansowany.IsChecked = false;

            cbZgoda.IsChecked = false;
            cbSprzet.IsChecked = false;
            cbZawody.IsChecked = false;
            cbPowiadomienia.IsChecked = false;

            slMotywacja.Value = 1;
            lbDni.UnselectAll();

            txtWynik.Text = "Brak danych do wyświetlenia.";
        }

        private void BtnZamknij_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult odp = MessageBox.Show("Czy na pewno chcesz zamknąć program?", "Zamykanie", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (odp == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}