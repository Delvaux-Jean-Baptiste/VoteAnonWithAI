using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Entities
{
    /// <summary>
    /// Represents a user's permission to vote on a specific poll
    /// </summary>
    public class UserPollPermission
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PollId { get; set; }
        public bool HasVoted { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual User? User { get; set; }
        public virtual Poll? Poll { get; set; }

        // Constructors
        public UserPollPermission()
        {
            HasVoted = false;
            CreatedAt = DateTime.Now;
        }

        public UserPollPermission(int userId, int pollId) : this()
        {
            UserId = userId;
            PollId = pollId;
        }

        public UserPollPermission(int id, int userId, int pollId, bool hasVoted, DateTime createdAt)
        {
            Id = id;
            UserId = userId;
            PollId = pollId;
            HasVoted = hasVoted;
            CreatedAt = createdAt;
        }
    }

}
