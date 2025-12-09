namespace Studentadministrasjonssystem
{
    internal class Student
    {
        public string Navn { get; private set; }
        public int Alder { get; private set; }
        public string Studieprogram { get; private set; }
        public int StudentID { get; private set; }
        public List<Fag> Fag { get; private set; }
        public List<Karakter> Karakterer { get; private set; }

        public Student(string navn, int alder, string studieprogram, int studentID, List<Fag> fag)
        {
            Navn = navn;
            Alder = alder;
            Studieprogram = studieprogram;
            StudentID = studentID;
            Fag = fag;
            Karakterer = new List<Karakter>();
        }
        public void LeggTilKarakterer(Karakter karakter)
        {
            Karakterer.Add(karakter);
        }
        public double FinnGjennomsnitt()
        {
            int sum = 0;
            foreach(var karakter in Karakterer) //hvert objekt i Karakterer listen heter nå "karakter"
            {
                sum += karakter.Karakteren;
            }
            double snitt = (double)sum / Karakterer.Count;
            return snitt;
        }
        public int RegnUtStudiepoeng()
        {
            int sum = 0;
            foreach(var fag in Fag)
            {
                sum += fag.Studiepoeng;
            }
            return sum;
        }
        public void SkrivUtInfo()
        {
            Console.WriteLine("Navn: " + Navn);
            Console.WriteLine("Alder: " + Alder);
            Console.WriteLine("Studieprogram: " + Studieprogram);
            Console.WriteLine("StudentID: " + StudentID);
            Console.WriteLine("Fag: ");

            foreach (var fag in Fag)
            {
                Console.WriteLine(" - " + fag.Fagnavn);
            }
            Console.WriteLine($"Gjennomsnittskarakter: {FinnGjennomsnitt()}");
            Console.WriteLine("Studiepoeng: " + RegnUtStudiepoeng());
            Console.WriteLine();
        }
    }
}
