using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Commands.UserPollPermission;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.SupportingModels;

namespace VoteAnonWithAI.Domain.Repositories
{
    // ============================================================================
    // USER POLL PERMISSION REPOSITORY
    // ============================================================================

    /// <summary>
    /// Repository interface for UserPollPermission entity operations
    /// </summary>
    public interface IUserPollPermissionRepository :
        ICommandHandler<GrantPollPermissionCommand>,
        ICommandHandler<RevokePollPermissionCommand>,
        ICommandHandler<MarkUserAsVotedCommand>,
        IQueryHandler<GetAllUserPollPermissionsQuery, IEnumerable<UserPollPermission>>,
        IQueryHandler<GetUserPollPermissionByIdQuery, UserPollPermission?>,
        IQueryHandler<GetPermissionsByUserIdQuery, IEnumerable<UserPollPermission>>,
        IQueryHandler<GetPermissionsByPollIdQuery, IEnumerable<UserPollPermission>>,
        IQueryHandler<GetUserPollPermissionQuery, UserPollPermission?>,
        IQueryHandler<CheckVotingEligibilityQuery, VotingEligibility>
    {
    }
}
