using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.SupportingModels;

namespace VoteAnonWithAI.Domain.Mappers
{
    /// <summary>
    /// Extension methods to map DataReader to entity objects
    /// </summary>
    /// <summary>
    /// Extension methods to map DataRecord to entity objects
    /// </summary>
    public static class DataReaderMappers
    {
        // ============================================================================
        // USER MAPPERS
        // ============================================================================

        /// <summary>
        /// Maps a DataRecord row to a User entity
        /// </summary>
        public static User ToUser(this IDataRecord dr)
        {
            return new User(
                id: dr.GetInt32(dr.GetOrdinal("id")),
                email: dr.GetString(dr.GetOrdinal("email")),
                createdAt: dr.GetDateTime(dr.GetOrdinal("created_at"))
            );
        }

        // ============================================================================
        // POLL MAPPERS
        // ============================================================================

        /// <summary>
        /// Maps a DataRecord row to a Poll entity
        /// </summary>
        public static Poll ToPoll(this IDataRecord dr)
        {
            int closesAtOrdinal = dr.GetOrdinal("closes_at");
            DateTime? closesAt = dr.IsDBNull(closesAtOrdinal) ? null : dr.GetDateTime(closesAtOrdinal);

            int descriptionOrdinal = dr.GetOrdinal("description");
            string? description = dr.IsDBNull(descriptionOrdinal) ? null : dr.GetString(descriptionOrdinal);

            return new Poll(
                id: dr.GetInt32(dr.GetOrdinal("id")),
                title: dr.GetString(dr.GetOrdinal("title")),
                description: description,
                createdAt: dr.GetDateTime(dr.GetOrdinal("created_at")),
                closesAt: closesAt,
                isActive: dr.GetBoolean(dr.GetOrdinal("is_active"))
            );
        }

        // ============================================================================
        // POLL OPTION MAPPERS
        // ============================================================================

        /// <summary>
        /// Maps a DataRecord row to a PollOption entity
        /// </summary>
        public static PollOption ToPollOption(this IDataRecord dr)
        {
            return new PollOption(
                id: dr.GetInt32(dr.GetOrdinal("id")),
                pollId: dr.GetInt32(dr.GetOrdinal("poll_id")),
                optionText: dr.GetString(dr.GetOrdinal("option_text")),
                displayOrder: dr.GetInt32(dr.GetOrdinal("display_order"))
            );
        }

        // ============================================================================
        // USER POLL PERMISSION MAPPERS
        // ============================================================================

        /// <summary>
        /// Maps a DataRecord row to a UserPollPermission entity
        /// </summary>
        public static UserPollPermission ToUserPollPermission(this IDataRecord dr)
        {
            return new UserPollPermission(
                id: dr.GetInt32(dr.GetOrdinal("id")),
                userId: dr.GetInt32(dr.GetOrdinal("user_id")),
                pollId: dr.GetInt32(dr.GetOrdinal("poll_id")),
                hasVoted: dr.GetBoolean(dr.GetOrdinal("has_voted")),
                createdAt: dr.GetDateTime(dr.GetOrdinal("created_at"))
            );
        }

        /// <summary>
        /// Maps a DataRecord row to a VotingEligibility object
        /// </summary>
        public static VotingEligibility ToVotingEligibility(this IDataRecord dr)
        {
            // sp_CheckVotingEligibility returns output parameters, not a result set
            // This mapper is for when the stored procedure is modified to return a result set
            // or when querying the user_poll_permissions table directly
            return new VotingEligibility(
                canVote: dr.GetBoolean(dr.GetOrdinal("can_vote")),
                hasVoted: dr.GetBoolean(dr.GetOrdinal("has_voted"))
            );
        }

        // ============================================================================
        // VOTE MAPPERS
        // ============================================================================

        /// <summary>
        /// Maps a DataRecord row to a Vote entity
        /// </summary>
        public static Vote ToVote(this IDataRecord dr)
        {
            return new Vote(
                id: dr.GetInt32(dr.GetOrdinal("id")),
                pollOptionId: dr.GetInt32(dr.GetOrdinal("poll_option_id"))
            );
        }

        // ============================================================================
        // POLL RESULT MAPPERS
        // ============================================================================

        /// <summary>
        /// Maps a DataRecord row to a PollResult entity
        /// </summary>
        public static PollResult ToPollResult(this IDataRecord dr)
        {
            // For sp_GetPollResults stored procedure
            if (dr.FieldExists("option_id"))
            {
                return new PollResult(
                    pollId: 0, // Not returned by sp_GetPollResults
                    pollTitle: string.Empty, // Not returned by sp_GetPollResults
                    optionId: dr.GetInt32(dr.GetOrdinal("option_id")),
                    optionText: dr.GetString(dr.GetOrdinal("option_text")),
                    voteCount: dr.GetInt32(dr.GetOrdinal("vote_count"))
                );
            }

            // For poll_results view
            return new PollResult(
                pollId: dr.GetInt32(dr.GetOrdinal("poll_id")),
                pollTitle: dr.GetString(dr.GetOrdinal("poll_title")),
                optionId: dr.GetInt32(dr.GetOrdinal("option_id")),
                optionText: dr.GetString(dr.GetOrdinal("option_text")),
                voteCount: dr.GetInt32(dr.GetOrdinal("vote_count"))
            );
        }

        // ============================================================================
        // HELPER METHODS
        // ============================================================================

        /// <summary>
        /// Checks if a field exists in the DataRecord
        /// </summary>
        public static bool FieldExists(this IDataRecord dr, string fieldName)
        {
            try
            {
                dr.GetOrdinal(fieldName);
                return true;
            }
            catch (IndexOutOfRangeException)
            {
                return false;
            }
        }

        /// <summary>
        /// Gets a field value by name with type safety
        /// </summary>
        public static T Field<T>(this IDataRecord dr, string fieldName)
        {
            int ordinal = dr.GetOrdinal(fieldName);
            if (dr.IsDBNull(ordinal))
            {
                return default(T)!;
            }
            return (T)dr.GetValue(ordinal);
        }

        /// <summary>
        /// Gets a nullable field value by name
        /// </summary>
        public static T? FieldOrNull<T>(this IDataRecord dr, string fieldName) where T : struct
        {
            int ordinal = dr.GetOrdinal(fieldName);
            if (dr.IsDBNull(ordinal))
            {
                return null;
            }
            return (T)dr.GetValue(ordinal);
        }

        /// <summary>
        /// Gets a string field value or null
        /// </summary>
        public static string? StringOrNull(this IDataRecord dr, string fieldName)
        {
            int ordinal = dr.GetOrdinal(fieldName);
            if (dr.IsDBNull(ordinal))
            {
                return null;
            }
            return dr.GetString(ordinal);
        }
    }
}
