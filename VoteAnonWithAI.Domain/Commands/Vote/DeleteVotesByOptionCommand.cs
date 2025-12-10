using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.Vote
{
    /// <summary>
    /// Command to delete all votes for a specific poll option (sp_DeleteVotesByOption)
    /// </summary>
    public class DeleteVotesByOptionCommand : ICommandDefinition
    {
        public int PollOptionId { get; }

        public DeleteVotesByOptionCommand(int pollOptionId)
        {
            PollOptionId = pollOptionId;
        }
    }
}
