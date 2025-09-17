namespace ConsoleApp1 //čistě název aplikace dle jména složky
{
    internal class Program //vstupní třída pro tahání dat
    {
        static void Main(string[] args) //string je datový typ
                                        // { = pravý alt + b / n
        {
            //^ = levý alt + 94
            int a = 5;
            int b = 2;

            double vysledek = Math.Pow(a, b); //double = deklarace promenne vysledek = nazev

            Console.WriteLine("Aplikace pro mocnění");

            Console.WriteLine($"Čísla {a} a {b} = {vysledek}");

            string jmeno = "Pepa";
            Console.WriteLine(jmeno);


            var list = new List<string>() { "Pepa", "Karel", "Tomáš" };

            Console.WriteLine($"Seznam jmen: {String.Join(",", list)}");
            Console.WriteLine($"Jméno na pozici 3 = {list[1]}");


            list.Add("Karel");

            string jmena = $"Seznam jmen: {String.Join(",", list)}";

            var s1 = new Student("Pepa", "Novák", 25);
            var s2 = new Student("Karel", "Novák", 30);


            Console.WriteLine(s1.jmeno);
            Console.WriteLine(s2.jmeno);
            Console.WriteLine(s1.prijmeni);

            var liststud = new List<Student>() { };
            liststud.Add(s1);
            liststud.Add(s2);
            foreach (var student in liststud)
            {
                Console.WriteLine($"Student {student.jmeno} {student.prijmeni} ve věku {student.vek}");

            }

            var SeznamStudentu = new List<Student>()
            {
                new Student("Pepa", "Antoník", 66),
                new Student("Karel", "Novák", 55),
                new Student("Tomáš", "Svoboda", 44),
                new Student("Jirka", "Černý", 33),
                new Student("Pavel", "Dvořák", 22),
                new Student("Lukáš", "Horák", 11),


            };
            foreach (var student in SeznamStudentu)
            {
                Console.WriteLine(student.jmeno);
            }




        }


        public class Student
        {
            public string jmeno;
            public string prijmeni;
            public int vek;

            public Student(string jmeno, string prijmeni, int vek)
            {
                this.jmeno = jmeno;
                this.prijmeni = prijmeni;
                this.vek = vek;
            }

            public string Popis()
            {
                return $"{jmeno} {prijmeni} ve věku {vek}";
            }
        }
    }
}