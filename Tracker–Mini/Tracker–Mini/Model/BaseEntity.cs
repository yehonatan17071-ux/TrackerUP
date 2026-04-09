using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Base class for all entities in the system.
    /// Provides a unique identifier property for derived classes.
    /// </summary>
    [DataContract]
    public class BaseEntity
    {
        private int id;

        /// <summary>
        /// Gets or sets the unique identifier of the entity.
        /// </summary>
        [DataMember]
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
    }

}
