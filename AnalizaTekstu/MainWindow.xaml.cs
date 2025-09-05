using System.IO;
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
using Microsoft.Win32;

namespace AnalizaTekstuDesktop;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void LoadButton_Click(object sender, RoutedEventArgs e)
    {
       OpenFileDialog openFileDialog = new OpenFileDialog();

       openFileDialog.Filter = "Pliki tekstowe (*.txt)|*.txt";
       openFileDialog.ShowDialog();
       
         if (openFileDialog.FileName != "")
         {
                string text = File.ReadAllText(openFileDialog.FileName, Encoding.UTF8);
                TextBox.Text = text;
         }
    }
    
    private void AnalyzeButton_Click(object sender, RoutedEventArgs e)
    {
        string inputText = TextBox.Text;
        if (string.IsNullOrWhiteSpace(inputText))
        {
            MessageBox.Show("Proszę wprowadzić tekst do analizy.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        
        analiza_tekstu.AnalizatorTekstu analizaTekstu = new analiza_tekstu.AnalizatorTekstu("Wczytany Tekst", inputText);
        var statystyki = analizaTekstu.Analizuj();
        string wynik = analiza_tekstu.WyswietlaczWynikow.WygenerujWynik(statystyki, DetailedResultCheckbox.IsChecked ?? false);

        ResultTextBox.Text = wynik;
    }

    private void SaveToFileButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ResultTextBox.Text))
        {
            MessageBox.Show("Brak wyników do zapisania. Proszę najpierw przeprowadzić analizę.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        
        SaveFileDialog saveFileDialog = new SaveFileDialog();
        saveFileDialog.Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*";
        
        if (saveFileDialog.ShowDialog() == true)
        {
            File.WriteAllText(saveFileDialog.FileName, ResultTextBox.Text, Encoding.UTF8);
        }
    }
}