namespace Studentadministrasjonssystem
{
    internal class Karakter
    {
        public Student Student { get; private set; }
        public Fag Fag { get; private set; }
        public int Karakteren { get; private set; }

        public Karakter(Student student, Fag fag, int karakteren)
        {
            Student = student;
            Fag = fag;
            Karakteren = karakteren;
        }
        public void SkrivUtInfo()
        {
            Console.WriteLine("Student: " + Student.Navn);
            Console.WriteLine("Fag: " + Fag.Fagnavn);
            Console.WriteLine("Karakter: " + Karakteren);
            Console.WriteLine();
        }
    }
}
