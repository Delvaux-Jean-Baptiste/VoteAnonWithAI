using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Entities
{
    /// <summary>
    /// Represents poll results (from the view)
    /// </summary>
    public class PollResult
    {
        public int PollId { get; set; }
        public string PollTitle { get; set; }
        public int OptionId { get; set; }
        public string OptionText { get; set; }
        public int VoteCount { get; set; }

        // Constructor
        public PollResult()
        {
        }

        public PollResult(int pollId, string pollTitle, int optionId, string optionText, int voteCount)
        {
            PollId = pollId;
            PollTitle = pollTitle;
            OptionId = optionId;
            OptionText = optionText;
            VoteCount = voteCount;
        }
    }
}
