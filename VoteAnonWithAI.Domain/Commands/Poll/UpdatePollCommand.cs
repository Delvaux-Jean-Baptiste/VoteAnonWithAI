using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.Poll
{
    /// <summary>
    /// Command to update an existing poll (sp_UpdatePoll)
    /// </summary>
    public class UpdatePollCommand : ICommandDefinition
    {
        public int PollId { get; }
        public string Title { get; }
        public string? Description { get; }
        public DateTime? ClosesAt { get; }
        public bool IsActive { get; }

        public UpdatePollCommand(int pollId, string title, string? description = null, DateTime? closesAt = null, bool isActive = true)
        {
            PollId = pollId;
            Title = title;
            Description = description;
            ClosesAt = closesAt;
            IsActive = isActive;
        }
    }
}
