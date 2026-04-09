using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class StreaksManager : BaseManager
    {
        /// <summary>
        /// Creates a new Streaks entity instance.
        /// </summary>
        /// <returns>A new Streaks object.</returns>
        protected override BaseEntity NewEntity()
        {
            return new Streaks(); // מחזירים אובייקט מסוג Streak
        }

        /// <summary>
        /// Maps database-row values into a Streaks model object.
        /// </summary>
        /// <param name="baseEntity">The Streaks object to populate.</param>
        /// <returns>A fully populated Streaks entity.</returns>
        protected override BaseEntity CreateModel(BaseEntity baseEntity)
        {
            Streaks streak = baseEntity as Streaks;

            streak.Id = int.Parse(reader["id"].ToString());

            HabitManager habitManager = new HabitManager();
            streak.Habit = habitManager.SelectById(int.Parse(reader["habit"].ToString()));

            streak.Start = DateTime.Parse(reader["start"].ToString());
            streak.End = DateTime.Parse(reader["end"].ToString());

            return streak;
        }

        /// <summary>
        /// Retrieves all streaks from the database.
        /// </summary>
        /// <returns>A list of all streak records.</returns>
        public StreaksList SelectAll()
        {
            command.CommandText = "SELECT * FROM TableStreaks";
            StreaksList streaks = new StreaksList(base.ExecuteCommand());
            return streaks;
        }

        /// <summary>
        /// Retrieves a Streaks entity by its unique Id.
        /// </summary>
        /// <param name="id">The streak Id.</param>
        /// <returns>The matching Streaks object, or null if not found.</returns>
        public Streaks SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableStreaks WHERE id = @Id";
            command.Parameters.AddWithValue("@Id", id);

            StreaksList streaks = new StreaksList(base.ExecuteCommand());

            if (streaks.Count == 0)
                return null;

            return streaks[0];
        }

        /// <summary>
        /// Retrieves all streaks associated with a specific habit.
        /// </summary>
        /// <param name="habitId">The habit Id.</param>
        /// <returns>A list of streaks belonging to the given habit.</returns>
        public StreaksList SelectByHabitId(int habitId)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableStreaks WHERE habit = @HabitId";
            command.Parameters.AddWithValue("@HabitId", habitId);

            return new StreaksList(base.ExecuteCommand());
        }

        /// <summary>
        /// Retrieves all streaks associated with a specific user.
        /// Uses joins between HabitLog, Habits, and Streaks tables.
        /// </summary>
        /// <param name="user">The user whose streaks should be fetched.</param>
        /// <returns>A list of streaks related to the user.</returns>
        public StreaksList SelectByUser(User user)
        {
            command.Parameters.Clear();
            command.CommandText =
                "SELECT TableStreaks.* " +
                "FROM TableHabitLog " +
                "INNER JOIN TableHabits ON TableHabitLog.habit_id = TableHabits.id " +
                "INNER JOIN TableStreaks ON TableHabits.id = TableStreaks.habit " +
                "WHERE TableHabitLog.user_id = @UserId";

            command.Parameters.AddWithValue("@UserId", user.Id);

            return new StreaksList(base.ExecuteCommand());
        }

        /// <summary>
        /// Deletes a streak record from the database.
        /// </summary>
        /// <param name="baseEntity">The streak entity to delete.</param>
        /// <returns>The number of rows removed.</returns>
        public override int Delete(BaseEntity baseEntity)
        {
            Streaks streak = baseEntity as Streaks;

            command.Parameters.Clear();
            command.CommandText = "DELETE FROM TableStreaks WHERE id = @Id";
            command.Parameters.AddWithValue("@Id", streak.Id);

            return base.ExecuteNonQuery();
        }

        /// <summary>
        /// Inserts a new streak record into the database.
        /// </summary>
        /// <param name="baseEntity">The streak entity to insert.</param>
        /// <returns>The number of rows inserted.</returns>
        public override int Insert(BaseEntity baseEntity)
        {
            Streaks streak = baseEntity as Streaks;

            command.Parameters.Clear();
            command.CommandText =
                "INSERT INTO TableStreaks (habit, start, end) VALUES (@habit, @start, @end)";

            command.Parameters.AddWithValue("@habit", streak.Habit);
            command.Parameters.AddWithValue("@start", streak.Start);
            command.Parameters.AddWithValue("@end", streak.End);

            return base.ExecuteNonQuery();
        }

        /// <summary>
        /// Updates an existing streak record in the database.
        /// </summary>
        /// <param name="baseEntity">The streak entity with updated data.</param>
        /// <returns>The number of rows updated.</returns>
        public override int Update(BaseEntity baseEntity)
        {
            Streaks streak = baseEntity as Streaks;

            command.Parameters.Clear();
            command.CommandText =
                "UPDATE TableStreaks SET habit = @habit, start = @start, end = @end WHERE id = @Id";

            command.Parameters.AddWithValue("@habit", streak.Habit);
            command.Parameters.AddWithValue("@start", streak.Start);
            command.Parameters.AddWithValue("@end", streak.End);
            command.Parameters.AddWithValue("@Id", streak.Id);

            return base.ExecuteNonQuery();
        }
    }

}
