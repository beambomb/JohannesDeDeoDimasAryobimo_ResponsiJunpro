namespace junpro_responsi1
{
    public abstract class Developer
    {
        private string namaDev = "";
        private int fiturSelesai;
        private string statusKontrak = "";
        public int IdProyek { get; set; }
        public string NamaDev { get { return namaDev; }
            set { namaDev = value; }
        }
        public string GetStatusKontrak()
        {
            return statusKontrak;
        }

        public int JumlahBug { get; set; }

        public int FiturSelesai
        {
            get { return fiturSelesai; } set { fiturSelesai = value; }
        }
        public abstract decimal HitungGaji();
    }
    public class FreelanceDeveloper : Developer
    {
        public override decimal HitungGaji()
        {
            return HitungGaji();
        }
    }
    public class KartapDeveloper : Developer
    {
        public override decimal HitungGaji()
        {
            return HitungGaji();
        }
    }
}
