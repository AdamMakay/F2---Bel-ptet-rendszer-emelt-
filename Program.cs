using static System.Net.Mime.MediaTypeNames;

namespace belepteto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> adatok = File.ReadAllLines("bedat.txt").ToList();
            foreach (string line in adatok) { Console.WriteLine(line); }

            string legKesobb = adatok[1];
            string legKorabbi = adatok[1];
            foreach (string line in adatok)
            {
                string[] sor = line.Split(' ');
                
                if (string.Compare(legKesobb, sor[1]) > 0)
                {
                    legKesobb = line;
                }
                if (string.Compare(sor[1],legKorabbi) > 0)
                {
                    legKesobb = line;
                }
            }

            Console.WriteLine($"Az utolsó tanuló {legKesobb}-kor lépett ki a főkapun");
            Console.WriteLine($"Az első tanuló {legKorabbi}-kor lépett be a főkapun");


            List<string> kesoiAdatok=new List<string>();
            foreach (string line in adatok)
            {

                string[] sor = line.Split(" ");
                var ido = sor[1].Split(':');
                int ora = Convert.ToInt32(ido[0]);
                int perc = Convert.ToInt32(ido[1]);
                if (sor[2] == "1" && (ora >= 8 || (ora == 7 && perc > 50)))
                {
                    kesoiAdatok.Add(line);
                }

            }
            File.WriteAllLines("kesok.txt", kesoiAdatok);
            foreach (string line in kesoiAdatok) { Console.WriteLine(line); }

            var osszesMenzas = adatok.Count(x=>x.Split(' ')[2] == "3");
            Console.WriteLine($"A menzán aznap {osszesMenzas} tanuló ebédelt");

            var osszesKonytaros = adatok.Where(x => x.Split(' ')[2] == "4").Select(x=> x.Split(' ')[0]).Distinct().Count();
            Console.WriteLine($"Aznap {osszesKonytaros} tanuló kölcsönzött a könyvtárban");
            if (osszesMenzas > osszesKonytaros)
            {
                Console.WriteLine("Nem voltak többen, mint a menzán.");
            }
            else { Console.WriteLine("Többen voltak, mint a menzán."); }

            List<string> kimentek = new List<string>();
            foreach (string sor in adatok)
            {

                string[] darabolt = sor.Split(' ');
                string nev = darabolt[0];
                string ido = darabolt[1];
                string kapu = darabolt[2];

                if (ido.CompareTo("10:45") >= 0 && ido.CompareTo("10:50") < 0 && kapu == "4")
                {
                    if (!kimentek.Contains(nev)) 
                    {
                        kimentek.Add(nev);
                    }
                }
            }

            List<string> visszatertek = new List<string>();
            foreach (string sorok in kimentek)
            {
                foreach (string sor in adatok)
                {

                    string[] darabolt = sor.Split(' ');
                    string nev = darabolt[0];
                    string ido = darabolt[1];
                    string kapu = darabolt[2];

                    if (nev == sorok && ido.CompareTo("10:50") > 0 && ido.CompareTo("11:00") < 0 && kapu == "1")
                    {
                        visszatertek.Add(nev);
                    }
                }

            }

            Console.Write("Egy tanuló azonosítója=");
            foreach (string nev in visszatertek) { Console.Write(nev); }


            Console.Write("Kérem a tanuló azonosítóját: ");
            string keresettId = Console.ReadLine().ToUpper();

            List<int> idopontokPercekben = new List<int>();

            foreach (string sor in adatok)
            {
                string[] darabolt = sor.Split(' ');
                if (darabolt[0] == keresettId)
                {
                    // Időpont szétszedése (pl. "07:34" -> 7 és 34)
                    string[] idoReszek = darabolt[1].Split(':');
                    int osszPerc = int.Parse(idoReszek[0]) * 60 + int.Parse(idoReszek[1]);
                    idopontokPercekben.Add(osszPerc);
                }

            }
            if (idopontokPercekben.Count == 0)
            {
                Console.WriteLine("Ilyen azonosítójú tanuló aznap nem volt az iskolában.");
            }
            else
            {
                int elsoBe = idopontokPercekben.Min();
                int utolsoKi = idopontokPercekben.Max();
                int kulonbsegPercben = utolsoKi - elsoBe;

                int orak = kulonbsegPercben / 60;
                int percek = kulonbsegPercben % 60;
                Console.WriteLine($"A tanuló érkezése és távozása között {orak} óra {percek} perc telt el");
            }
        }
    }
}
