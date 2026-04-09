using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class HabitTypeManager : BaseManager
    {
        /// <summary>
        /// Creates a new instance of the HabitType entity.
        /// </summary>
        /// <returns>A new HabitType entity.</returns>
        protected override BaseEntity NewEntity()
        {
            return new HabitType();
        }

        /// <summary>
        /// Converts data from the database reader to a HabitType object.
        /// </summary>
        /// <param name="baseEntity">Base entity to populate with data.</param>
        /// <returns>A fully populated HabitType entity.</returns>
        protected override BaseEntity CreateModel(BaseEntity baseEntity)
        {
            HabitType habitType = baseEntity as HabitType;
            habitType.Id = int.Parse(reader["Id"].ToString());
            habitType.Name = reader["Name"].ToString();
            return habitType;
        }

        /// <summary>
        /// Retrieves all HabitType entities from the database.
        /// </summary>
        /// <returns>A list of all HabitType entities.</returns>
        public HabitTypeList SelectAll()
        {
            command.CommandText = "SELECT * FROM TableType";
            HabitTypeList habitTypes = new HabitTypeList(base.ExecuteCommand());
            return habitTypes;
        }

        /// <summary>
        /// Retrieves HabitType entities associated with a specific user.
        /// </summary>
        /// <param name="user">The user whose habit types are being retrieved.</param>
        /// <returns>A list of HabitType entities related to the given user.</returns>
        public HabitTypeList SelectByUser(User user)
        {
            command.Parameters.Clear();
            command.CommandText =
            "SELECT TableStreaks.* " +
            "FROM TableHabitLog " +
            "INNER JOIN TableHabits ON TableHabitLog.habit_id = TableHabits.id " +
            "INNER JOIN TableStreaks ON TableHabits.id = TableStreaks.habit " +
            "WHERE TableHabitLog.user_id = @UserId";
            command.Parameters.AddWithValue("@UserId", user.Id);
            HabitTypeList habitTypes = new HabitTypeList(base.ExecuteCommand());
            return habitTypes;
        }

        /// <summary>
        /// Retrieves a specific HabitType by its ID.
        /// </summary>
        /// <param name="id">The ID of the HabitType to retrieve.</param>
        /// <returns>The HabitType with the specified ID, or null if not found.</returns>
        public HabitType SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableType WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", id);

            HabitTypeList habitTypes = new HabitTypeList(base.ExecuteCommand());

            if (habitTypes.Count == 0)
                return null;

            return habitTypes[0];
        }

        /// <summary>
        /// Deletes a specific HabitType from the database.
        /// </summary>
        /// <param name="baseEntity">The HabitType entity to delete.</param>
        /// <returns>The number of rows affected by the delete operation.</returns>
        public override int Delete(BaseEntity baseEntity)
        {
            HabitType habitType = baseEntity as HabitType;
            command.Parameters.Clear();
            command.CommandText = "DELETE FROM TableType WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", habitType.Id);
            return base.ExecuteNonQuery();
        }

        /// <summary>
        /// Inserts a new HabitType into the database.
        /// </summary>
        /// <param name="baseEntity">The HabitType entity to insert.</param>
        /// <returns>The number of rows affected by the insert operation.</returns>
        public override int Insert(BaseEntity baseEntity)
        {
            HabitType habitType = baseEntity as HabitType;

            command.Parameters.Clear();
            command.CommandText = "INSERT INTO TableType (name) VALUES (@name)";
            command.Parameters.AddWithValue("@name", habitType.Name);
            return base.ExecuteNonQuery();
        }

        /// <summary>
        /// Updates an existing HabitType in the database.
        /// </summary>
        /// <param name="baseEntity">The HabitType entity to update.</param>
        /// <returns>The number of rows affected by the update operation.</returns>
        public override int Update(BaseEntity baseEntity)
        {
            HabitType habitType = baseEntity as HabitType;

            command.Parameters.Clear();
            command.CommandText = "UPDATE TableType SET name = @name WHERE Id = @Id";
            command.Parameters.AddWithValue("@name", habitType.Name);
            command.Parameters.AddWithValue("@Id", habitType.Id);
            return base.ExecuteNonQuery();
        }
    }

}
