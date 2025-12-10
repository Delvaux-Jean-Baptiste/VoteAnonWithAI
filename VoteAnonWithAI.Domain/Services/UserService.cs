using BStorm.Tools.Database;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Commands.User;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;
using VoteAnonWithAI.Domain.Mappers;
using BStorm.Tools.CommandQuerySeparation.Results;
using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Queries;

namespace VoteAnonWithAI.Domain.Services
{
    // ============================================================================
    // USER SERVICE
    // ============================================================================

    /// <summary>
    /// Service for User entity operations
    /// </summary>
    public class UserService : IUserRepository
    {
        private readonly DbConnection _dbConnection;

        public UserService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
            _dbConnection.Open();
        }

        // Command Execute methods
        ICqsResult ICommandHandler<AddUserCommand>.Execute(AddUserCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("vsp_AddUser", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to add user", ex);
            }
        }

        ICqsResult ICommandHandler<UpdateUserCommand>.Execute(UpdateUserCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("vsp_UpdateUser", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to update user", ex);
            }
        }

        ICqsResult ICommandHandler<DeleteUserCommand>.Execute(DeleteUserCommand command)
        {
            try
            {
                int rows = _dbConnection.ExecuteNonQuery("vsp_DeleteUser", true, command);
                if (rows == 1)
                    return ICqsResult.Success();
                return ICqsResult.Failure("User not found or could not be deleted");
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure("Failed to delete user", ex);
            }
        }

        // Query Execute methods
        public ICqsResult<IEnumerable<User>> Execute(GetAllUsersQuery query)
        {
            return ICqsResult<IEnumerable<User>>.Success(_dbConnection.ExecuteReader("SELECT [id], [email], [created_at] FROM [users];", dr => dr.ToUser()).ToList());
        }

        public ICqsResult<User?> Execute(GetUserByIdQuery query)
        {
            return ICqsResult<User?>.Success(_dbConnection.ExecuteReader("SELECT [id], [email], [created_at] FROM [users] WHERE id = @Id;", dr => dr.ToUser(), parameters: query).SingleOrDefault());
        }

        public ICqsResult<User?> Execute(GetUserByEmailQuery query)
        {
            return ICqsResult<User?>.Success(_dbConnection.ExecuteReader("SELECT [id], [email], [created_at] FROM [users] WHERE email = @Email;", dr => dr.ToUser(), parameters: query).SingleOrDefault());
        }
    }

}
