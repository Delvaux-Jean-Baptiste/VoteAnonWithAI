using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.UserPollPermission
{
    /// <summary>
    /// Command to grant a user permission to vote on a poll (sp_GrantPollPermission)
    /// </summary>
    public class GrantPollPermissionCommand : ICommandDefinition
    {
        public int UserId { get; }
        public int PollId { get; }

        public GrantPollPermissionCommand(int userId, int pollId)
        {
            UserId = userId;
            PollId = pollId;
        }
    }
}
