using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Entities
{
    /// <summary>
    /// Represents a poll
    /// </summary>
    public class Poll
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ClosesAt { get; set; }
        public bool IsActive { get; set; }

        // Navigation properties
        public virtual ICollection<PollOption>? PollOptions { get; set; }
        public virtual ICollection<UserPollPermission>? UserPollPermissions { get; set; }

        // Constructors
        public Poll()
        {
            CreatedAt = DateTime.Now;
            IsActive = true;
            PollOptions = new List<PollOption>();
            UserPollPermissions = new List<UserPollPermission>();
        }

        public Poll(string title, string description = null, DateTime? closesAt = null, bool isActive = true) : this()
        {
            Title = title;
            Description = description;
            ClosesAt = closesAt;
            IsActive = isActive;
        }

        public Poll(int id, string title, string description, DateTime createdAt, DateTime? closesAt, bool isActive)
        {
            Id = id;
            Title = title;
            Description = description;
            CreatedAt = createdAt;
            ClosesAt = closesAt;
            IsActive = isActive;
            PollOptions = new List<PollOption>();
            UserPollPermissions = new List<UserPollPermission>();
        }
    }
}
