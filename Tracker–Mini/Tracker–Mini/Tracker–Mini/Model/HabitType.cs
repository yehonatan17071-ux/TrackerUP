using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class HabitType : BaseEntity
    {
        private string name;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public class HabitTypeList : List<HabitType>
        {
            public HabitTypeList() { }
            public HabitTypeList(IEnumerable<HabitType> list) : base(list) { }
            public HabitTypeList(IEnumerable<BaseEntity> list) : base(list.Cast<HabitType>().ToList()) { }

        }
    }
}
