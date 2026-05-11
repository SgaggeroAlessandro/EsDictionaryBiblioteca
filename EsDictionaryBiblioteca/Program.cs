using EsDictionaryBiblioteca;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, CLibro> biblioteca = new Dictionary<string, CLibro>();

        biblioteca.Add("978-88-01", new CLibro("978-88-01", "Il Nome della Rosa", "Umberto Eco", 1980));
        biblioteca.Add("978-88-02", new CLibro("978-88-02", "Se questo è un uomo", "Primo Levi", 1947));
        biblioteca.Add("978-88-03", new CLibro("978-88-03", "I Promessi Sposi", "Alessandro Manzoni", 1827));
        biblioteca.Add("978-88-04", new CLibro("978-88-04", "Divina Commedia", "Dante Alighieri", 1320));
        biblioteca.Add("978-88-05", new CLibro("978-88-05", "Il Piccolo Principe", "Antoine de Saint-Exupéry", 1943));

        bool continua = true;

        while (continua == true)
        {
            Console.WriteLine("1. Cerca libro per ISBN");
            Console.WriteLine("2. Aggiungi nuovo libro");
            Console.WriteLine("3. Modifica titolo di un libro");
            Console.WriteLine("4. Rimuovi libro");
            Console.WriteLine("5. Stampa intero catalogo");
            Console.WriteLine("0. Esci");
            Console.Write("Scelta: ");
            string scelta = Console.ReadLine();

            switch (scelta)
            {
                case "1":
                    Console.Write("Inserisci ISBN: ");
                    string isbnRicerca = Console.ReadLine();
                    if (biblioteca.ContainsKey(isbnRicerca) == true)
                    {
                        Console.WriteLine(biblioteca[isbnRicerca].InfoLibro());
                    }
                    else
                    {
                        Console.WriteLine("Libro non presente in biblioteca.");
                    }
                    break;

                case "2":
                    Console.Write("ISBN: ");
                    string nuovoIsbn = Console.ReadLine();
                    if (biblioteca.ContainsKey(nuovoIsbn) == false)
                    {
                        Console.Write("Titolo: ");
                        string titolo = Console.ReadLine();
                        Console.Write("Autore: ");
                        string autore = Console.ReadLine();
                        Console.Write("Anno: ");
                        int anno = int.Parse(Console.ReadLine());

                        biblioteca.Add(nuovoIsbn, new CLibro(nuovoIsbn, titolo, autore, anno));
                    }
                    break;

                case "3":
                    Console.Write("Inserisci ISBN del libro da modificare: ");
                    string isbnMod = Console.ReadLine();
                    if (biblioteca.ContainsKey(isbnMod) == true)
                    {
                        Console.Write("Nuovo titolo: ");
                        biblioteca[isbnMod].Titolo = Console.ReadLine();
                    }
                    break;

                case "4":
                    Console.Write("Inserisci ISBN da rimuovere: ");
                    string isbnRemove = Console.ReadLine();
                    biblioteca.Remove(isbnRemove);
                    break;

                case "5":
                    List<CLibro> libri = new List<CLibro>(biblioteca.Values);
                    for (int i = 0; i < libri.Count; i++)
                    {
                        Console.WriteLine($"{libri[i].ISBN} | {libri[i].Titolo} | {libri[i].Autore} | {libri[i].Anno}");
                    }
                    break;

                case "0":
                    continua = false;
                    break;
            }
        }
    }
}