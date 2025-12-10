using BStorm.Tools.CommandQuerySeparation.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.SupportingModels;

namespace VoteAnonWithAI.Domain.Queries
{
    // ============================================================================
    // USER POLL PERMISSION QUERIES
    // ============================================================================

    /// <summary>
    /// Query to get all user poll permissions
    /// </summary>
    public class GetAllUserPollPermissionsQuery : IQueryDefinition<IEnumerable<UserPollPermission>>
    {
    }

    /// <summary>
    /// Query to get a user poll permission by ID
    /// </summary>
    public class GetUserPollPermissionByIdQuery : IQueryDefinition<UserPollPermission?>
    {
        public int Id { get; }

        public GetUserPollPermissionByIdQuery(int id)
        {
            Id = id;
        }
    }

    /// <summary>
    /// Query to get all permissions for a specific user
    /// </summary>
    public class GetPermissionsByUserIdQuery : IQueryDefinition<IEnumerable<UserPollPermission>>
    {
        public int UserId { get; }

        public GetPermissionsByUserIdQuery(int userId)
        {
            UserId = userId;
        }
    }

    /// <summary>
    /// Query to get all permissions for a specific poll
    /// </summary>
    public class GetPermissionsByPollIdQuery : IQueryDefinition<IEnumerable<UserPollPermission>>
    {
        public int PollId { get; }

        public GetPermissionsByPollIdQuery(int pollId)
        {
            PollId = pollId;
        }
    }

    /// <summary>
    /// Query to get a specific user's permission for a specific poll (sp_CheckVotingEligibility)
    /// </summary>
    public class GetUserPollPermissionQuery : IQueryDefinition<UserPollPermission?>
    {
        public int UserId { get; }
        public int PollId { get; }

        public GetUserPollPermissionQuery(int userId, int pollId)
        {
            UserId = userId;
            PollId = pollId;
        }
    }

    /// <summary>
    /// Query to check if a user can vote on a poll (sp_CheckVotingEligibility)
    /// </summary>
    public class CheckVotingEligibilityQuery : IQueryDefinition<VotingEligibility>
    {
        public int UserId { get; }
        public int PollId { get; }

        public CheckVotingEligibilityQuery(int userId, int pollId)
        {
            UserId = userId;
            PollId = pollId;
        }
    }

}
