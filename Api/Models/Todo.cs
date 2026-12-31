using System.Security.Cryptography.Pkcs;

namespace Api.Models
{
    public class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool Completed { get; set; }
        public int UserId { get; set; }
    }
    public class TotalCount
    {
       public int count { get; set;  }
       
    }
}
