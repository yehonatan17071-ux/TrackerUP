using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class HabitLogManager : BaseManager
    {
        /// <summary>
        /// Creates a new HabitLog entity instance.
        /// </summary>
        /// <returns>A new HabitLog object.</returns>
        protected override BaseEntity NewEntity()
        {
            return new HabitLog(); // יצירת אובייקט HabitLog
        }

        /// <summary>
        /// Maps the data from the database reader into a HabitLog model.
        /// </summary>
        /// <param name="baseEntity">The HabitLog entity to populate.</param>
        /// <returns>A fully populated HabitLog object.</returns>
        protected override BaseEntity CreateModel(BaseEntity baseEntity)
        {
            HabitLog log = baseEntity as HabitLog;

            log.Id = int.Parse(reader["id"].ToString());

            UserManager userManager = new UserManager();
            log.User = userManager.SelectById(int.Parse(reader["user_id"].ToString()));

            HabitManager habitManager = new HabitManager();
            log.Habit = habitManager.SelectById(int.Parse(reader["habit"].ToString()));

            log.Date = DateTime.Parse(reader["date"].ToString());
            log.Done = bool.Parse(reader["done"].ToString());

            return log;
        }

        /// <summary>
        /// Retrieves all HabitLog records from the database.
        /// </summary>
        /// <returns>A list of all HabitLog entries.</returns>
        public HabitLogList SelectAll()
        {
            command.CommandText = "SELECT * FROM TableHabitLog";
            return new HabitLogList(base.ExecuteCommand());
        }

        /// <summary>
        /// Retrieves a specific HabitLog by its Id.
        /// </summary>
        /// <param name="id">The ID of the HabitLog to retrieve.</param>
        /// <returns>The HabitLog if found, otherwise null.</returns>
        public HabitLog SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableHabitLog WHERE id = @Id";
            command.Parameters.AddWithValue("@Id", id);

            HabitLogList habitLogs = new HabitLogList(base.ExecuteCommand());

            if (habitLogs.Count == 0)
                return null;

            return habitLogs[0];
        }

        /// <summary>
        /// Retrieves all HabitLog entries belonging to a specific user.
        /// </summary>
        /// <param name="userId">The user's Id.</param>
        /// <returns>A list of all HabitLog entries for that user.</returns>
        public HabitLogList SelectByUserId(int userId)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableHabitLog WHERE user_id = @userId";
            command.Parameters.AddWithValue("@userId", userId);

            return new HabitLogList(base.ExecuteCommand());
        }

        /// <summary>
        /// Retrieves a HabitLog entry by the habit's Id.
        /// </summary>
        /// <param name="habitId">The habit Id.</param>
        /// <returns>The HabitLog associated with the habit, or null if not found.</returns>
        public HabitLog SelectByHabitId(int habitId)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableHabitLog WHERE habit = @habitId";
            command.Parameters.AddWithValue("@habitId", habitId);

            HabitLogList list = new HabitLogList(base.ExecuteCommand());

            if (list.Count == 0)
                return null;

            return list[0];
        }

        /// <summary>
        /// Retrieves all HabitLog entries for a specific user object.
        /// </summary>
        /// <param name="user">The User entity.</param>
        /// <returns>A list of HabitLog entries for that user.</returns>
        public HabitLogList SelectByUser(User user)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableHabitLog WHERE user_id = @user_id";
            command.Parameters.AddWithValue("@user_id", user.Id);

            return new HabitLogList(base.ExecuteCommand());
        }

        /// <summary>
        /// Deletes a HabitLog entry from the database.
        /// </summary>
        /// <param name="baseEntity">The HabitLog entity to delete.</param>
        /// <returns>Number of affected rows.</returns>
        public override int Delete(BaseEntity baseEntity)
        {
            HabitLog log = baseEntity as HabitLog;

            command.Parameters.Clear();
            command.CommandText = "DELETE FROM TableHabitLog WHERE id = @Id";
            command.Parameters.AddWithValue("@Id", log.Id);

            return base.ExecuteNonQuery();
        }

        /// <summary>
        /// Inserts a new HabitLog record into the database.
        /// </summary>
        /// <param name="baseEntity">The HabitLog entity to insert.</param>
        /// <returns>Number of affected rows.</returns>
        public override int Insert(BaseEntity baseEntity)
        {
            HabitLog log = baseEntity as HabitLog;

            command.Parameters.Clear();
            command.CommandText =
                "INSERT INTO TableHabitLog (user_id, habit, date, done) VALUES (@user_id, @habit, @date, @done)";

            command.Parameters.AddWithValue("@user_id", log.User.Id);
            command.Parameters.AddWithValue("@habit", log.Habit.Id);
            command.Parameters.AddWithValue("@date", log.Date);
            command.Parameters.AddWithValue("@done", log.Done);

            return base.ExecuteNonQuery();
        }

        /// <summary>
        /// Updates an existing HabitLog record in the database.
        /// </summary>
        /// <param name="baseEntity">The HabitLog entity with updated data.</param>
        /// <returns>Number of affected rows.</returns>
        public override int Update(BaseEntity baseEntity)
        {
            HabitLog log = baseEntity as HabitLog;

            command.Parameters.Clear();
            command.CommandText =
                "UPDATE TableHabitLog SET user_id = @user_id, habit = @habit, date = @date, done = @done WHERE id = @Id";

            command.Parameters.AddWithValue("@user_id", log.User.Id);
            command.Parameters.AddWithValue("@habit", log.Habit.Id);
            command.Parameters.AddWithValue("@date", log.Date);
            command.Parameters.AddWithValue("@done", log.Done);
            command.Parameters.AddWithValue("@Id", log.Id);

            return base.ExecuteNonQuery();
        }
    }

}
