using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.PollOption
{
    /// <summary>
    /// Command to delete a poll option (sp_DeletePollOption)
    /// </summary>
    public class DeletePollOptionCommand : ICommandDefinition
    {
        public int OptionId { get; }

        public DeletePollOptionCommand(int optionId)
        {
            OptionId = optionId;
        }
    }
}
