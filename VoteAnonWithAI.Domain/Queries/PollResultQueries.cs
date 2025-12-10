using BStorm.Tools.CommandQuerySeparation.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Entities;

namespace VoteAnonWithAI.Domain.Queries
{
    // ============================================================================
    // POLL RESULT QUERIES (sp_GetPollResults, sp_GetPollTotalVotes)
    // ============================================================================

    /// <summary>
    /// Query to get results for a specific poll (sp_GetPollResults)
    /// </summary>
    public class GetPollResultsQuery : IQueryDefinition<IEnumerable<PollResult>>
    {
        public int PollId { get; }

        public GetPollResultsQuery(int pollId)
        {
            PollId = pollId;
        }
    }

    /// <summary>
    /// Query to get total vote count for a poll (sp_GetPollTotalVotes)
    /// </summary>
    public class GetPollTotalVotesQuery : IQueryDefinition<int>
    {
        public int PollId { get; }

        public GetPollTotalVotesQuery(int pollId)
        {
            PollId = pollId;
        }
    }

    /// <summary>
    /// Query to get all poll results (using poll_results view)
    /// </summary>
    public class GetAllPollResultsQuery : IQueryDefinition<IEnumerable<PollResult>>
    {
    }
}
