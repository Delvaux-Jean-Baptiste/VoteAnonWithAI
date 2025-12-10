using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.UserPollPermission
{
    /// <summary>
    /// Command to mark that a user has voted on a poll (sp_MarkUserAsVoted)
    /// </summary>
    public class MarkUserAsVotedCommand : ICommandDefinition
    {
        public int UserId { get; }
        public int PollId { get; }

        public MarkUserAsVotedCommand(int userId, int pollId)
        {
            UserId = userId;
            PollId = pollId;
        }
    }
}
