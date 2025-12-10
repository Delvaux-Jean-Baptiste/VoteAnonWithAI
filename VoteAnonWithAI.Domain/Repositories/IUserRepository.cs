using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Commands.User;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Queries;

namespace VoteAnonWithAI.Domain.Repositories
{
    // ============================================================================
    // USER REPOSITORY
    // ============================================================================

    /// <summary>
    /// Repository interface for User entity operations
    /// </summary>
    public interface IUserRepository :
        ICommandHandler<AddUserCommand>,
        ICommandHandler<UpdateUserCommand>,
        ICommandHandler<DeleteUserCommand>,
        IQueryHandler<GetAllUsersQuery, IEnumerable<User>>,
        IQueryHandler<GetUserByIdQuery, User?>,
        IQueryHandler<GetUserByEmailQuery, User?>
    {
    }
}
