using System.Globalization;

namespace legkori_retegek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("0: Kilepes a programbol");
                Console.WriteLine("1: Nulla legreteg");
                Console.WriteLine("2: Egyetlen legreteg");
                Console.WriteLine("3: Tobb legreteg elindul");
                Console.WriteLine("4: Leallas idojaras vege elott");
                Console.WriteLine("5: Ciklikus idojaras olvasas");
                Console.WriteLine("6: Ozon fogy el eloszor");
                Console.WriteLine("7: Oxigen fogy el eloszor");
                Console.WriteLine("8: Szendioxid fogy el eloszor");
                Console.WriteLine("9: Legalso reteg felszall osszecsuszik");
                Console.WriteLine("10: Legfelso reteg felszall");
                Console.WriteLine("11: Felszall es beolvad felette levobe");
                Console.WriteLine("12: Felszall uj reteg lesz a tetejen");
                Console.WriteLine("13: Felszall es nyomtalanul megszunik");
                Console.WriteLine("14: Reakcio ahol nincs valtozas");
                Console.WriteLine("15: Reakcio ahol uj anyag keletkezik");

                Console.WriteLine("\nValasszon egy tesztesetet:");
                string input = Console.ReadLine();
                if (input == "0")
                    return;
                Teszt(input + ".txt");
            }
        }

        public static void Teszt(string fajlnev)
        {
            Legkor legkor = new Legkor();
            Idojaras idojaras = new Idojaras();
            string idojarasSor = "";
            try
            {
                using (StreamReader sr = new StreamReader(fajlnev))
                {
                    idojarasSor = sr.ReadLine();
                    Console.WriteLine(idojarasSor);
                    char lg;
                    double vas;
                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        Console.WriteLine(line);
                        string[] comps = line.Split(" ");
                        lg = char.Parse(comps[0]);
                        vas = double.Parse(comps[1], CultureInfo.InvariantCulture);
                        Legreteg legreteg;
                        switch (lg)
                        {
                            case 'z':
                                legreteg = new Ozon(vas);
                                break;
                            case 'x':
                                legreteg = new Oxigen(vas);
                                break;
                            case 's':
                                legreteg = new Szendioxid(vas);
                                break;
                            default:
                                throw new Exception("Hibas bemenet");

                        }
                        legkor.LegretegHozzaadasa(legreteg);
                    }
                    Console.WriteLine("");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a fajl olvasasakor" + ex);
            }

            int i = 0;
            while (!legkor.HianyzikValamelyikAnyag())
            {
                int index = i % idojarasSor.Length;
                switch (idojarasSor[index])
                {
                    case 'm':
                        idojaras.ChangeState(new MasVisitor());
                        break;
                    case 'n':
                        idojaras.ChangeState(new NaposVisitor());
                        break;
                    case 'z':
                        idojaras.ChangeState(new ZivatarosVisitor());
                        break;
                    default:
                        throw new Exception("Hiba a legkori viszonyok olvasasakor");
                }
                legkor.SzimulacioLepes(idojaras);
                i++;
            }
            Console.WriteLine("Szimulacio vege, valamelyik anyag teljesen elfogyott\n");
        }
    }
}
