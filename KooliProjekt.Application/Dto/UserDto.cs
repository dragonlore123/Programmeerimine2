namespace KooliProjekt.Application.Dto
{
    public class UserDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public bool IsAdmin { get; set; }
        public int OrderCount { get; set; }
    }
}
