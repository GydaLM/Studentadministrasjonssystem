namespace Studentadministrasjonssystem
{
    internal class Overview
    {
        public List<Student> studentListe { get; private set; }
        public List<Fag> fagListe { get; private set; }
        public List<Karakter> karakterListe { get; private set; }
        public Overview()
        {
            fagListe = new List<Fag>
            {
                new Fag(38, "C#", 15),
                new Fag(39, "JavaScript", 10),
                new Fag(20, "Sokrates", 15),
                new Fag(21, "Brutalisme", 20),
            };
            studentListe = new List<Student>
            {
                new Student("Bjarne", 35, "IT-utvikling", 300, new List<Fag> { fagListe[0], fagListe[1] }),
                new Student("Kjell", 32, "Filosofi", 240, new List<Fag> { fagListe[2], fagListe[3] }),
            };
            karakterListe = new List<Karakter>
            {
                new Karakter(studentListe[0], fagListe[0], 5),
                new Karakter(studentListe[0], fagListe[1], 3),
                new Karakter(studentListe[1], fagListe[2], 4),
                new Karakter(studentListe[1], fagListe[3], 3),
            };
            foreach(var student in studentListe)
            {
                foreach(var karakter in karakterListe)
                {
                    if(student.StudentID == karakter.Student.StudentID)
                    {
                        student.LeggTilKarakterer(karakter);
                    }
                }
            }
        }
        public void LagLister()
        {
            for(int i = 0; i < studentListe.Count; i++)
            {
                studentListe[i].SkrivUtInfo();
            }
            foreach(Fag fag in fagListe)
            {
                fag.SkrivUtInfo();
            }
            foreach(Karakter karakter in karakterListe)
            {
                karakter.SkrivUtInfo();
            }
        }
    }
}