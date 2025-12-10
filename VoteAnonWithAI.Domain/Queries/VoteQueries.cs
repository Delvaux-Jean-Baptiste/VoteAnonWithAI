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
    // VOTE QUERIES
    // ============================================================================

    /// <summary>
    /// Query to get all votes
    /// </summary>
    public class GetAllVotesQuery : IQueryDefinition<IEnumerable<Vote>>
    {
    }

    /// <summary>
    /// Query to get a vote by ID
    /// </summary>
    public class GetVoteByIdQuery : IQueryDefinition<Vote?>
    {
        public int Id { get; }

        public GetVoteByIdQuery(int id)
        {
            Id = id;
        }
    }

    /// <summary>
    /// Query to get all votes for a specific poll option
    /// </summary>
    public class GetVotesByPollOptionIdQuery : IQueryDefinition<IEnumerable<Vote>>
    {
        public int PollOptionId { get; }

        public GetVotesByPollOptionIdQuery(int pollOptionId)
        {
            PollOptionId = pollOptionId;
        }
    }

    /// <summary>
    /// Query to get vote count for a specific poll option
    /// </summary>
    public class GetVoteCountByPollOptionIdQuery : IQueryDefinition<int>
    {
        public int PollOptionId { get; }

        public GetVoteCountByPollOptionIdQuery(int pollOptionId)
        {
            PollOptionId = pollOptionId;
        }
    }
}
