using System.Text.RegularExpressions;

namespace analiza_tekstu;

/************************************************
klasa:     AnalizatorTekstu
opis:      Klasa odpowiedzialna za analizę tekstu, w tym liczenie wyrazów, samogłosek, spółgłosek oraz palindromów.
pola:      Tytul - tytuł tekstu
           Tekst - zawartość tekstu
           Samogloski - tablica zawierająca samogłoski używane do analizy
           Spolgloski - tablica zawierająca spółgłosek używane do analizy
autor:     Patryk Skolimowski
************************************************/
public class AnalizatorTekstu
{
   public string Tytul { get; set; }
   public string Tekst { get; set; }
   private char[] Samogloski { get; } = new []{'a', 'e', 'i', 'o', 'u', 'y', 'ą', 'ę', 'ó'};
   private char[] Spolgloski { get; } = new []{'b', 'c', 'ć', 'd', 'f', 'g', 'h', 'j', 'k', 'l', 'ł', 'm', 'n', 'ń', 'p', 'q', 'r', 's', 'ś', 't', 'v', 'w', 'x', 'z', 'ź', 'ż'};
   
   public AnalizatorTekstu(string tytul, string tekst)
   {
      Tytul = tytul;

      // Normalizacja tekstu: usunięcie nadmiarowych spacji, konwersja do małych liter
      Tekst = NormaliujTekst(tekst);
   }

   
   /**********************************************
    nazwa funkcji: NormaliujTekst
    opis funkcji: Funkcja normalizuje tekst poprzez usunięcie nadmiarowych spacji, konwersję do małych liter oraz usunięcie znaków interpunkcyjnych.
    parametry:
         string tekst - tekst do normalizacji.
    zwracany typ i opis: string - znormalizowany tekst.
    autor: Patryk Skolimowski
    ***********************************************/ 
   private string NormaliujTekst(string tekst)
   {
      tekst = tekst.ToLower();
      tekst = Regex.Replace(tekst, @"[.,:;!?()\[\]{}\-\'""/\\]", ""); 
      Regex trimmer = new Regex(@"\s+");
      return trimmer.Replace(tekst, " ").Trim();
   }

   /**********************************************
    nazwa funkcji: Analizuj
    opis funkcji: Funkcja analizuje tekst, licząc liczbę wyrazów, samogłosek, spółgłosek oraz palindromów.
    parametry: brak
    zwracany typ i opis: StatystykiTekstu - obiekt zawierający wyniki analizy tekstu.
    autor: Patryk Skolimowski
    ***********************************************/
   public StatystykiTekstu Analizuj()
   {
      // Podziel na wyrazy
      string[] words = Tekst.Split(' ');
      StatystykiTekstu statystyki = new StatystykiTekstu();
      statystyki.LiczbaWyrazow = words.Length;

      // Tablica dwuwymiarowa: [0] - samogłoski, [1] - spółgłoski, [2] - palindromy
      int[,] analizaTab = new int[words.Length, 3];

      // Statystyki liter i długości wyrazów
      var czestotliwoscLiter = new Dictionary<char, int>();
      int sumaDlugosci = 0;
      string najdluzszyWyraz = "";

      for (int w = 0; w < words.Length; w++)
      {
         string word = words[w];
         int samogloski = 0;
         int spolgloski = 0;
         int palindrom = 0;

         // Sprawdzanie, czy to palindrom
         if (word.Length > 2 && new string(word.Reverse().ToArray()) == word)
         {
            palindrom = 1;
            statystyki.LiczbaPalindromow += 1;
         }

         // Statystyki długości
         sumaDlugosci += word.Length;
         if (word.Length > najdluzszyWyraz.Length)
            najdluzszyWyraz = word;

         // Statystyki liter
         foreach (char c in word)
         {
            if (char.IsLetter(c))
            {
               if (czestotliwoscLiter.ContainsKey(c))
                  czestotliwoscLiter[c]++;
               else
                  czestotliwoscLiter[c] = 1;
            }
         }

         // Pętla po każdym wyrazie, sprawdzenie, samogłosek i spółgłosek
         for (int i = 0; i < word.Length; i++)
         {
            if (Samogloski.Contains(word[i]))
            {
               samogloski++;
               statystyki.LiczbaSamoglosek += 1;
            }
            if (Spolgloski.Contains(word[i]))
            {
               spolgloski++;
               statystyki.LiczbaSpolglosek += 1;
            }
         }
         analizaTab[w, 0] = samogloski;
         analizaTab[w, 1] = spolgloski;
         analizaTab[w, 2] = palindrom;
      }
      statystyki.AnalizaTab = analizaTab;
      statystyki.Wyrazy = words;
      statystyki.CzestotliwoscLiter = czestotliwoscLiter;
      statystyki.SredniaDlugoscWyrazu = words.Length > 0 ? (double)sumaDlugosci / words.Length : 0.0;
      statystyki.NajdluzszyWyraz = najdluzszyWyraz;
      return statystyki;
   }
}