using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.Vote
{
    /// <summary>
    /// Command to cast a vote (sp_CastVote)
    /// </summary>
    public class CastVoteCommand : ICommandDefinition
    {
        public int UserId { get; }
        public int PollOptionId { get; }

        public CastVoteCommand(int userId, int pollOptionId)
        {
            UserId = userId;
            PollOptionId = pollOptionId;
        }
    }
}
