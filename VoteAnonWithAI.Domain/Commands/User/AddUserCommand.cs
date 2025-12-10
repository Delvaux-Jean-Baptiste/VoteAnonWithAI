using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteAnonWithAI.Domain.Commands.User
{
    /// <summary>
    /// Command to add a new user (sp_AddUser)
    /// </summary>
    public class AddUserCommand : ICommandDefinition
    {
        public string Email { get; }

        public AddUserCommand(string email)
        {
            Email = email;
        }
    }
}
