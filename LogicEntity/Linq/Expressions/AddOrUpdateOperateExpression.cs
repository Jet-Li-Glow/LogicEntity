using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LogicEntity.Linq.Expressions
{
    public class AddOrUpdateOperateExpression : OperateExpression
    {
        public AddOrUpdateOperateExpression(TableExpression source, PropertyInfo keyPropertyInfo, bool isDatabaseGeneratedKey, IEnumerable elements)
        {
            if (elements is null)
                throw new ArgumentNullException(nameof(elements));

            Source = source;

            KeyPropertyInfo = keyPropertyInfo;

            IsDatabaseGeneratedKey = isDatabaseGeneratedKey;

            Elements = elements;
        }

        public TableExpression Source { get; private set; }

        public PropertyInfo KeyPropertyInfo { get; private set; }

        public bool IsDatabaseGeneratedKey { get; private set; }

        public IEnumerable Elements { get; private set; }
    }
}
