namespace SaveYourServer.Models
{
    public class Server
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<string> Type { get; set; }
        public string Version { get; set; }
        public string Image { get; set; }
        public string NumberPeopleMax { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
