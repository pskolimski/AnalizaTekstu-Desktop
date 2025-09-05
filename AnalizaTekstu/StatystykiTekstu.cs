namespace analiza_tekstu;


/************************************************
klasa:     StatystykiTekstu
opis:      Klasa przechowująca statystyki tekstu, takie jak liczba wyrazów, samogłosek, spółgłosek oraz palindromów.
pola:      LiczbaWyrazow - liczba wyrazów w tekście
           LiczbaSamoglosek - liczba samogłosek w tekście
           LiczbaSpolglosek - liczba spółgłosek w tekście
           LiczbaPalindromow - liczba palindromów w tekście
           Wyrazy - tablica wyrazów z tekstu
           AnalizaTab - tablica dwuwymiarowa z analizą wyrazów (samogłoski, spółgłoski, palindromy)
           CzestotliwoscLiter - słownik z częstotliwością występowania liter
           SredniaDlugoscWyrazu - średnia długość wyrazów w tekście
           NajdluzszyWyraz - najdłuższy wyraz w tekście
autor:     Patryk Skolimowski
************************************************/
public class StatystykiTekstu
{
    public int LiczbaWyrazow { get; set; } = 0;
    public int LiczbaSamoglosek { get; set; } = 0;
    public int LiczbaSpolglosek { get; set; } = 0;
    public int LiczbaPalindromow { get; set; } = 0;
    public int[,] AnalizaTab { get; set; }
    public string[] Wyrazy { get; set; }
    public Dictionary<char, int> CzestotliwoscLiter { get; set; }
    public double SredniaDlugoscWyrazu { get; set; }
    public string NajdluzszyWyraz { get; set; }
}