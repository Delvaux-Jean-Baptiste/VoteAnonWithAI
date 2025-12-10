using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Commands.PollOption;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Queries;

namespace VoteAnonWithAI.Domain.Repositories
{
    // ============================================================================
    // POLL OPTION REPOSITORY
    // ============================================================================

    /// <summary>
    /// Repository interface for PollOption entity operations
    /// </summary>
    public interface IPollOptionRepository :
        ICommandHandler<AddPollOptionCommand>,
        ICommandHandler<UpdatePollOptionCommand>,
        ICommandHandler<DeletePollOptionCommand>,
        IQueryHandler<GetAllPollOptionsQuery, IEnumerable<PollOption>>,
        IQueryHandler<GetPollOptionByIdQuery, PollOption?>,
        IQueryHandler<GetPollOptionsByPollIdQuery, IEnumerable<PollOption>>
    {
    }
}
