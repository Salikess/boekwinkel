using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace boekwinkel
{

    internal class Program
    {
        static void Main(string[] args)
        {
            // Exemples de test
            Boek boek1 = new Boek("12345", "De Avonturen van Tom", "Lannoo", 25);
            Boek boek2 = new Boek("67890", "Het Geheim", "Pelckmans", 12);

            Tijdschrift tijd1 = new Tijdschrift("11111", "Tech Vandaag", "DataPress", 7, Periode.Wekelijks);
            Tijdschrift tijd2 = new Tijdschrift("22222", "SportLife", "SportMag", 6, Periode.Maandelijks);

            var bestelling1 = new Bestelling<Boek> { Item = boek1, Aantal = 3 };
            bestelling1.BoekBesteld += (msg) => Console.WriteLine(msg);
            var result = bestelling1.Bestel(boek1);
            Console.WriteLine($"Tuple info → ISBN: {result.Item1}, Aantal: {result.Item2}, Totaal: {result.Item3}€\n");

            var bestelling2 = new Bestelling<Tijdschrift> { Item = tijd2, Aantal = 2, AbonnementPeriode = Periode.Maandelijks };
            bestelling2.BoekBesteld += (msg) => Console.WriteLine(msg);
            var result2 = bestelling2.Bestel(tijd2);
            Console.WriteLine($"Tuple info → ISBN: {result2.Item1}, Aantal: {result2.Item2}, Totaal: {result2.Item3}€");

            Console.ReadLine();
        }
    }

    public class Boek
    {
        public string Isbn { get; set; }
        public string Naam { get; set; }
        public string Uitgever { get; set; }

        private double prijs;
        public double Prijs
        {
            get => prijs;
            set
            {
                if (value < 5) prijs = 5;
                else if (value > 50) prijs = 50;
                else prijs = value;
            }
        }

        public Boek() { }

        public Boek(string isbn, string naam, string uitgever, double prijs)
        {
            Isbn = isbn;
            Naam = naam;
            Uitgever = uitgever;
            Prijs = prijs;
        }

        public virtual void Lees()
        {
            Console.Write("ISBN: ");
            Isbn = Console.ReadLine();
            Console.Write("Naam: ");
            Naam = Console.ReadLine();
            Console.Write("Uitgever: ");
            Uitgever = Console.ReadLine();
            Console.Write("Prijs: ");
            if (!double.TryParse(Console.ReadLine(), out double p)) p = 5;
            Prijs = p;
        }

        public override string ToString()
        {
            return $"ISBN: {Isbn}, Naam: {Naam}, Uitgever: {Uitgever}, Prijs: {Prijs}€";
        }
    }

    public enum Periode { Dagelijks, Wekelijks, Maandelijks }

    public class Tijdschrift : Boek
    {
        public Periode VerschijningsPeriode { get; set; }

        public Tijdschrift() { }

        public Tijdschrift(string isbn, string naam, string uitgever, double prijs, Periode periode)
            : base(isbn, naam, uitgever, prijs)
        {
            VerschijningsPeriode = periode;
        }

        public override void Lees()
        {
            base.Lees();
            Console.Write("Periode (Dagelijks/Wekelijks/Maandelijks): ");
            if (Enum.TryParse(Console.ReadLine(), true, out Periode p)) VerschijningsPeriode = p;
        }

        public override string ToString()
        {
            return base.ToString() + $", Periode: {VerschijningsPeriode}";
        }
    }

    public class Bestelling<T>
    {
        private static int laatsteId = 0;

        public int Id { get; private set; }
        public T Item { get; set; }
        public DateTime Datum { get; set; }
        public int Aantal { get; set; }
        public Periode? AbonnementPeriode { get; set; }

        public event Action<string> BoekBesteld;

        public Bestelling()
        {
            Id = ++laatsteId;
            Datum = DateTime.Now;
        }

        public Tuple<string, int, double> Bestel(Boek boek)
        {
            double totaal = boek.Prijs * Aantal;
            BoekBesteld?.Invoke($"Bestelling #{Id} bevestigd: {Aantal}x '{boek.Naam}' besteld voor {totaal}€.");
            return Tuple.Create(boek.Isbn, Aantal, totaal);
        }

        public override string ToString()
        {
            return $"Bestelling {Id}: {Item} (Aantal: {Aantal}) op {Datum}";
        }
    }
}