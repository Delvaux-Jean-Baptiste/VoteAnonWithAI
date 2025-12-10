using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Results;
using BStorm.Tools.Database;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Mappers;
using VoteAnonWithAI.Domain.Commands.Poll;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;

namespace VoteAnonWithAI.Domain.Services
{
    // ============================================================================
    // POLL SERVICE
    // ============================================================================

    /// <summary>
    /// Service for Poll entity operations
    /// </summary>
    public class PollService : IPollRepository
    {
        private readonly DbConnection _dbConnection;

        public PollService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
            _dbConnection.Open();
        }

        // Command Execute methods
        ICqsResult ICommandHandler<AddPollCommand>.Execute(AddPollCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("sp_AddPoll", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to add poll", ex);
            }
        }

        ICqsResult ICommandHandler<UpdatePollCommand>.Execute(UpdatePollCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("sp_UpdatePoll", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to update poll", ex);
            }
        }

        ICqsResult ICommandHandler<DeletePollCommand>.Execute(DeletePollCommand command)
        {
            try
            {
                int rows = _dbConnection.ExecuteNonQuery("sp_DeletePoll", true, command);
                if (rows == 1)
                    return ICqsResult.Success();
                return ICqsResult.Failure("Poll not found or could not be deleted");
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to delete poll", ex);
            }
        }

        // Query Execute methods
        public ICqsResult<IEnumerable<Poll>> Execute(GetAllPollsQuery query)
        {
            return ICqsResult<IEnumerable<Poll>>.Success(_dbConnection.ExecuteReader("SELECT [id], [title], [description], [created_at], [closes_at], [is_active] FROM [polls];", dr => dr.ToPoll()).ToList());
        }

        public ICqsResult<Poll?> Execute(GetPollByIdQuery query)
        {
            return ICqsResult<Poll?>.Success(_dbConnection.ExecuteReader("SELECT [id], [title], [description], [created_at], [closes_at], [is_active] FROM [polls] WHERE id = @Id;", dr => dr.ToPoll(), parameters: query).SingleOrDefault());
        }

        public ICqsResult<IEnumerable<Poll>> Execute(GetActivePollsQuery query)
        {
            return ICqsResult<IEnumerable<Poll>>.Success(_dbConnection.ExecuteReader("SELECT [id], [title], [description], [created_at], [closes_at], [is_active] FROM [polls] WHERE is_active = 1;", dr => dr.ToPoll()).ToList());
        }

        public ICqsResult<IEnumerable<Poll>> Execute(GetOpenPollsQuery query)
        {
            return ICqsResult<IEnumerable<Poll>>.Success(_dbConnection.ExecuteReader("SELECT [id], [title], [description], [created_at], [closes_at], [is_active] FROM [polls] WHERE is_active = 1 AND (closes_at IS NULL OR closes_at > GETDATE());", dr => dr.ToPoll()).ToList());
        }
    }

}
