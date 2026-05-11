using System;
using System.Collections.Generic;

namespace EsDictionaryBiblioteca
{
    public class CLibro
    {
        private string isbn = "";
        private string titolo = "";
        private string autore = "";
        private int anno = 0;

        public CLibro(string isbn, string titolo, string autore, int anno)
        {
            this.isbn = isbn;
            this.titolo = titolo;
            this.autore = autore;
            this.anno = anno;
        }

        public string ISBN
        {
            get
            {
                return isbn;
            }
            set
            {
                isbn = value;
            }
        }

        public string Titolo
        {
            get
            {
                return titolo;
            }
            set
            {
                titolo = value;
            }
        }

        public string Autore
        {
            get
            {
                return autore;
            }
            set
            {
                autore = value;
            }
        }

        public int Anno
        {
            get
            {
                return anno;
            }
            set
            {
                anno = value;
            }
        }

        public string InfoLibro()
        {
            return $"Titolo: {titolo} | Autore: {autore} | Anno: {anno}";
        }
    }
}