using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Represents a log entry for a habit performed by a user.
    /// Inherits from BaseEntity to provide a unique identifier.
    /// </summary>
    [DataContract]
    public class HabitLog : BaseEntity
    {
        private User user;     // Linked to TableUsers
        private Habits habit;  // Linked to TableHabits
        private DateTime date; // Date of the habit log
        private bool done;     // Indicates if the habit was completed

        /// <summary>
        /// Gets or sets the user associated with this habit log.
        /// </summary>
        [DataMember]
        public User User
        {
            get { return user; }
            set { user = value; }
        }

        /// <summary>
        /// Gets or sets the habit associated with this log.
        /// </summary>
        [DataMember]
        public Habits Habit
        {
            get { return habit; }
            set { habit = value; }
        }

        /// <summary>
        /// Gets or sets the date when the habit was performed.
        /// </summary>
        [DataMember]
        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the habit was completed.
        /// </summary>
        [DataMember]
        public bool Done
        {
            get { return done; }
            set { done = value; }
        }
    }

    /// <summary>
    /// A collection of HabitLog objects.
    /// Supports construction from IEnumerable of HabitLog or BaseEntity.
    /// </summary>
    [CollectionDataContract]
    public class HabitLogList : List<HabitLog>
    {
        /// <summary>
        /// Default constructor.
        /// </summary>
        public HabitLogList() { }

        /// <summary>
        /// Initializes the collection from an IEnumerable of HabitLog.
        /// </summary>
        /// <param name="list">A collection of HabitLog objects.</param>
        public HabitLogList(IEnumerable<HabitLog> list) : base(list) { }

        /// <summary>
        /// Initializes the collection from an IEnumerable of BaseEntity, casting each to HabitLog.
        /// </summary>
        /// <param name="list">A collection of BaseEntity objects.</param>
        public HabitLogList(IEnumerable<BaseEntity> list) : base(list.Cast<HabitLog>().ToList()) { }
    }

}
