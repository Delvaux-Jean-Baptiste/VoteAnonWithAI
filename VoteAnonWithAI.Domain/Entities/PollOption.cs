using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Entities
{
    /// <summary>
    /// Represents an option within a poll
    /// </summary>
    public class PollOption
    {
        public int Id { get; set; }
        public int PollId { get; set; }
        public string OptionText { get; set; }
        public int DisplayOrder { get; set; }

        // Navigation properties
        public virtual Poll? Poll { get; set; }
        public virtual ICollection<Vote>? Votes { get; set; }

        // Constructors
        public PollOption()
        {
            DisplayOrder = 0;
            Votes = new List<Vote>();
        }

        public PollOption(int pollId, string optionText, int displayOrder = 0) : this()
        {
            PollId = pollId;
            OptionText = optionText;
            DisplayOrder = displayOrder;
        }

        public PollOption(int id, int pollId, string optionText, int displayOrder)
        {
            Id = id;
            PollId = pollId;
            OptionText = optionText;
            DisplayOrder = displayOrder;
            Votes = new List<Vote>();
        }
    }
}
