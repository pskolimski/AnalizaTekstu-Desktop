namespace analiza_tekstu;

/************************************************
klasa:     WyswietlaczWynikow 
opis:      Klasa odpowiedzialna za wyświetlanie wyników analizy tekstu.
pola:      brak 
autor:     Patryk Skolimowski 
************************************************/
public static class WyswietlaczWynikow
{
    /**********************************************
     nazwa funkcji: WygenerujWynik 
     opis funkcji: Funkcja generuje tekstowy wynik analizy statystyk tekstu.
     parametry: 
        StatystykiTekstu statystykiTekstu - obiekt zawierający statystyki tekstu do wygenerowania wyniku.
        bool szczegolowy - flaga określająca, czy wynik ma być szczegółowy (domyślnie false).
     zwracany typ i opis: string - wygenerowany tekstowy wynik analizy.
     autor: Patryk Skolimowski
     ***********************************************/
    public static string WygenerujWynik(StatystykiTekstu statystykiTekstu, bool szczegolowy = false)
    {
        string wynik = "";
        
        wynik += $"Liczba wyrazów: {statystykiTekstu.LiczbaWyrazow}\n";
        wynik += $"Liczba samogłosek: {statystykiTekstu.LiczbaSamoglosek}\n";
        wynik += $"Liczba spółgłosek: {statystykiTekstu.LiczbaSpolglosek}\n";
        wynik += $"Liczba palindromów: {statystykiTekstu.LiczbaPalindromow}\n";
        wynik += $"Średnia długość wyrazu: {statystykiTekstu.SredniaDlugoscWyrazu:F2}\n";
        wynik += $"Najdłuższy wyraz: {statystykiTekstu.NajdluzszyWyraz}\n";
        if (statystykiTekstu.CzestotliwoscLiter != null && statystykiTekstu.CzestotliwoscLiter.Count > 0)
        {
            var topLitery = statystykiTekstu.CzestotliwoscLiter.OrderByDescending(x => x.Value).Take(5);
            wynik += "Najczęstsze litery: ";
            foreach (var litera in topLitery)
            {
                wynik += $"{litera.Key}({litera.Value}) ";
            }
            wynik += "\n";
        }
        
        if (szczegolowy)
        {
            wynik += "\nSzczegółowa analiza wyrazów:\n";
            // Pobierz wyrazy z obiektu statystykiTekstu
            string[] wyrazy = statystykiTekstu.Wyrazy ?? Array.Empty<string>();
            for (int i = 0; i < wyrazy.Length; i++)
            {
                wynik += $"Wyraz {i + 1} ({wyrazy[i]}): Samogłoski: {statystykiTekstu.AnalizaTab[i, 0]}, Spółgłoski: {statystykiTekstu.AnalizaTab[i, 1]}, Palindrom: {(statystykiTekstu.AnalizaTab[i, 2] == 1 ? "tak" : "nie")}\n";
            }
        }
        
        return wynik;
    }
    
    /**********************************************
     nazwa funkcji: WyswietlWKonsoli 
     opis funkcji: Funkcja wyświetla statystyki tekstu na konsoli.
     parametry: 
        StatystykiTekstu statystykiTekstu - obiekt zawierający statystyki tekstu do wyświetlenia.
     zwracany typ i opis: void - funkcja nie zwraca żadnej wartości.
     autor: Patryk Skolimowski
     ***********************************************/ 
    public static void WyswietlWKonsoli(StatystykiTekstu statystykiTekstu)
    {
        string wynik = WygenerujWynik(statystykiTekstu, true);
        Console.WriteLine(wynik);
    }
}