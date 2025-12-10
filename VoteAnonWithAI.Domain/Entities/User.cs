using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Entities
{
    /// <summary>
    /// Represents a user in the system
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual ICollection<UserPollPermission>? UserPollPermissions { get; set; }

        // Constructors
        public User()
        {
            CreatedAt = DateTime.Now;
            UserPollPermissions = new List<UserPollPermission>();
        }

        public User(string email) : this()
        {
            Email = email;
        }

        public User(int id, string email, DateTime createdAt)
        {
            Id = id;
            Email = email;
            CreatedAt = createdAt;
            UserPollPermissions = new List<UserPollPermission>();
        }
    }
}
