using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Model
{
    /// <summary>
    /// Represents a user in the system.
    /// Inherits from BaseEntity to provide a unique identifier (Id).
    /// </summary>
    [DataContract]
    public class User : BaseEntity
    {
        private string username;
        private string password;
        private string email;
        private DateTime birthdate;

        /// <summary>
        /// Gets or sets the username.
        /// </summary>
        [DataMember]
        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        [DataMember]
        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        /// <summary>
        /// Gets or sets the user's email address.
        /// </summary>
        [DataMember]
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        /// <summary>
        /// Gets or sets the user's birth date.
        /// </summary>
        [DataMember]
        public DateTime Birthdate
        {
            get { return birthdate; }
            set { birthdate = value; }
        }
    }

    /// <summary>
    /// A collection of User objects.
    /// </summary>
    [CollectionDataContract]
    public class UserList : List<User>
    {
        public UserList() { }

        public UserList(IEnumerable<User> list) : base(list) { }

        public UserList(IEnumerable<BaseEntity> list)
            : base(list.Cast<User>().ToList()) { }
    }
}

