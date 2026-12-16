namespace TechniquesDeTest;
public class Echantillon
{
    public string FullName = "Sylvanas Coursevent";
    public int Age = 30;

    public DateOnly DateOfBirth = new(1993, 1, 1);

    public User AppUser = new()
    {
        FullName = "Sylvanas Coursevent",
        Age = 30,
        DateOfBirth = new(1993, 1, 1)
    };

    public IEnumerable<User> Users = new[]
    {
        new User()
        {
            FullName = "Sylvanas Coursevent",
            Age = 30,
            DateOfBirth = new(1993, 1, 1)
        },
        new User()
        {
            FullName = "Jaina Portvaillant",
            Age = 25,
            DateOfBirth = new(1998, 1, 1)
        },
        new User()
        {
            FullName = "Arthas Menethil",
            Age = 23,
            DateOfBirth = new(2000, 1, 1)
        },
    };

    public IEnumerable<int> Numbers = new[] { 1, 5, 7, 10, 15, 20 };
    public event EventHandler ExempleEvent;


    public class User
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public DateOnly DateOfBirth { get; set; }
    }
}
