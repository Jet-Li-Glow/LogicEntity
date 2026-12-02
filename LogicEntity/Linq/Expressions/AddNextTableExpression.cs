using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LogicEntity.Linq.Expressions
{
    public class AddNextTableExpression : TableExpression
    {
        public AddNextTableExpression(TableExpression source, PropertyInfo keyPropertyInfo, bool isDatabaseGeneratedKey, object element)
        {
            Source = source;

            KeyPropertyInfo = keyPropertyInfo;

            IsDatabaseGeneratedKey = isDatabaseGeneratedKey;

            Element = element;
        }

        public override Type Type => typeof(ulong);

        public TableExpression Source { get; private set; }

        public PropertyInfo KeyPropertyInfo { get; private set; }

        public bool IsDatabaseGeneratedKey { get; private set; }

        public object Element { get; private set; }
    }
}
