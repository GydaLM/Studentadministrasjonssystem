namespace Studentadministrasjonssystem
{
    internal class Fag
    {
        public int Fagkode { get; private set; }
        public string Fagnavn { get; private set; }
        public int Studiepoeng { get; private set; }

        public Fag(int fagkode, string fagnavn, int studiepoeng)
        {
            Fagkode = fagkode;
            Fagnavn = fagnavn;
            Studiepoeng = studiepoeng;
        }
        public void SkrivUtInfo()
        {
            Console.WriteLine("Fagkode: " + Fagkode);
            Console.WriteLine("Fagnavn: " + Fagnavn);
            Console.WriteLine("Studiepoeng: " + Studiepoeng);
            Console.WriteLine();
        }
    }
}
