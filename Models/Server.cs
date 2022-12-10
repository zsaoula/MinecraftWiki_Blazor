namespace SaveYourServer.Models
{
    public class Server
    {
        public int Id { get; set; }
        public string Ip { get; set; }
        public string Name { get; set; }
        public List<string> Type { get; set; }
        public List<string> Version { get; set; }
        public string Image { get; set; }
        public int NumberPeopleMax { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /*
    [
  '{{repeat(15, 30)}}',
  {
    id: '{{index(1)}}',
    name: '{{company()}}',
    type: [
      '{{repeat(0, 3)}}',
      '{{random("build", "pvp_faction", "survie", "uhc", "rush", "pvp", "pvp_potion")}}'
    ],
    version: [
      '{{repeat(0, 2)}}',
      '{{random("1.7", "1.8", "1.9", "1.10", "1.11","1.12","1.13")}}'
    ],
    image: '{{random("armor", "armor_head", "armor_chest", "weapon", "digger", "breakable", "vanishable")}}',
    numberpeoplemax: '{{integer(100, 1250)}}',
    createddate: '{{date(new Date(2014, 0, 1), new Date(), "YYYY-MM-dd")}}'
  }
]*/
}
