using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.Poll
{
    /// <summary>
    /// Command to add a new poll (sp_AddPoll)
    /// </summary>
    public class AddPollCommand : ICommandDefinition
    {
        public string Title { get; }
        public string? Description { get; }
        public DateTime? ClosesAt { get; }
        public bool IsActive { get; }

        public AddPollCommand(string title, string? description = null, DateTime? closesAt = null, bool isActive = true)
        {
            Title = title;
            Description = description;
            ClosesAt = closesAt;
            IsActive = isActive;
        }
    }
}
