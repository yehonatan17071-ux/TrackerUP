using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Represents a habit that a user can perform.
    /// Inherits from BaseEntity to provide a unique identifier.
    /// </summary>
    [DataContract]
    public class Habits : BaseEntity
    {
        private string title;      // The name of the habit
        private string desc;       // Description of the habit
        private HabitType type;    // Linked to TableType (category of the habit)

        /// <summary>
        /// Gets or sets the title of the habit.
        /// </summary>
        [DataMember]
        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        /// <summary>
        /// Gets or sets the description of the habit.
        /// </summary>
        [DataMember]
        public string Desc
        {
            get { return desc; }
            set { desc = value; }
        }

        /// <summary>
        /// Gets or sets the type (category) of the habit.
        /// </summary>
        [DataMember]
        public HabitType Type
        {
            get { return type; }
            set { type = value; }
        }
    }

    /// <summary>
    /// A collection of Habits objects.
    /// Supports construction from IEnumerable of Habits or BaseEntity.
    /// </summary>
    [CollectionDataContract]
    public class HabitsList : List<Habits>
    {
        /// <summary>
        /// Default constructor.
        /// </summary>
        public HabitsList() { }

        /// <summary>
        /// Initializes the collection from an IEnumerable of Habits.
        /// </summary>
        /// <param name="list">A collection of Habits objects.</param>
        public HabitsList(IEnumerable<Habits> list) : base(list) { }

        /// <summary>
        /// Initializes the collection from an IEnumerable of BaseEntity, casting each to Habits.
        /// </summary>
        /// <param name="list">A collection of BaseEntity objects.</param>
        public HabitsList(IEnumerable<BaseEntity> list) : base(list.Cast<Habits>().ToList()) { }
    }


}
