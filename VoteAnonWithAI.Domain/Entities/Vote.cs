using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Entities
{
    /// <summary>
    /// Represents an anonymous vote for a poll option
    /// </summary>
    public class Vote
    {
        public int Id { get; set; }
        public int PollOptionId { get; set; }

        // Navigation properties
        public virtual PollOption? PollOption { get; set; }

        // Constructors
        public Vote()
        {
        }

        public Vote(int pollOptionId)
        {
            PollOptionId = pollOptionId;
        }

        public Vote(int id, int pollOptionId)
        {
            Id = id;
            PollOptionId = pollOptionId;
        }
    }
}
