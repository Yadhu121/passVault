namespace bitwardenCore.Models
{
    public class User
    {
        public int userID {  get; set; }
        public string Email { get; set; }
        public string passwordHash { get; set; }
    }
}
