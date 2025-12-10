using BStorm.Tools.CommandQuerySeparation.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Queries;

namespace VoteAnonWithAI.Domain.Repositories
{
    // ============================================================================
    // POLL RESULTS REPOSITORY
    // ============================================================================

    /// <summary>
    /// Repository interface for Poll Results operations (read-only)
    /// </summary>
    public interface IPollResultsRepository :
        IQueryHandler<GetPollResultsQuery, IEnumerable<PollResult>>,
        IQueryHandler<GetPollTotalVotesQuery, int>,
        IQueryHandler<GetAllPollResultsQuery, IEnumerable<PollResult>>
    {
    }
}
