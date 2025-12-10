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
    // USER QUERIES
    // ============================================================================

    /// <summary>
    /// Query to get all users
    /// </summary>
    public class GetAllUsersQuery : IQueryDefinition<IEnumerable<User>>
    {
    }

    /// <summary>
    /// Query to get a user by ID
    /// </summary>
    public class GetUserByIdQuery : IQueryDefinition<User?>
    {
        public int Id { get; }

        public GetUserByIdQuery(int id)
        {
            Id = id;
        }
    }

    /// <summary>
    /// Query to get a user by email
    /// </summary>
    public class GetUserByEmailQuery : IQueryDefinition<User?>
    {
        public string Email { get; }

        public GetUserByEmailQuery(string email)
        {
            Email = email;
        }
    }

}
