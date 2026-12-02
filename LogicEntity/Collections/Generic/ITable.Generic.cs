using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LogicEntity.Collections.Generic
{
    public interface ITable<T> : IDataTable<T>
    {
        public PropertyInfo KeyPropertyInfo { get; }

        public bool IsDatabaseGeneratedKey { get; }
    }
}
