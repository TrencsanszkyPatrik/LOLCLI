namespace LolCLI_V2
{
    public class Program
    {

        public static List<Hos> hosok = new List<Hos>();
        static void Main(string[] args)
        {
            Betolt();

            //1-es
            Console.WriteLine($"2. Feladat: Az állományban {hosok.Count} hős található");
            //2. feladat
            Feladat2();
            Feladat3();

        }

        private static void Feladat3()
        {

            var legnagyobb = hosok.MaxBy(x => x.HpErtek(15));

            Console.Write($"5. Feladat: 15. szinten a legnagyobb HP-vel rendelkező hős {legnagyobb.Name};HP={legnagyobb.HpErtek(15)}");
        }

        private static void Feladat2()
        {
            Console.Write("3. Feladat: Kérem adja meg a hős nevét: ");
            string keresettnev = Console.ReadLine();
            bool talalt = false;
            foreach (var item in hosok)
            {
                if (item.Name == keresettnev)
                {
                    Console.WriteLine($"{item.Name} adatai: HP:{item.HP}; Kategória: {item.Category}");
                    talalt = true;
                    break;
                }
            }

            if (!talalt)
                Feladat2();

        }

        private static void Betolt()
        {

            var sorok = File.ReadAllLines("champions2017_V2.txt").Skip(1);
            foreach (var line in sorok)
            {
                hosok.Add(new Hos(line));
            }
        }
    }
}
