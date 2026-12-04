namespace Group19_Lab2_Winforms_Oosu.Models
{
    public class Student
    {
        public int Id { get; private set; }
        public string Namn { get; private set; }
        public string KontaktInfo { get; set; }

        public Student(int id, string namn, string kontaktInfo = "")
        {
            Id = id;
            Namn = namn;
            KontaktInfo = kontaktInfo;
        }

        public void UppdateraUppgifter(string nyttNamn, string nyKontaktInfo)
        {
            Namn = nyttNamn;
            KontaktInfo = nyKontaktInfo;
        }
    }
}
