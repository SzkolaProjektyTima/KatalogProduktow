// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Text;
// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Windows;
// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Windows.Controls;
// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Windows.Data;
// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Windows.Documents;
// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Windows.Input;
// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Windows.Media;
// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Windows.Media.Imaging;
// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Windows.Navigation;
// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Windows.Shapes;
// Dołącza przestrzeń nazw potrzebną do użycia wymienionych klas.
using System.Collections.ObjectModel;
// Ta linia jest pusta i oddziela fragmenty kodu.

// Określa przestrzeń nazw, w której znajduje się kod.
namespace KatalogProduktow4K
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
{
// Deklaruje klasę okna głównego i łączy ją z częścią wygenerowaną z XAML.
    public partial class MainWindow : Window
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
    {
// Ten komentarz opisuje kod, którego dotyczy.
        // Lista produktów przechowywana w pamięci programu.
// Deklaruje kolekcję produktów, której zmiany są widoczne w interfejsie.
        public ObservableCollection<Produkt> Produkty { get; } = new();
// Deklaruje konstruktor uruchamiany przy tworzeniu okna.
        public MainWindow()
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
        {
// Ten komentarz opisuje kod, którego dotyczy.
            // Tworzy kontrolki opisane w pliku MainWindow.xaml.
// Tworzy kontrolki zdefiniowane w pliku XAML.
            InitializeComponent();
// Wykonuje operację opisaną przez tę instrukcję C#.
            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
// Wykonuje operację opisaną przez tę instrukcję C#.
            KategorieComboBox.SelectedIndex = 0;
// Ta linia jest pusta i oddziela fragmenty kodu.

// Dodaje nowy produkt do kolekcji.
            Produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3500, Ilosc = 5, Kategoria = "Elektronika" });
// Dodaje nowy produkt do kolekcji.
            Produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });
// Ta linia jest pusta i oddziela fragmenty kodu.

// Ten komentarz opisuje kod, którego dotyczy.
            // Ustawia okno jako źródło danych dla wiązań w XAML.
// Ustawia tekst wyświetlany w odpowiedniej kontrolce.
            DataContext = this;
// Kończy bieżący blok kodu.
        }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Ten komentarz opisuje kod, którego dotyczy.
        // Obsługuje kliknięcie przycisku obliczania wartości.
// Deklaruje metodę obsługującą wskazane zdarzenie lub działanie.
        private void Oblicz(object sender, RoutedEventArgs e)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
        {
// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (string.IsNullOrWhiteSpace(NazwaTextBox.Text))
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Wyświetla użytkownikowi okno komunikatu.
                MessageBox.Show("Podaj nazwę produktu.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
// Kończy działanie bieżącej metody.
                return;
// Kończy bieżący blok kodu.
            }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Ustawia tekst wyświetlany w odpowiedniej kontrolce.
                WynikTextBlock.Text = "Niepoprawna wartość ceny";
// Wyświetla użytkownikowi okno komunikatu.
                MessageBox.Show("Podaj poprawną, nieujemną cenę.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
// Kończy działanie bieżącej metody.
                return;
// Kończy bieżący blok kodu.
            }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Ustawia tekst wyświetlany w odpowiedniej kontrolce.
                WynikTextBlock.Text = "Niepoprawna wartość ilości";
// Wyświetla użytkownikowi okno komunikatu.
                MessageBox.Show("Podaj poprawną, nieujemną ilość.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
// Kończy działanie bieżącej metody.
                return;
// Kończy bieżący blok kodu.
            }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Ten komentarz opisuje kod, którego dotyczy.
            // Pobiera wybraną kategorię albo ustawia wartość domyślną.
// Wykonuje operację opisaną przez tę instrukcję C#.
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";
// Ten komentarz opisuje kod, którego dotyczy.
            // Oblicza wartość zamówienia.
// Wykonuje operację opisaną przez tę instrukcję C#.
            double wartoscZamowienia = cena * ilosc;
// Ta linia jest pusta i oddziela fragmenty kodu.

// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (PromocjaCheckBox.IsChecked == true)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Ten komentarz opisuje kod, którego dotyczy.
                // Obniża wartość o 10 procent.
// Wykonuje operację opisaną przez tę instrukcję C#.
                wartoscZamowienia *= 0.9;
// Kończy bieżący blok kodu.
            }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Ten komentarz opisuje kod, którego dotyczy.
            // Wyświetla wynik w oknie.
// Ustawia tekst wyświetlany w odpowiedniej kontrolce.
            WynikTextBlock.Text = $"{NazwaTextBox.Text} ({kategoria}): {wartoscZamowienia:F2} zł";
// Kończy bieżący blok kodu.
        }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Ten komentarz opisuje kod, którego dotyczy.
        // Obsługuje dodawanie nowego produktu.
// Deklaruje metodę obsługującą wskazane zdarzenie lub działanie.
        private void DodajProdukt(object sender, RoutedEventArgs e)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
        {
// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (string.IsNullOrWhiteSpace(NazwaTextBox.Text))
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Wyświetla użytkownikowi okno komunikatu.
                MessageBox.Show("Podaj nazwę produktu.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
// Kończy działanie bieżącej metody.
                return;
// Kończy bieżący blok kodu.
            }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0 ||
// Próbuje przekształcić tekst na liczbę i sprawdza poprawność danych.
                !int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Wyświetla użytkownikowi okno komunikatu.
                MessageBox.Show("Podaj poprawną, nieujemną cenę i ilość.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
// Kończy działanie bieżącej metody.
                return;
// Kończy bieżący blok kodu.
            }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Wykonuje operację opisaną przez tę instrukcję C#.
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";
// Dodaje nowy produkt do kolekcji.
            Produkty.Add(new Produkt { Nazwa = NazwaTextBox.Text, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });
// Kończy bieżący blok kodu.
        }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Ten komentarz opisuje kod, którego dotyczy.
        // Obsługuje usuwanie zaznaczonego produktu.
// Deklaruje metodę obsługującą wskazane zdarzenie lub działanie.
        private void UsunProdukt(object sender, RoutedEventArgs e)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
        {
// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (ListaProduktow.SelectedItem is Produkt wybranyProdukt)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Wyświetla użytkownikowi okno komunikatu.
                MessageBoxResult wynik = MessageBox.Show(
// Wykonuje operację opisaną przez tę instrukcję C#.
                    $"Czy na pewno chcesz usunąć produkt: {wybranyProdukt.Nazwa}?",
// Wykonuje operację opisaną przez tę instrukcję C#.
                    "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);
// Ta linia jest pusta i oddziela fragmenty kodu.

// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
                if (wynik == MessageBoxResult.Yes)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
                {
// Usuwa wskazany produkt z kolekcji.
                    Produkty.Remove(wybranyProdukt);
// Kończy bieżący blok kodu.
                }
// Kończy bieżący blok kodu.
            }
// Wykonuje operację opisaną przez tę instrukcję C#.
            else
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Wyświetla użytkownikowi okno komunikatu.
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
// Kończy bieżący blok kodu.
            }
// Kończy bieżący blok kodu.
        }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Ten komentarz opisuje kod, którego dotyczy.
        // Wczytuje dane produktu po wybraniu go na liście.
// Deklaruje metodę obsługującą wskazane zdarzenie lub działanie.
        private void PokazZaznaczony(object sender, SelectionChangedEventArgs e)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
        {
// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (ListaProduktow.SelectedItem is not Produkt produkt)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Kończy działanie bieżącej metody.
                return;
// Kończy bieżący blok kodu.
            }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Ustawia tekst wyświetlany w odpowiedniej kontrolce.
            NazwaTextBox.Text = produkt.Nazwa;
// Ustawia tekst wyświetlany w odpowiedniej kontrolce.
            CenaTextBox.Text = produkt.Cena.ToString("F2");
// Ustawia tekst wyświetlany w odpowiedniej kontrolce.
            IloscTextBox.Text = produkt.Ilosc.ToString();
// Wykonuje operację opisaną przez tę instrukcję C#.
            KategorieComboBox.SelectedItem = produkt.Kategoria;
// Kończy bieżący blok kodu.
        }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Ten komentarz opisuje kod, którego dotyczy.
        // Zapisuje zmiany w zaznaczonym produkcie.
// Deklaruje metodę obsługującą wskazane zdarzenie lub działanie.
        private void Zapisz(object sender, RoutedEventArgs e)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
        {
// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (ListaProduktow.SelectedItem is not Produkt produkt)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Wyświetla użytkownikowi okno komunikatu.
                MessageBox.Show("Nie wybrano produktu do zapisania.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
// Kończy działanie bieżącej metody.
                return;
// Kończy bieżący blok kodu.
            }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (string.IsNullOrWhiteSpace(NazwaTextBox.Text))
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Wyświetla użytkownikowi okno komunikatu.
                MessageBox.Show("Podaj nazwę produktu.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
// Kończy działanie bieżącej metody.
                return;
// Kończy bieżący blok kodu.
            }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Sprawdza warunek i wykonuje blok poniżej, jeśli jest prawdziwy.
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0 ||
// Próbuje przekształcić tekst na liczbę i sprawdza poprawność danych.
                !int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
// Rozpoczyna blok kodu należący do poprzedniej deklaracji.
            {
// Wyświetla użytkownikowi okno komunikatu.
                MessageBox.Show("Podaj poprawną, nieujemną cenę i ilość.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
// Kończy działanie bieżącej metody.
                return;
// Kończy bieżący blok kodu.
            }
// Ta linia jest pusta i oddziela fragmenty kodu.

// Wykonuje operację opisaną przez tę instrukcję C#.
            produkt.Nazwa = NazwaTextBox.Text;
// Wykonuje operację opisaną przez tę instrukcję C#.
            produkt.Cena = cena;
// Wykonuje operację opisaną przez tę instrukcję C#.
            produkt.Ilosc = ilosc;
// Wykonuje operację opisaną przez tę instrukcję C#.
            produkt.Kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";
// Ustawia tekst wyświetlany w odpowiedniej kontrolce.
            WynikTextBlock.Text = $"Zapisano zmiany dla produktu: {produkt.Nazwa}";
// Wykonuje operację opisaną przez tę instrukcję C#.
            ListaProduktow.Items.Refresh();
// Kończy bieżący blok kodu.
        }
// Kończy bieżący blok kodu.
    }
// Kończy bieżący blok kodu.
}
