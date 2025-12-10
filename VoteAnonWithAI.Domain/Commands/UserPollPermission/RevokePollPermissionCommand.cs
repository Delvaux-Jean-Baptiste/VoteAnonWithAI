using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.UserPollPermission
{
    /// <summary>
    /// Command to revoke a user's permission to vote on a poll (sp_RevokePollPermission)
    /// </summary>
    public class RevokePollPermissionCommand : ICommandDefinition
    {
        public int UserId { get; }
        public int PollId { get; }

        public RevokePollPermissionCommand(int userId, int pollId)
        {
            UserId = userId;
            PollId = pollId;
        }
    }
}
