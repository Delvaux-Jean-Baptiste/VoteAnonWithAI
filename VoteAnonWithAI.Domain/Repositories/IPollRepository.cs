using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Commands.Poll;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Queries;

namespace VoteAnonWithAI.Domain.Repositories
{
    // ============================================================================
    // POLL REPOSITORY
    // ============================================================================

    /// <summary>
    /// Repository interface for Poll entity operations
    /// </summary>
    public interface IPollRepository :
        ICommandHandler<AddPollCommand>,
        ICommandHandler<UpdatePollCommand>,
        ICommandHandler<DeletePollCommand>,
        IQueryHandler<GetAllPollsQuery, IEnumerable<Poll>>,
        IQueryHandler<GetPollByIdQuery, Poll?>,
        IQueryHandler<GetActivePollsQuery, IEnumerable<Poll>>,
        IQueryHandler<GetOpenPollsQuery, IEnumerable<Poll>>
    {
    }
}
