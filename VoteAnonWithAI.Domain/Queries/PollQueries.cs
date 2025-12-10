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
    // POLL QUERIES
    // ============================================================================

    /// <summary>
    /// Query to get all polls
    /// </summary>
    public class GetAllPollsQuery : IQueryDefinition<IEnumerable<Poll>>
    {
    }

    /// <summary>
    /// Query to get a poll by ID
    /// </summary>
    public class GetPollByIdQuery : IQueryDefinition<Poll?>
    {
        public int Id { get; }

        public GetPollByIdQuery(int id)
        {
            Id = id;
        }
    }

    /// <summary>
    /// Query to get all active polls
    /// </summary>
    public class GetActivePollsQuery : IQueryDefinition<IEnumerable<Poll>>
    {
    }

    /// <summary>
    /// Query to get all open polls (active and not closed)
    /// </summary>
    public class GetOpenPollsQuery : IQueryDefinition<IEnumerable<Poll>>
    {
    }
}
