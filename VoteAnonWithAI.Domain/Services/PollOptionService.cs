using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Results;
using BStorm.Tools.Database;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Commands.PollOption;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Mappers;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;

namespace VoteAnonWithAI.Domain.Services
{
    // ============================================================================
    // POLL OPTION SERVICE
    // ============================================================================

    /// <summary>
    /// Service for PollOption entity operations
    /// </summary>
    public class PollOptionService : IPollOptionRepository
    {
        private readonly DbConnection _dbConnection;

        public PollOptionService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
            _dbConnection.Open();
        }

        // Command Execute methods
        ICqsResult ICommandHandler<AddPollOptionCommand>.Execute(AddPollOptionCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("sp_AddPollOption", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to add poll option", ex);
            }
        }

        ICqsResult ICommandHandler<UpdatePollOptionCommand>.Execute(UpdatePollOptionCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("sp_UpdatePollOption", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to update poll option", ex);
            }
        }

        ICqsResult ICommandHandler<DeletePollOptionCommand>.Execute(DeletePollOptionCommand command)
        {
            try
            {
                int rows = _dbConnection.ExecuteNonQuery("sp_DeletePollOption", true, command);
                if (rows == 1)
                    return ICqsResult.Success();
                return ICqsResult.Failure("Poll option not found or could not be deleted");
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to delete poll option", ex);
            }
        }

        // Query Execute methods
        public ICqsResult<IEnumerable<PollOption>> Execute(GetAllPollOptionsQuery query)
        {
            return ICqsResult<IEnumerable<PollOption>>.Success(_dbConnection.ExecuteReader("SELECT [id], [poll_id], [option_text], [display_order] FROM [poll_options];", dr => dr.ToPollOption()).ToList());
        }

        public ICqsResult<PollOption?> Execute(GetPollOptionByIdQuery query)
        {
            return ICqsResult<PollOption?>.Success(_dbConnection.ExecuteReader("SELECT [id], [poll_id], [option_text], [display_order] FROM [poll_options] WHERE id = @Id;", dr => dr.ToPollOption(), parameters: query).SingleOrDefault());
        }

        public ICqsResult<IEnumerable<PollOption>> Execute(GetPollOptionsByPollIdQuery query)
        {
            return ICqsResult<IEnumerable<PollOption>>.Success(_dbConnection.ExecuteReader("SELECT [id], [poll_id], [option_text], [display_order] FROM [poll_options] WHERE poll_id = @PollId ORDER BY display_order, id;", dr => dr.ToPollOption(), parameters: query).ToList());
        }
    }
}
