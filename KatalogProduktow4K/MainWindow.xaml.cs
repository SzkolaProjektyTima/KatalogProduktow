using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;

namespace KatalogProduktow4K
{
    public partial class MainWindow : Window
    {
        // Lista produktów przechowywana w pamięci programu.
        public ObservableCollection<Produkt> Produkty { get; } = new();
        public MainWindow()
        {
            // Tworzy kontrolki opisane w pliku MainWindow.xaml.
            InitializeComponent();
            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            KategorieComboBox.SelectedIndex = 0;

            Produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3500, Ilosc = 5, Kategoria = "Elektronika" });
            Produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });

            // Ustawia okno jako źródło danych dla wiązań w XAML.
            DataContext = this;
        }

        // Obsługuje kliknięcie przycisku obliczania wartości.
        private void Oblicz(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NazwaTextBox.Text))
            {
                MessageBox.Show("Podaj nazwę produktu.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ceny";
                MessageBox.Show("Podaj poprawną, nieujemną cenę.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ilości";
                MessageBox.Show("Podaj poprawną, nieujemną ilość.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Pobiera wybraną kategorię albo ustawia wartość domyślną.
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";
            // Oblicza wartość zamówienia.
            double wartoscZamowienia = cena * ilosc;

            if (PromocjaCheckBox.IsChecked == true)
            {
                // Obniża wartość o 10 procent.
                wartoscZamowienia *= 0.9;
            }

            // Wyświetla wynik w oknie.
            WynikTextBlock.Text = $"{NazwaTextBox.Text} ({kategoria}): {wartoscZamowienia:F2} zł";
        }

        // Obsługuje dodawanie nowego produktu.
        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NazwaTextBox.Text))
            {
                MessageBox.Show("Podaj nazwę produktu.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0 ||
                !int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                MessageBox.Show("Podaj poprawną, nieujemną cenę i ilość.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";
            Produkty.Add(new Produkt { Nazwa = NazwaTextBox.Text, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });
        }

        // Obsługuje usuwanie zaznaczonego produktu.
        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt wybranyProdukt)
            {
                MessageBoxResult wynik = MessageBox.Show(
                    $"Czy na pewno chcesz usunąć produkt: {wybranyProdukt.Nazwa}?",
                    "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (wynik == MessageBoxResult.Yes)
                {
                    Produkty.Remove(wybranyProdukt);
                }
            }
            else
            {
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Wczytuje dane produktu po wybraniu go na liście.
        private void PokazZaznaczony(object sender, SelectionChangedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt produkt)
            {
                return;
            }

            NazwaTextBox.Text = produkt.Nazwa;
            CenaTextBox.Text = produkt.Cena.ToString("F2");
            IloscTextBox.Text = produkt.Ilosc.ToString();
            KategorieComboBox.SelectedItem = produkt.Kategoria;
        }

        // Zapisuje zmiany w zaznaczonym produkcie.
        private void Zapisz(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt produkt)
            {
                MessageBox.Show("Nie wybrano produktu do zapisania.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(NazwaTextBox.Text))
            {
                MessageBox.Show("Podaj nazwę produktu.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0 ||
                !int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                MessageBox.Show("Podaj poprawną, nieujemną cenę i ilość.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            produkt.Nazwa = NazwaTextBox.Text;
            produkt.Cena = cena;
            produkt.Ilosc = ilosc;
            produkt.Kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";
            WynikTextBlock.Text = $"Zapisano zmiany dla produktu: {produkt.Nazwa}";
            ListaProduktow.Items.Refresh();
        }
    }
}
