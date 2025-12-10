using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.PollOption
{
    /// <summary>
    /// Command to update an existing poll option (sp_UpdatePollOption)
    /// </summary>
    public class UpdatePollOptionCommand : ICommandDefinition
    {
        public int OptionId { get; }
        public string OptionText { get; }
        public int DisplayOrder { get; }

        public UpdatePollOptionCommand(int optionId, string optionText, int displayOrder = 0)
        {
            OptionId = optionId;
            OptionText = optionText;
            DisplayOrder = displayOrder;
        }
    }
}
