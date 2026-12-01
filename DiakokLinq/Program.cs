using DiakokLinq.Model;

namespace DiakokLinq
{
    internal class Program
    {
        public static List<string[]> adatok = new List<string[]>();
        public static List<Diakok> diakok = new List<Diakok>();

        static void Main(string[] args)
        {
            AdatBetoltes();
            ObjGyar(adatok);
            //Elvalaszto();
            Feladat01_A(diakok);
            Feladat01_B(diakok);
        }

        private static void Elvalaszto()
        {
            Console.WriteLine("############");
        }

        private static void Feladat01_B(List<Diakok> diakok)
        {
            // TODO: itt tartunk... 
            var harmasalatt = diakok.Where(d=> d.Atlag < 3.0)



            Elvalaszto();

        }

        private static void Feladat01_A(List<Diakok> diakok)
        {
            
            foreach (var item in diakok)
            {
                if (item.Atlag < 3.0)
                {
                    Console.WriteLine($"{item.Nev}: {item.Atlag}");
                }
            }
            Elvalaszto();
            
        }

        private static void ObjGyar(List<string[]> adatok)
        {
            foreach (string[] item in adatok)
            {
                Diakok diak = new Diakok();
                diak.Nev = item[0];
                diak.Eletkor = Convert.ToInt32(item[1]);
                diak.Osztaly = item[2];
                diak.Atlag = Convert.ToDouble(item[3]);

                diakok.Add(diak);
            }
        }

        private static void AdatBetoltes()
        {
            adatok = FileIO2627.ReadFromFile.FileRead(@"../../../Data/diakok.csv", 4, ';', 1);
        }
    }
}
