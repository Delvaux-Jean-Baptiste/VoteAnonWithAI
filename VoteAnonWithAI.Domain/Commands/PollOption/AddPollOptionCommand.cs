using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.PollOption
{
    /// <summary>
    /// Command to add a new poll option (sp_AddPollOption)
    /// </summary>
    public class AddPollOptionCommand : ICommandDefinition
    {
        public int PollId { get; }
        public string OptionText { get; }
        public int DisplayOrder { get; }

        public AddPollOptionCommand(int pollId, string optionText, int displayOrder = 0)
        {
            PollId = pollId;
            OptionText = optionText;
            DisplayOrder = displayOrder;
        }
    }
}
