namespace Insurance_entity
{
    public class User
    {
        private int userId;
        private string username;
        private string password;
        private string role;

        public User() { }

        public User(int userId, string username, string password, string role)
        {
            this.userId = userId;
            this.username = username;
            this.password = password;
            this.role = role;
        }

        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        public override string ToString()
        {
            return $"User [UserId={userId}, Username={username}, Role={role}]";
        }
    }
}