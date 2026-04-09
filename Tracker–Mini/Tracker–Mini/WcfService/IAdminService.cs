using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace WcfService
{
    [ServiceContract]
    /// <summary>
    /// Defines all administrative service operations available to clients.
    /// Provides CRUD functionality for Users, Habits, Habit Types, Habit Logs and Streaks.
    /// This interface is exposed as a WCF service.
    /// </summary>
    public interface IAdminService
    {
        #region Users

        /// <summary>
        /// Retrieves all users from the database.
        /// </summary>
        /// <returns>A list of User entities.</returns>
        [OperationContract]
        UserList GetUsers();

        /// <summary>
        /// Authenticates a user by username/email and password.
        /// </summary>
        /// <param name="username">The user's username or email.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>The authenticated user, or null if authentication fails.</returns>
        [OperationContract]
        User Login(string username, string password);


        /// <summary>
        /// Adds a new user to the system.
        /// </summary>
        /// <param name="user">User object to add.</param>
        /// <returns>The inserted User with an assigned Id.</returns>
        [OperationContract]
        int AddUser(User user);

        /// <summary>
        /// Updates an existing user in the database.
        /// </summary>
        /// <param name="user">Updated User object.</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        [OperationContract]
        bool UpdateUser(User user);

        /// <summary>
        /// Deletes a user from the database.
        /// </summary>
        /// <param name="user">User to delete.</param>
        /// <returns>True if deletion succeeded; otherwise false.</returns>
        [OperationContract]
        bool DeleteUser(User user);

        #endregion

        #region Habits

        /// <summary>
        /// Retrieves all habits from the database.
        /// </summary>
        /// <returns>A list of Habits entities.</returns>
        [OperationContract]
        HabitsList GetHabits();

        /// <summary>
        /// Adds a new habit to the system.
        /// </summary>
        /// <param name="habits">Habits object to insert.</param>
        /// <returns>The inserted Habits with assigned Id.</returns>
        [OperationContract]
        int AddHabits(Habits habits);

        /// <summary>
        /// Updates an existing habit.
        /// </summary>
        /// <param name="habits">Updated Habits object.</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        [OperationContract]
        bool UpdateHabits(Habits habits);

        /// <summary>
        /// Deletes a habit from the database.
        /// </summary>
        /// <param name="habits">Habits entity to delete.</param>
        /// <returns>True if deletion succeeded; otherwise false.</returns>
        [OperationContract]
        bool DeleteHabits(Habits habits);

        #endregion

        #region Type

        /// <summary>
        /// Retrieves all habit types from the system.
        /// </summary>
        /// <returns>A list of HabitType entities.</returns>
        [OperationContract]
        HabitTypeList GetTypes();

        /// <summary>
        /// Adds a new habit type.
        /// </summary>
        /// <param name="type">HabitType object to insert.</param>
        /// <returns>The inserted HabitType with assigned Id.</returns>
        [OperationContract]
        int AddType(HabitType type);

        /// <summary>
        /// Updates an existing habit type.
        /// </summary>
        /// <param name="type">Updated HabitType entity.</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        [OperationContract]
        bool UpdateType(HabitType type);

        /// <summary>
        /// Deletes a habit type.
        /// </summary>
        /// <param name="type">HabitType entity to delete.</param>
        /// <returns>True if deletion succeeded; otherwise false.</returns>
        [OperationContract]
        bool DeleteType(HabitType type);

        #endregion

        #region HabitLog

        /// <summary>
        /// Retrieves all habit logs.
        /// </summary>
        /// <returns>A list of HabitLog entities.</returns>
        [OperationContract]
        HabitLogList GetHabitLog();

        /// <summary>
        /// Adds a new habit log entry.
        /// </summary>
        /// <param name="habitLog">HabitLog object to insert.</param>
        /// <returns>The inserted HabitLog with assigned Id.</returns>
        [OperationContract]
        int AddHabitLog(HabitLog habitLog);

        /// <summary>
        /// Updates an existing habit log entry.
        /// </summary>
        /// <param name="habitLog">Updated HabitLog entity.</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        [OperationContract]
        bool UpdateHabitLog(HabitLog habitLog);

        /// <summary>
        /// Deletes a habit log entry.
        /// </summary>
        /// <param name="habitLog">HabitLog entity to delete.</param>
        /// <returns>True if deletion succeeded; otherwise false.</returns>
        [OperationContract]
        bool DeleteHabitLog(HabitLog habitLog);

        #endregion

        #region Streaks

        /// <summary>
        /// Retrieves all streak records.
        /// </summary>
        /// <returns>A list of Streaks entities.</returns>
        [OperationContract]
        StreaksList GetStreaks();

        /// <summary>
        /// Adds a new streak record.
        /// </summary>
        /// <param name="Streaks">Streaks object to insert.</param>
        /// <returns>The inserted Streaks with assigned Id.</returns>
        [OperationContract]
        int AddStreaks(Streaks Streaks);

        /// <summary>
        /// Updates an existing streak record.
        /// </summary>
        /// <param name="Streaks">Updated Streaks entity.</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        [OperationContract]
        bool UpdateStreaks(Streaks Streaks);

        /// <summary>
        /// Deletes a streak record.
        /// </summary>
        /// <param name="Streaks">Streaks entity to delete.</param>
        /// <returns>True if deletion succeeded; otherwise false.</returns>
        [OperationContract]
        bool DeleteStreaks(Streaks Streaks);

        #endregion
    }

}