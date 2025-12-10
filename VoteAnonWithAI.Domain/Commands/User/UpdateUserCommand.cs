using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.User
{
    /// <summary>
    /// Command to update a user's email (sp_UpdateUser)
    /// </summary>
    public class UpdateUserCommand : ICommandDefinition
    {
        public int UserId { get; }
        public string Email { get; }

        public UpdateUserCommand(int userId, string email)
        {
            UserId = userId;
            Email = email;
        }
    }
}
