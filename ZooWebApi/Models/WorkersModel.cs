using System.ComponentModel.DataAnnotations;

namespace ZooWebApi.Models
{
    public class WorkersModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public int TelephoneNumber { get; set; }
    }
}
