using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.SupportingModels
{
    public class VotingEligibility
    {
        public bool CanVote { get; set; }
        public bool HasVoted { get; set; }

        public VotingEligibility()
        {
        }

        public VotingEligibility(bool canVote, bool hasVoted)
        {
            CanVote = canVote;
            HasVoted = hasVoted;
        }
    }
}
