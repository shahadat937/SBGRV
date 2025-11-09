using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Domain
{
    public class AuditRecord
    {
        public int RecordId { get; set; } // PK, Identity

        public Guid? TransactionId { get; set; } // Optional grouping of related changes

        public string ActionName { get; set; } = string.Empty; // e.g., INSERT, UPDATE, DELETE

        public string TableName { get; set; } = string.Empty;

        public string? SchemaName { get; set; }

        public string PKValue { get; set; } = string.Empty; // Primary key of affected row

        public string? ColumnName { get; set; } // Optional, for column-level changes

        public string? PreviousValue { get; set; }

        public string? ModifiedValue { get; set; }

        public string? UserId { get; set; }

        public string? UserName { get; set; }

        public string? IPAddress { get; set; }
        public string? HandlerName { get; set; }

        public string? ActionByApp { get; set; }

        public DateTime CreateDate { get; set; } = DateTime.Now;
    }
}
