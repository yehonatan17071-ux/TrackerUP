using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Streaks:BaseEntity
    {
        private Habits habit; // FK to TableHabitLog
        private DateTime start;
        private DateTime end;

        public Habits Habit
        {
            get { return habit; }
            set { habit = value; }
        }

        public DateTime Start
        {
            get { return start; }
            set { start = value; }
        }

        public DateTime End
        {
            get { return end; }
            set { end = value; }
        }
    }
    public class StreaksList : List<Streaks>
    {
        public StreaksList() { }
        public StreaksList(IEnumerable<Streaks> list) : base(list) { }
        public StreaksList(IEnumerable<BaseEntity> list) : base(list.Cast<Streaks>().ToList()) { }

    }

}
