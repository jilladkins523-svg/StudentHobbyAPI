namespace StudentHobbyAPI.Models
{
    public class Hobby
    {
        public int Id { get; set; }
        public string HobbyName { get; set; } = "";
        public string Description { get; set; } = "";
        public string Equipment { get; set; } = "";
        public string SkillLevel { get; set; } = "";
        public string Category { get; set; } = "";
    }
}
