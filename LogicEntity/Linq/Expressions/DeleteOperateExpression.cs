using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicEntity.Linq.Expressions
{
    public class DeleteOperateExpression : OperateExpression
    {
        public DeleteOperateExpression(TableExpression source, object selectors)
        {
            Source = source;

            Selectors = selectors;
        }

        public TableExpression Source { get; private set; }

        public object Selectors { get; private set; }
    }
}
