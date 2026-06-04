namespace efcore.Model
{
    public class Capital
    {
        public int id { get; set; }

        public string name { get; set; }

        public int CountryId { get; set; }   

        public Country country { get; set; }
    }
}
