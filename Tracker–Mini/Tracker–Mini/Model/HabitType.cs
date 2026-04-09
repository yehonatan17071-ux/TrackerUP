using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Represents a type or category of habit.
    /// Inherits from BaseEntity to provide a unique identifier.
    /// </summary>
    [DataContract]
    public class HabitType : BaseEntity
    {
        private string name; // The name of the habit type

        /// <summary>
        /// Gets or sets the name of the habit type.
        /// </summary>
        [DataMember]
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
    }

    /// <summary>
    /// A collection of HabitType objects.
    /// Supports construction from IEnumerable of HabitType or BaseEntity.
    /// </summary>
    [CollectionDataContract]
    public class HabitTypeList : List<HabitType>
    {
        /// <summary>
        /// Default constructor.
        /// </summary>
        public HabitTypeList() { }

        /// <summary>
        /// Initializes the collection from an IEnumerable of HabitType.
        /// </summary>
        /// <param name="list">A collection of HabitType objects.</param>
        public HabitTypeList(IEnumerable<HabitType> list) : base(list) { }

        /// <summary>
        /// Initializes the collection from an IEnumerable of BaseEntity, casting each to HabitType.
        /// </summary>
        /// <param name="list">A collection of BaseEntity objects.</param>
        public HabitTypeList(IEnumerable<BaseEntity> list) : base(list.Cast<HabitType>().ToList()) { }
    }

}
