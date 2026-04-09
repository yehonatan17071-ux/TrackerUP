using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace WcfService
{
    [ServiceContract]
    /// <summary>
    /// Defines all user-level service operations available to clients.
    /// This includes CRUD for User profile, retrieving habits,
    /// habit types, habit logs and streaks related to a specific user.
    /// </summary>
    public interface IUserService
    {
        #region Users
        [OperationContract]
        bool IsUsernameFree(string username);
        [OperationContract]
        User AddUser(User user);

        [OperationContract]
        bool UpdateUser(User user);

        [OperationContract]
        bool DeleteUser(User user);

         [OperationContract]
        User Login(string email, string password);

        #endregion

        #region Habits

        [OperationContract]
        HabitsList GetHabits();

        #endregion

        #region Type

        [OperationContract]
        HabitTypeList GetTypes();

        #endregion

        #region HabitLog

        [OperationContract]
        HabitLogList GetHabitLog(User user);

        [OperationContract]
        HabitLog AddHabitLog(HabitLog habitLog);

        [OperationContract]
        bool UpdateHabitLog(HabitLog habitLog);

        [OperationContract]
        bool DeleteHabitLog(HabitLog habitLog);

        #endregion

        #region Streaks

        [OperationContract]
        StreaksList GetStreaks(User user);

        #endregion
    }
}