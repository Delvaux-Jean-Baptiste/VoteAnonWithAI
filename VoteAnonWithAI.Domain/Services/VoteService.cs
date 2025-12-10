using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Results;
using BStorm.Tools.Database;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Commands.Vote;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Mappers;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;

namespace VoteAnonWithAI.Domain.Services
{
    // ============================================================================
    // VOTE SERVICE
    // ============================================================================

    /// <summary>
    /// Service for Vote entity operations
    /// </summary>
    public class VoteService : IVoteRepository
    {
        private readonly DbConnection _dbConnection;

        public VoteService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
            _dbConnection.Open();
        }

        // Command Execute methods
        ICqsResult ICommandHandler<CastVoteCommand>.Execute(CastVoteCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("sp_CastVote", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to cast vote", ex);
            }
        }

        ICqsResult ICommandHandler<DeleteVoteCommand>.Execute(DeleteVoteCommand command)
        {
            try
            {
                int rows = _dbConnection.ExecuteNonQuery("sp_DeleteVote", true, command);
                if (rows == 1)
                    return ICqsResult.Success();
                return ICqsResult.Failure("Vote not found or could not be deleted");
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to delete vote", ex);
            }
        }

        ICqsResult ICommandHandler<DeleteVotesByOptionCommand>.Execute(DeleteVotesByOptionCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("sp_DeleteVotesByOption", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to delete votes by option", ex);
            }
        }

        // Query Execute methods
        public ICqsResult<IEnumerable<Vote>> Execute(GetAllVotesQuery query)
        {
            return ICqsResult<IEnumerable<Vote>>.Success(_dbConnection.ExecuteReader("SELECT [id], [poll_option_id] FROM [votes];", dr => dr.ToVote()).ToList());
        }

        public ICqsResult<Vote?> Execute(GetVoteByIdQuery query)
        {
            return ICqsResult<Vote?>.Success(_dbConnection.ExecuteReader("SELECT [id], [poll_option_id] FROM [votes] WHERE id = @Id;", dr => dr.ToVote(), parameters: query).SingleOrDefault());
        }

        public ICqsResult<IEnumerable<Vote>> Execute(GetVotesByPollOptionIdQuery query)
        {
            return ICqsResult<IEnumerable<Vote>>.Success(_dbConnection.ExecuteReader("SELECT [id], [poll_option_id] FROM [votes] WHERE poll_option_id = @PollOptionId;", dr => dr.ToVote(), parameters: query).ToList());
        }

        public ICqsResult<int> Execute(GetVoteCountByPollOptionIdQuery query)
        {
            var count = _dbConnection.ExecuteReader("SELECT COUNT(*) as vote_count FROM [votes] WHERE poll_option_id = @PollOptionId;", dr => dr.GetInt32(0), parameters: query).SingleOrDefault();
            return ICqsResult<int>.Success(count);
        }
    }
}
