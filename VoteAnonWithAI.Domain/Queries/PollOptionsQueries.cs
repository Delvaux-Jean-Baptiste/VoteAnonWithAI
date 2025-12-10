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
    // POLL OPTION QUERIES
    // ============================================================================

    /// <summary>
    /// Query to get all poll options
    /// </summary>
    public class GetAllPollOptionsQuery : IQueryDefinition<IEnumerable<PollOption>>
    {
    }

    /// <summary>
    /// Query to get a poll option by ID
    /// </summary>
    public class GetPollOptionByIdQuery : IQueryDefinition<PollOption?>
    {
        public int Id { get; }

        public GetPollOptionByIdQuery(int id)
        {
            Id = id;
        }
    }

    /// <summary>
    /// Query to get all options for a specific poll
    /// </summary>
    public class GetPollOptionsByPollIdQuery : IQueryDefinition<IEnumerable<PollOption>>
    {
        public int PollId { get; }

        public GetPollOptionsByPollIdQuery(int pollId)
        {
            PollId = pollId;
        }
    }
}
