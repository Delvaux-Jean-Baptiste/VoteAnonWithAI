using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.Vote
{
    /// <summary>
    /// Command to delete a vote by ID (sp_DeleteVote)
    /// </summary>
    public class DeleteVoteCommand : ICommandDefinition
    {
        public int VoteId { get; }

        public DeleteVoteCommand(int voteId)
        {
            VoteId = voteId;
        }
    }
}
