using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class HabitManager : BaseManager
    {
        /// <summary>
        /// Creates a new Habits entity instance.
        /// </summary>
        /// <returns>A new Habits object.</returns>
        protected override BaseEntity NewEntity()
        {
            return new Habits(); // יצירת אובייקט Habit חדש
        }

        /// <summary>
        /// Maps database row values into a Habits model.
        /// </summary>
        /// <param name="baseEntity">The Habits entity to populate with data.</param>
        /// <returns>A fully populated Habits object.</returns>
        protected override BaseEntity CreateModel(BaseEntity baseEntity)
        {
            Habits habit = baseEntity as Habits;

            habit.Id = int.Parse(reader["id"].ToString());
            habit.Title = reader["title"].ToString();
            habit.Desc = reader["desc"].ToString();

            HabitTypeManager habitTypeManager = new HabitTypeManager();
            habit.Type = habitTypeManager.SelectById(int.Parse(reader["habitType"].ToString()));

            return habit;
        }

        /// <summary>
        /// Retrieves all habits from the database.
        /// </summary>
        /// <returns>A list containing all habit records.</returns>
        public HabitsList SelectAll()
        {
            command.CommandText = "SELECT * FROM TableHabits";
            HabitsList habits = new HabitsList(base.ExecuteCommand());
            return habits;
        }

        /// <summary>
        /// Retrieves a specific habit by its Id.
        /// </summary>
        /// <param name="id">The habit Id.</param>
        /// <returns>The matching Habits object, or null if not found.</returns>
        public Habits SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableHabits WHERE id = @Id";
            command.Parameters.AddWithValue("@Id", id);

            HabitsList habits = new HabitsList(base.ExecuteCommand());

            if (habits.Count == 0)
                return null;

            return habits[0];
        }

        /// <summary>
        /// Retrieves all habits that belong to a specific habit type.
        /// </summary>
        /// <param name="habitType">The habit type Id.</param>
        /// <returns>A list of habits associated with the given habit type.</returns>
        public HabitsList SelectByHabitType(int habitType)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableHabits WHERE habitType = @habitType";
            command.Parameters.AddWithValue("@habitType", habitType);

            return new HabitsList(base.ExecuteCommand());
        }

        /// <summary>
        /// Deletes a habit from the database.
        /// </summary>
        /// <param name="baseEntity">The Habits object to delete.</param>
        /// <returns>The number of rows removed.</returns>
        public override int Delete(BaseEntity baseEntity)
        {
            Habits habit = baseEntity as Habits;

            command.Parameters.Clear();
            command.CommandText = "DELETE FROM TableHabits WHERE id = @Id";
            command.Parameters.AddWithValue("@Id", habit.Id);

            return base.ExecuteNonQuery();
        }

        /// <summary>
        /// Inserts a new habit into the database.
        /// </summary>
        /// <param name="baseEntity">The Habits object to insert.</param>
        /// <returns>The number of inserted rows.</returns>
        public override int Insert(BaseEntity baseEntity)
        {
            Habits habit = baseEntity as Habits;

            command.Parameters.Clear();
            command.CommandText =
                "INSERT INTO TableHabits ([title], [desc], [habitType]) VALUES (@title, @desc, @habitType)";

            command.Parameters.AddWithValue("@title", habit.Title);
            command.Parameters.AddWithValue("@desc", habit.Desc);
            command.Parameters.AddWithValue("@habitType", habit.Type.Id);

            return base.ExecuteNonQuery();
        }

        /// <summary>
        /// Updates an existing habit in the database.
        /// </summary>
        /// <param name="baseEntity">The Habits object with updated fields.</param>
        /// <returns>The number of updated rows.</returns>
        public override int Update(BaseEntity baseEntity)
        {
            Habits habit = baseEntity as Habits;

            command.Parameters.Clear();
            command.CommandText =
                "UPDATE TableHabits SET [title] = @title, [desc] = @desc, [habitType] = @habitType WHERE id = @Id";

            command.Parameters.AddWithValue("@title", habit.Title);
            command.Parameters.AddWithValue("@desc", habit.Desc);
            command.Parameters.AddWithValue("@habitType", habit.Type);
            command.Parameters.AddWithValue("@Id", habit.Id);

            return base.ExecuteNonQuery();
        }
    }

}
