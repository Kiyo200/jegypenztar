using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace JegyvasarloApp
{
    public partial class MainWindow : Window
    {
        const int ArPerJegy = 3500;
        string fajl = "vasarlasok.txt";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnSzamol_Click(object sender, RoutedEventArgs e)
        {
            string nev = txtNev.Text.Trim();
            string email = txtEmail.Text.Trim();
            string eloadas = (cmbEloadas.SelectedItem as ComboBoxItem)?.Content.ToString();
            string darabText = txtDarab.Text.Trim();


            if (string.IsNullOrEmpty(nev) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(eloadas) || string.IsNullOrEmpty(darabText))
            {
                MessageBox.Show("Töltsd ki az összes mezőt!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(darabText, out int darab))
            {
                MessageBox.Show("Kérem egész számot adjon meg a jegyek darabszámához", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else if (darab <= 0)
            {
                MessageBox.Show("A jegyek darabszámának pozitív számnak kell lennie!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int osszeg = darab * ArPerJegy;
            lblOsszeg.Content = $"Fizetendő: {osszeg} Ft";


            string sor = $"{nev};{email};{eloadas};{darab};{osszeg}";
            File.AppendAllText(fajl, sor + Environment.NewLine);

            MessageBox.Show("Vásárlás mentve!", "Siker", MessageBoxButton.OK, MessageBoxImage.Information);


            txtNev.Clear();
            txtEmail.Clear();
            txtDarab.Clear();
            cmbEloadas.SelectedIndex = -1;
        }

        private void btnBetolt_Click(object sender, RoutedEventArgs e)
        {
            lstVasarlasok.Items.Clear();

            if (!File.Exists(fajl))
            {
                MessageBox.Show("Nincs korábbi vásárlás.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            foreach (var sor in File.ReadAllLines(fajl))
            {
                lstVasarlasok.Items.Add(sor);

            }
        }




    }
}
