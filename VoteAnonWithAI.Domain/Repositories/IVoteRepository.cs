using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Commands.Vote;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Queries;

namespace VoteAnonWithAI.Domain.Repositories
{
    // ============================================================================
    // VOTE REPOSITORY
    // ============================================================================

    /// <summary>
    /// Repository interface for Vote entity operations
    /// </summary>
    public interface IVoteRepository :
        ICommandHandler<CastVoteCommand>,
        ICommandHandler<DeleteVoteCommand>,
        ICommandHandler<DeleteVotesByOptionCommand>,
        IQueryHandler<GetAllVotesQuery, IEnumerable<Vote>>,
        IQueryHandler<GetVoteByIdQuery, Vote?>,
        IQueryHandler<GetVotesByPollOptionIdQuery, IEnumerable<Vote>>,
        IQueryHandler<GetVoteCountByPollOptionIdQuery, int>
    {
    }
}
