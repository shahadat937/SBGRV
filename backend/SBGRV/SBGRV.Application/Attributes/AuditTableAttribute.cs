using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Attributes
{

    [AttributeUsage(AttributeTargets.Class)]
    public class AuditTableAttribute : Attribute
    {
        public string TableName { get; }

        public AuditTableAttribute(string tableName)
        {
            TableName = tableName;
        }
    }

}
