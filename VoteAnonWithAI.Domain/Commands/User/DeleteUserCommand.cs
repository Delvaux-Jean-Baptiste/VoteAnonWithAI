using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.User
{
    /// <summary>
    /// Command to delete a user (sp_DeleteUser)
    /// </summary>
    public class DeleteUserCommand : ICommandDefinition
    {
        public int UserId { get; }

        public DeleteUserCommand(int userId)
        {
            UserId = userId;
        }
    }
}
