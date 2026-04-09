using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;

namespace WcfService
{
    /// <summary>
    /// Service class providing CRUD operations for all entities in the system.
    /// Wraps all Manager classes to create a unified service layer.
    /// </summary>
    public class AdminService : IAdminService
    {
        /// <summary>
        /// Adds a new HabitLog to the database.
        /// </summary>
        /// <param name="habitLog">HabitLog object to insert.</param>
        /// <returns>The same HabitLog object with an updated Id.</returns>
        public int AddHabitLog(HabitLog habitLog)
        {
            HabitLogManager habitLogManager = new HabitLogManager();
            return habitLogManager.Insert(habitLog);
        }

        /// <summary>
        /// Adds a new Habit to the database.
        /// </summary>
        /// <param name="habits">Habits object to insert.</param>
        /// <returns>The inserted Habits object with updated Id.</returns>
        public int AddHabits(Habits habits)
        {
            HabitManager habitsManager = new HabitManager();
            return habitsManager.Insert(habits);
        }

        /// <summary>
        /// Adds a new Streak entry to the database.
        /// </summary>
        /// <param name="Streaks">Streaks object to insert.</param>
        /// <returns>The inserted Streaks object with updated Id.</returns>
        public int AddStreaks(Streaks Streaks)
        {
            StreaksManager streaksManager = new StreaksManager();
            return streaksManager.Insert(Streaks);
        }

        /// <summary>
        /// Adds a new HabitType to the database.
        /// </summary>
        /// <param name="type">HabitType object to insert.</param>
        /// <returns>The inserted HabitType with updated Id.</returns>
        public int AddType(HabitType type)
        {
            HabitTypeManager streaksManager = new HabitTypeManager();
            return streaksManager.Insert(type);
        }

        /// <summary>
        /// Adds a new User to the database.
        /// </summary>
        /// <param name="user">User object to insert.</param>
        /// <returns>The inserted User with updated Id.</returns>
        public int AddUser(User user)
        {
            UserManager userManager = new UserManager();
            return userManager.Insert(user);
        }

        /// <summary>
        /// Deletes an existing HabitLog.
        /// </summary>
        /// <param name="habitLog">HabitLog object to delete.</param>
        /// <returns>True if delete succeeded, False otherwise.</returns>
        public bool DeleteHabitLog(HabitLog habitLog)
        {
            HabitLogManager habitLogManager = new HabitLogManager();
            return habitLogManager.Delete(habitLog) == 1;
        }

        /// <summary>
        /// Deletes an existing Habits object.
        /// </summary>
        /// <param name="habits">Habits entity to delete.</param>
        /// <returns>True if delete succeeded.</returns>
        public bool DeleteHabits(Habits habits)
        {
            HabitManager habitsManager = new HabitManager();
            return habitsManager.Delete(habits) == 1;
        }

        /// <summary>
        /// Deletes a Streaks entity from the database.
        /// </summary>
        /// <param name="Streaks">Streaks entity to delete.</param>
        /// <returns>True if delete succeeded.</returns>
        public bool DeleteStreaks(Streaks Streaks)
        {
            StreaksManager streaksManager = new StreaksManager();
            return streaksManager.Delete(Streaks) == 1;
        }

        /// <summary>
        /// Deletes a HabitType from the database.
        /// </summary>
        /// <param name="type">HabitType entity to delete.</param>
        /// <returns>True if delete succeeded.</returns>
        public bool DeleteType(HabitType type)
        {
            HabitTypeManager habitTypeManager = new HabitTypeManager();
            return habitTypeManager.Delete(type) == 1;
        }

        /// <summary>
        /// Deletes a User from the database.
        /// </summary>
        /// <param name="user">User entity to delete.</param>
        /// <returns>True if deletion succeeded.</returns>
        public bool DeleteUser(User user)
        {
            HabitLogManager habitLogManager = new HabitLogManager();
            HabitLogList habitLogs = habitLogManager.SelectByUserId(user.Id);

            for (int i = 0; i < habitLogs.Count; i++)
            {
                habitLogManager.Delete(habitLogs[i]);
            }

            UserManager userManager = new UserManager();
            return userManager.Delete(user) == 1;
        }




        /// <summary>
        /// Retrieves all HabitLog entries.
        /// </summary>
        /// <returns>List of HabitLogs.</returns>
        public HabitLogList GetHabitLog()
        {
            HabitLogManager habitLogManager = new HabitLogManager();
            return habitLogManager.SelectAll();
        }

        /// <summary>
        /// Retrieves all Habits entries.
        /// </summary>
        /// <returns>List of Habits.</returns>
        public HabitsList GetHabits()
        {
            HabitManager habitsManager = new HabitManager();
            return habitsManager.SelectAll();
        }

        /// <summary>
        /// Retrieves all Streaks records.
        /// </summary>
        /// <returns>List of Streaks.</returns>
        public StreaksList GetStreaks()
        {
            StreaksManager streaksManager = new StreaksManager();
            return streaksManager.SelectAll();
        }

        /// <summary>
        /// Retrieves all HabitType entries.
        /// </summary>
        /// <returns>List of HabitTypes.</returns>
        public HabitTypeList GetTypes()
        {
            HabitTypeManager habitTypeManager = new HabitTypeManager();
            return habitTypeManager.SelectAll();
        }

        /// <summary>
        /// Retrieves all users.
        /// </summary>
        /// <returns>List of users.</returns>
        public UserList GetUsers()
        {
            UserManager userManager = new UserManager();
            return userManager.SelectAll();
        }

        public User Login(string username, string password)
        {
            UserManager userManager = new UserManager();
            User user= userManager.Login(username, password);
            if (userManager.IsAdmin(user.Id))
            {
                return user;
            }
            return null;
        }


        /// <summary>
        /// Updates an existing HabitLog in the database.
        /// </summary>
        /// <param name="habitLog">Updated HabitLog object.</param>
        /// <returns>True if update succeeded.</returns>
        public bool UpdateHabitLog(HabitLog habitLog)
        {
            HabitLogManager habitLogManager = new HabitLogManager();
            return habitLogManager.Update(habitLog) == 1;
        }

        /// <summary>
        /// Updates an existing Habit entry.
        /// </summary>
        /// <param name="habits">Updated Habits entity.</param>
        /// <returns>True if update succeeded.</returns>
        public bool UpdateHabits(Habits habits)
        {
            HabitManager habitManager = new HabitManager();
            return habitManager.Update(habits) == 1;
        }

        /// <summary>
        /// Updates an existing Streaks record.
        /// </summary>
        /// <param name="Streaks">Updated Streaks object.</param>
        /// <returns>True if update succeeded.</returns>
        public bool UpdateStreaks(Streaks Streaks)
        {
            StreaksManager streaksManager = new StreaksManager();
            return streaksManager.Update(Streaks) == 1;
        }

        /// <summary>
        /// Updates a HabitType entity.
        /// </summary>
        /// <param name="type">Updated HabitType entity.</param>
        /// <returns>True if update succeeded.</returns>
        public bool UpdateType(HabitType type)
        {
            HabitTypeManager habitTypeManager = new HabitTypeManager();
            return habitTypeManager.Update(type) == 1;
        }

        /// <summary>
        /// Updates a User entity.
        /// </summary>
        /// <param name="user">Updated User object.</param>
        /// <returns>True if update succeeded.</returns>
        public bool UpdateUser(User user)
        {
            UserManager userManager = new UserManager();
            return userManager.Update(user) == 1;
        }
    }

}
