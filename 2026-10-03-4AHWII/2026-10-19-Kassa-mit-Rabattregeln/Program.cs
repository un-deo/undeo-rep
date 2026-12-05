using System;
using System.IO.Pipes;

namespace KassaRechner
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.Clear();
            Kassa kassa = new Kassa();
            string produkt;
            string rabattRegel;

            do
            {
                Console.WriteLine("Bitte rechnungszeile im Format ProduktName;Preis;Menge eingeben oder Lehrzeile für 'Weiter':");
                produkt = Console.ReadLine() ?? "";
                if (produkt.Trim() == "") { break; }
                Console.Clear();
                string[] inputParts = produkt.Split(';');

                if (inputParts.Length == 3)
                {
                    decimal preis;
                    int menge;
                    try
                    {
                        preis = decimal.Parse(inputParts[1]);
                        menge = int.Parse(inputParts[2]);
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Eingegebenes Format ungültig! Bitte nochmal: ");
                        continue;
                    }
                    Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
                    Console.WriteLine("Eingegebenes Produkt: " + produkt);
                    Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
                    Position pos = new Position(inputParts[0].Trim(), preis, menge);
                    kassa.Hinzufuegen(pos);
                }
                else
                {
                    Console.WriteLine("Nicht Genug Parameter. -> Erwartet: ProduktName;Preis;Menge");
                }
            } while (produkt.Trim() != "");

            do
            {
                Console.Clear();
                Console.WriteLine("Gib eine Rabattregel ein: ");
                Console.WriteLine("keine");
                Console.WriteLine("prozent [Prozentsatz]");
                Console.WriteLine("DREI_FUER_ZWEI");
                Console.WriteLine("AB_BETRAG [mindesMenge] [Abzug]");
                rabattRegel = Console.ReadLine() ?? "";
                switch (rabattRegel.ToLower().Split(" ")[0])
                {
                    case "keine":
                        kassa.SetzeRegel(new KeinRabatt());
                        Console.WriteLine("Kein Rabatt ");
                        rabattRegel = "";               
                        break;

                    case "prozent":
                        try
                        {
                            kassa.SetzeRegel(new ProzentRabatt(Convert.ToDecimal(rabattRegel.ToLower().Split(" ")[1])));
                        }
                        catch (Exception)
                        {
                            Console.Clear();
                            Console.WriteLine("\n Ungültige Auswahl. Bitte validen Rabatt Wählen\n");
                            return;
                        }
                        Console.WriteLine("Prozentueller Rabatt");     
                        rabattRegel = "";               
                        break;

                    case "drei_fuer_zwei":
                        kassa.SetzeRegel(new DreiFuerZwei());
                        Console.WriteLine("3 für 2 Angebot ");
                        rabattRegel = "";               
                        break;

                    case "ab_betrag":

                        try
                        {
                            kassa.SetzeRegel(new AbBetrag(Convert.ToInt32(rabattRegel.ToLower().Split(" ")[1]), Convert.ToDecimal(rabattRegel.ToLower().Split(" ")[2])));
                        }
                        catch (Exception)
                        {
                            Console.Clear();    
                            Console.WriteLine("\n Ungültige Auswahl. Bitte validen Rabatt Wählen\n");
                            return;                        
                        }
                        Console.WriteLine("Preisverringerung ab Betrag");
                        rabattRegel = "";               
                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine("\n Ungültige Auswahl. Bitte validen Rabatt Wählen\n");
                        break;
                }

            } while (rabattRegel.Trim() != "");
          
            kassa.Abrechnen();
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
        private List<Position> positionen;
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

            }
        }

        public void SetzeRegel(IRabattRegel r)
        {
            regel = r;
           
        }

        public void Abrechnen()
        {
            decimal SummeVorAbzug = 0;
            foreach (Position produktZeile in positionen)
            {
                SummeVorAbzug += produktZeile.Preis * produktZeile.Menge;
            }
            decimal Abzug = regel.BerechneRabatt(positionen);
            decimal ZuBezahlen = SummeVorAbzug - Abzug;
            Console.Clear();
            Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
            Console.WriteLine("Zwischensumme: " + SummeVorAbzug.ToString("0.00"));
            Console.WriteLine(regel.Beschreibung());
            Console.WriteLine("Ersparniss: " + Abzug.ToString("0.00"));
            Console.WriteLine("-----------------------------------------------------------------");
            Console.WriteLine("Zu Bezahlen: " + ZuBezahlen.ToString("0.00"));
            Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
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
            return "Kein Rabatt wird gewährt.";

        }
        public decimal BerechneRabatt(List<Position> positionen)
        {
            return 0.0m;
        }
    };

    class ProzentRabatt : IRabattRegel
    {
        private decimal prozentsatz;

        public ProzentRabatt(decimal Prozentsatz)
        {
            prozentsatz = Prozentsatz;
        }
        public string Beschreibung()
        {
            return "Prozentualer Rabatt auf den Gesamtbetrag.";

        }
        public decimal BerechneRabatt(List<Position> positionen)
        {
            decimal SummeVorAbzug = 0;
            foreach (Position produktZeile in positionen)
            {
                SummeVorAbzug += produktZeile.Preis * produktZeile.Menge;
            }
            return SummeVorAbzug * (prozentsatz / 100m);

        }
    };

    class DreiFuerZwei : IRabattRegel
    {
        public string Beschreibung()
        {
            return "Drei für zwei Angebot.";

        }
        public decimal BerechneRabatt(List<Position> positionen)
        {
            decimal Abzug = 0;
            foreach(Position produktzeile in positionen)
            {
                Abzug += produktzeile.Menge / 3 * produktzeile.Preis;
            }
            return Abzug;

        }
    };

    class AbBetrag : IRabattRegel
    {
        int grenze;
        decimal abzug;

        public AbBetrag(int grenze, decimal abzug)
        {
            this.grenze = grenze;
            this.abzug = abzug;
        }
        public string Beschreibung()
        {
            return "Ab-Betrag Rabattregel: Ab " + grenze + " Stück werden " + abzug + "€ abgezogen.";

        }
        public decimal BerechneRabatt(List<Position> positionen)
        {
            decimal abzug = 0;
            decimal SummeVorAbzug = 0;
            foreach (Position produktZeile in positionen)
            {
                SummeVorAbzug += produktZeile.Preis * produktZeile.Menge;
            }
            if(SummeVorAbzug >= grenze)
            {
                abzug = this.abzug;
            }
            return abzug;

        }
    };
}