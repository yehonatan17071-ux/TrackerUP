using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class HabitLog:BaseEntity
    {
        private User user;   // מקושר ל-TableUsers
        private Habits habit; // מקושר ל-TableHabits
        private DateTime date;
        private bool done;

        public User User
        {
            get { return user; }
            set { user = value; }
        }

        public Habits Habit
        {
            get { return habit; }
            set { habit = value; }
        }

        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        public bool Done
        {
            get { return done; }
            set { done = value; }
        }
    }
    public class HabitLogList : List<HabitLog>
    {
        public HabitLogList() { }
        public HabitLogList(IEnumerable<HabitLog> list) : base(list) { }
        public HabitLogList(IEnumerable<BaseEntity> list) : base(list.Cast<HabitLog>().ToList()) { }

    }
}
