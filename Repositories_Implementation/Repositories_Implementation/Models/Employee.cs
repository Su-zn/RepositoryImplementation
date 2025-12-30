namespace Repositories_Implementation.Models
{
    public class Employee
    {
        public Guid Id { get ; set; }   
        public required string FirstName { get ; set; }
        public required string LastName { get ; set; }
        public required string Address { get ; set; }
        public required string PhoneNumber { get ; set; }
    }
}
