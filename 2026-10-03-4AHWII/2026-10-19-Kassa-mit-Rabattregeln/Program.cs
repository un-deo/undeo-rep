using System;

namespace KassaRechner
{
    class Program
    {
        public static void Main(string[] args)
        {
            Kassa kassa = new Kassa();
            string produkt;

            do
            {
                Console.WriteLine("Bitte rechnungszeile im Format ProduktName;Preis;Menge eingeben oder Lehrzeile für 'Weiter':");
                produkt = Console.ReadLine();
                if (produkt == "") { break; }
                Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
                Console.WriteLine("Eingegebenes Produkt: " + produkt);
                Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
                string[] inputParts = produkt.Split(';');
                Console.WriteLine(inputParts[0] + " " + inputParts[1] + " " + inputParts[2]);

                if (inputParts.Length == 3)
                {
                    decimal preis = decimal.Parse(inputParts[1].Replace(',', '.'));
                    int menge = int.Parse(inputParts[2]);
                    Position pos = new Position(inputParts[0].Trim(), preis, menge);
                    kassa.Hinzufuegen(pos);
                }
                else
                {
                    Console.WriteLine("Ungültiges Format. Erwartet: ProduktName;Preis;Menge");
                }
            } while (produkt != "");

            Console.WriteLine("Gib eine Rabattregel ein: ");
            string rabattRegel = Console.ReadLine();
            Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
            Console.WriteLine("Rabattregel: " + rabattRegel);
            Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");

        }

    };

    class Position
    {
        public string Name;
        public decimal Preis;
        public int Menge;

        public Position(string name, decimal preis, int menge)
        {
            Name = name;
            Preis = preis;
            Menge = menge;
        }
        public decimal Summe()
        {
            return Preis * Menge;
        }

    }


    class Kassa
    {
        private List<Position> positionen; //check wether correct
        private IRabattRegel regel;

        public Kassa()
        {
            positionen = new List<Position>();
            regel = new KeinRabatt();
        }
        public void Hinzufuegen(Position p)
        {
            if (p != null)
            {
                positionen.Add(p);
                Console.WriteLine(positionen.Count);
            }
        }

        public void SetzeRegel(IRabattRegel r)
        {
            //implement
        }

        public void Abrechnen()
        {
            //Implement
        }
    };


    interface IRabattRegel
    {
        string Beschreibung();
        decimal BerechneRabatt(List<Position> positionen);
    }

    class KeinRabatt : IRabattRegel
    {
        public string Beschreibung()
        {
            //implement
            return "temp";

        }
        public decimal BerechneRabatt(List<Position> positionen)
        {
            //implement
            return 0.0m;

        }
    };

    class ProzentRabatt : IRabattRegel
    {
        public string Beschreibung()
        {
            //implement
            return "temp";

        }
        public decimal BerechneRabatt(List<Position> positionen)
        {
            //implement
            return 0.0m;

        }
    };

    class DreiFuerZwei : IRabattRegel
    {
        public string Beschreibung()
        {
            //implement
            return "temp";

        }
        public decimal BerechneRabatt(List<Position> positionen)
        {
            //implement
            return 0.0m;

        }
    };

    class AbBetrag : IRabattRegel
    {
        public string Beschreibung()
        {
            //implement
            return "temp";

        }
        public decimal BerechneRabatt(List<Position> positionen)
        {
            //implement
            return 0.0m;

        }
    };
}