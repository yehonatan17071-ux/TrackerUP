using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Habits : BaseEntity
    {
        private string title;
        private string desc;
        private HabitType type; // מקושר ל-TableType

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Desc
        {
            get { return desc; }
            set { desc = value; }
        }

        public HabitType Type
        {
            get { return type; }
            set { type = value; }
        }
    }
    public class HabitTypeList : List<HabitType>
    {
        public HabitTypeList() { }
        public HabitTypeList(IEnumerable<HabitType> list) : base(list) { }
        public HabitTypeList(IEnumerable<BaseEntity> list) : base(list.Cast<HabitType>().ToList()) { }

    }

}
