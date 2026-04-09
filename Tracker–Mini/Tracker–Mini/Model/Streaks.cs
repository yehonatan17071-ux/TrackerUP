using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Represents a streak for a habit, including start and end dates.
    /// Inherits from BaseEntity to provide a unique identifier.
    /// </summary>
    [DataContract]
    public class Streaks : BaseEntity
    {
        private Habits habit; // The habit associated with this streak (foreign key to TableHabits)
        private DateTime start; // The start date of the streak
        private DateTime end;   // The end date of the streak

        /// <summary>
        /// Gets or sets the habit associated with this streak.
        /// </summary>
        [DataMember]
        public Habits Habit
        {
            get { return habit; }
            set { habit = value; }
        }

        /// <summary>
        /// Gets or sets the start date of the streak.
        /// </summary>
        [DataMember]
        public DateTime Start
        {
            get { return start; }
            set { start = value; }
        }

        /// <summary>
        /// Gets or sets the end date of the streak.
        /// </summary>
        [DataMember]
        public DateTime End
        {
            get { return end; }
            set { end = value; }
        }
    }

    /// <summary>
    /// A collection of Streaks objects.
    /// Supports construction from IEnumerable of Streaks or BaseEntity.
    /// </summary>
    [CollectionDataContract]
    public class StreaksList : List<Streaks>
    {
        /// <summary>
        /// Default constructor.
        /// </summary>
        public StreaksList() { }

        /// <summary>
        /// Initializes the collection from an IEnumerable of Streaks.
        /// </summary>
        /// <param name="list">A collection of Streaks objects.</param>
        public StreaksList(IEnumerable<Streaks> list) : base(list) { }

        /// <summary>
        /// Initializes the collection from an IEnumerable of BaseEntity, casting each to Streaks.
        /// </summary>
        /// <param name="list">A collection of BaseEntity objects.</param>
        public StreaksList(IEnumerable<BaseEntity> list) : base(list.Cast<Streaks>().ToList()) { }
    }


}
