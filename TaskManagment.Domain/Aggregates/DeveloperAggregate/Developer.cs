using TaskManagment.Domain.Common;

namespace TaskManagment.Domain.Aggregates.DeveloperAggregate
{
    public class Developer : BaseEntity, IAggregateRoot
    {
        public string ? FirstName { get; private set; }
        public string ? LastName { get; private set; }
        public string ? Email { get; private set; }
        public string? UserName { get; private set; }
        public string? Password { get; private set; }
        public int RoleId { get; private set; } = 2;
        public Address ? Address { get; private set; }

        private static readonly List<Developer> _developers = new List<Developer>();
        private Developer() { }

        public Developer(int developerId , string firstName , string lastName , string email ,string username ,string password , Address address)
        {
            Id = developerId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            UserName = username;
            Password = password;
            Address = address;
        }

        public static List<Developer> GetAllDevelopers()
        {
            return _developers.ToList();
        }

        public void DeleteDeveloper(int developerId)
        {
            var existingDeveloper = _developers.FirstOrDefault(d => d.Id == developerId);

            if (existingDeveloper != null)
            {
                _developers.Remove(existingDeveloper);
            }
        }
       

        public void EditDeveloperInfo(int developerId, string firstName, string lastName , string email , Address address)
        {
            Id = developerId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Address = address;
        }

        public void EditDeveloperProfile(int developerId, string firstName, string lastName, string email,string password, Address address)
        {
            Id = developerId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Password = password;
            Address = address;
        }
    }
}
