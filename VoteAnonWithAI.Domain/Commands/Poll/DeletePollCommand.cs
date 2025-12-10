using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.Poll
{
    /// <summary>
    /// Command to delete a poll (sp_DeletePoll)
    /// </summary>
    public class DeletePollCommand : ICommandDefinition
    {
        public int PollId { get; }

        public DeletePollCommand(int pollId)
        {
            PollId = pollId;
        }
    }
}
