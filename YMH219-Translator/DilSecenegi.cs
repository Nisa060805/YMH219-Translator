namespace YMH219_Translator
{
    public class DilSecenegi
    {
        public string DilAdi { get; set; }
        public string DilKodu { get; set; }

        public DilSecenegi(string dilAdi, string dilKodu)
        {
            DilAdi = dilAdi;
            DilKodu = dilKodu;
        }

        public override string ToString() => DilAdi;
    }
}
