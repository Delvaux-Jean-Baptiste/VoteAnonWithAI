using BStorm.Tools.CommandQuerySeparation.Results;
using BStorm.Tools.Database;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Mappers;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;

namespace VoteAnonWithAI.Domain.Services
{
    // ============================================================================
    // POLL RESULTS SERVICE
    // ============================================================================

    /// <summary>
    /// Service for Poll Results operations (read-only)
    /// </summary>
    public class PollResultsService : IPollResultsRepository
    {
        private readonly DbConnection _dbConnection;

        public PollResultsService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
            _dbConnection.Open();
        }

        // Query Execute methods only (read-only service)
        public ICqsResult<IEnumerable<PollResult>> Execute(GetPollResultsQuery query)
        {
            return ICqsResult<IEnumerable<PollResult>>.Success(_dbConnection.ExecuteReader("sp_GetPollResults", dr => dr.ToPollResult(), true, query).ToList());
        }

        public ICqsResult<int> Execute(GetPollTotalVotesQuery query)
        {
            try
            {
                var result = _dbConnection.ExecuteReader("sp_GetPollTotalVotes", dr => dr.Field<int>("total_votes"), true, query).SingleOrDefault();
                return ICqsResult<int>.Success(result);
            }
            catch (Exception)
            {
                return ICqsResult<int>.Success(0);
            }
        }

        public ICqsResult<IEnumerable<PollResult>> Execute(GetAllPollResultsQuery query)
        {
            return ICqsResult<IEnumerable<PollResult>>.Success(_dbConnection.ExecuteReader("SELECT [poll_id], [poll_title], [option_id], [option_text], [vote_count] FROM [poll_results];", dr => dr.ToPollResult()).ToList());
        }
    }
}
