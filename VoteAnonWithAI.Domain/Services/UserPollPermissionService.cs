using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Results;
using BStorm.Tools.Database;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Commands.UserPollPermission;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Mappers;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;
using VoteAnonWithAI.Domain.SupportingModels;

namespace VoteAnonWithAI.Domain.Services
{
    // ============================================================================
    // USER POLL PERMISSION SERVICE
    // ============================================================================

    /// <summary>
    /// Service for UserPollPermission entity operations
    /// </summary>
    public class UserPollPermissionService : IUserPollPermissionRepository
    {
        private readonly DbConnection _dbConnection;

        public UserPollPermissionService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
            _dbConnection.Open();
        }

        // Command Execute methods
        ICqsResult ICommandHandler<GrantPollPermissionCommand>.Execute(GrantPollPermissionCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("sp_GrantPollPermission", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to grant poll permission", ex);
            }
        }

        ICqsResult ICommandHandler<RevokePollPermissionCommand>.Execute(RevokePollPermissionCommand command)
        {
            try
            {
                int rows = _dbConnection.ExecuteNonQuery("sp_RevokePollPermission", true, command);
                if (rows == 1)
                    return ICqsResult.Success();
                return ICqsResult.Failure("Permission not found or could not be revoked");
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to revoke poll permission", ex);
            }
        }

        ICqsResult ICommandHandler<MarkUserAsVotedCommand>.Execute(MarkUserAsVotedCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("sp_MarkUserAsVoted", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to mark user as voted", ex);
            }
        }

        // Query Execute methods
        public ICqsResult<IEnumerable<UserPollPermission>> Execute(GetAllUserPollPermissionsQuery query)
        {
            return ICqsResult<IEnumerable<UserPollPermission>>.Success(_dbConnection.ExecuteReader("SELECT [id], [user_id], [poll_id], [has_voted], [created_at] FROM [user_poll_permissions];", dr => dr.ToUserPollPermission()).ToList());
        }

        public ICqsResult<UserPollPermission?> Execute(GetUserPollPermissionByIdQuery query)
        {
            return ICqsResult<UserPollPermission?>.Success(_dbConnection.ExecuteReader("SELECT [id], [user_id], [poll_id], [has_voted], [created_at] FROM [user_poll_permissions] WHERE id = @Id;", dr => dr.ToUserPollPermission(), parameters: query).SingleOrDefault());
        }

        public ICqsResult<IEnumerable<UserPollPermission>> Execute(GetPermissionsByUserIdQuery query)
        {
            return ICqsResult<IEnumerable<UserPollPermission>>.Success(_dbConnection.ExecuteReader("SELECT [id], [user_id], [poll_id], [has_voted], [created_at] FROM [user_poll_permissions] WHERE user_id = @UserId;", dr => dr.ToUserPollPermission(), parameters: query).ToList());
        }

        public ICqsResult<IEnumerable<UserPollPermission>> Execute(GetPermissionsByPollIdQuery query)
        {
            return ICqsResult<IEnumerable<UserPollPermission>>.Success(_dbConnection.ExecuteReader("SELECT [id], [user_id], [poll_id], [has_voted], [created_at] FROM [user_poll_permissions] WHERE poll_id = @PollId;", dr => dr.ToUserPollPermission(), parameters: query).ToList());
        }

        public ICqsResult<UserPollPermission?> Execute(GetUserPollPermissionQuery query)
        {
            return ICqsResult<UserPollPermission?>.Success(_dbConnection.ExecuteReader("SELECT [id], [user_id], [poll_id], [has_voted], [created_at] FROM [user_poll_permissions] WHERE user_id = @UserId AND poll_id = @PollId;", dr => dr.ToUserPollPermission(), parameters: query).SingleOrDefault());
        }

        public ICqsResult<VotingEligibility> Execute(CheckVotingEligibilityQuery query)
        {
            try
            {
                var result = _dbConnection.ExecuteReader("sp_CheckVotingEligibility", dr => dr.ToVotingEligibility(), true, query).SingleOrDefault() ?? new VotingEligibility(false, false);
                return ICqsResult<VotingEligibility>.Success(result);
            }
            catch (Exception)
            {
                return ICqsResult<VotingEligibility>.Success(new VotingEligibility(false, false));
            }
        }
    }

}
