using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class User : BaseEntity
    {
        private string name;
        private int uid;
        private string email;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Uid
        {
            get { return uid; }
            set { uid = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }
    }

    public class UserList : List<User>
    {
        public UserList() { }
        public UserList(IEnumerable<User> list) : base(list) { }
        public UserList(IEnumerable<BaseEntity> list) : base(list.Cast<User>().ToList()) { }

    }

}
