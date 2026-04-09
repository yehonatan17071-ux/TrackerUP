using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;

namespace WcfService
{
    public class UserService : IUserService
    {
        public HabitLog AddHabitLog(HabitLog habitLog)
        {
            HabitLogManager habitLogManager = new HabitLogManager();
            habitLog.Id = habitLogManager.Insert(habitLog);
            return habitLog;
        }

        public User AddUser(User user)
        {
            UserManager userManager = new UserManager();
            userManager.Insert(user);
            return Login(user.Username,user.Password);
        }

        public bool DeleteHabitLog(HabitLog habitLog)
        {
            HabitLogManager habitLogManager = new HabitLogManager();
            return habitLogManager.Delete(habitLog) == 1;
        }

        public bool DeleteUser(User user)
        {
            UserManager userManager = new UserManager();
            return userManager.Delete(user) == 1;
        }

        public HabitLogList GetHabitLog(User user)
        {
            HabitLogManager habitLogManager = new HabitLogManager();
            return habitLogManager.SelectByUser(user);
        }

        public HabitsList GetHabits()
        {
            HabitManager habitsManager = new HabitManager();
            return habitsManager.SelectAll();
        }

        public StreaksList GetStreaks(User user)
        {
            StreaksManager streaksManager = new StreaksManager();
            return streaksManager.SelectByUser(user);
        }

        public HabitTypeList GetTypes()
        {
            HabitTypeManager habitTypeManager = new HabitTypeManager();
            return habitTypeManager.SelectAll();
        }

        public bool UpdateHabitLog(HabitLog habitLog)
        {
            HabitLogManager habitLogManager = new HabitLogManager();
            return habitLogManager.Update(habitLog) == 1;
        }

        public bool UpdateUser(User user)
        {
            UserManager userManager = new UserManager();
            return userManager.Update(user) == 1;
        }

        public UserList GetAllUsers()
        {
            UserManager userManager = new UserManager();
            return userManager.SelectAll();
        }
        public User Login(string email, string password)
        {
            UserManager userManager = new UserManager();
            return userManager.Login(email, password);
        }

        public bool IsUsernameFree(string username)
        {
            UserManager userManager = new UserManager();
            return userManager.SelectByUsername(username)==null;
        }
    }
}