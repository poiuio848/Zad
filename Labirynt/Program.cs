abstract class Zagadka
{
    public string Opis { get; set; }

    public abstract bool SprawdzOdpowiedz(string odpowiedz);
}
class HasloZagadka : Zagadka
{
    private string poprawna;

    public HasloZagadka(string opis, string poprawna)
    {
        Opis = opis;
        this.poprawna = poprawna.ToLower();
    }

    public override bool SprawdzOdpowiedz(string odpowiedz)
    {
        return odpowiedz.ToLower() == poprawna;
    }
}
class MatematycznaZagadka : Zagadka
{
    private int wynik;

    public MatematycznaZagadka(string opis, int wynik)
    {
        Opis = opis;
        this.wynik = wynik;
    }

    public override bool SprawdzOdpowiedz(string odpowiedz)
    {
        return int.TryParse(odpowiedz, out int x) && x == wynik;
    }
}
class QuizZagadka : Zagadka
{
    private string poprawna;

    public QuizZagadka(string opis, string poprawna)
    {
        Opis = opis;
        this.poprawna = poprawna.ToLower();
    }

    public override bool SprawdzOdpowiedz(string odpowiedz)
    {
        return odpowiedz.ToLower() == poprawna;
    }
}
class Pokoj
{
    public string Nazwa { get; set; }
    public List<Zagadka> Zagadki { get; set; } = new();

    public bool Rozegraj()
    {
        Console.WriteLine($"\n--- Pokój: {Nazwa} ---");

        foreach (var z in Zagadki)
        {
            Console.WriteLine(z.Opis);
            Console.Write("Twoja odpowiedź: ");
            string odp = Console.ReadLine();

            if (!z.SprawdzOdpowiedz(odp))
            {
                Console.WriteLine(" Błędna odpowiedź. Koniec gry!");
                return false;
            }

            Console.WriteLine(" Dobrze!\n");
        }

        Console.WriteLine("Pokój ukończony!");
        return true;
    }
}
class Gra
{
    private List<Pokoj> pokoje = new();

    public void DodajPokoj(Pokoj p) => pokoje.Add(p);

    public void Start()
    {
        Console.WriteLine("Witaj w Escape Room!");
        Console.WriteLine("Aby uciec, musisz rozwiązać wszystkie zagadki.\n");

        foreach (var p in pokoje)
        {
            if (!p.Rozegraj())
                return;
        }

        Console.WriteLine("\n🎉 Gratulacje, uciekłeś z Escape Room!");
    }
}
class Program
{
    static void Main()
    {
        Gra gra = new Gra();

        Pokoj pokoj1 = new Pokoj { Nazwa = "Rudy.1" };
        pokoj1.Zagadki.Add(new HasloZagadka(
            "Czeho rudemu brakuje na imprezie?",
            "Zaproszenia"));

        pokoj1.Zagadki.Add(new MatematycznaZagadka(
            "2 + 2",
            4));

        Pokoj pokoj2 = new Pokoj { Nazwa = "Laboratorium" };
        pokoj2.Zagadki.Add(new QuizZagadka(
                        "Jaki jest najszczęśliwszy dzień w życiu rudego",
            "chemioterapia"));

        Pokoj pokoj3 = new Pokoj { Nazwa = "Jaskinia snów"};
        pokoj3.Zagadki.Add(new QuizZagadka(
            "czym różni się rudy od pszczoły",
            "rudy nie bzyka"));
        Pokoj pokoj4 = new Pokoj { Nazwa = "Zaraza" };
        pokoj4.Zagadki.Add(new QuizZagadka(
            "triss czy yen?",
            "yen"));

        gra.DodajPokoj(pokoj1);
        gra.DodajPokoj(pokoj2);
        gra.DodajPokoj(pokoj3);
        gra.DodajPokoj(pokoj4);
        gra.Start();
    }
}
