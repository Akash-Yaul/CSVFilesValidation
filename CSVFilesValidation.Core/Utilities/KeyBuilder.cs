using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSVFilesValidation.Core.Utilities
{
    public static class KeyBuilder   //Composite Key Support
    {
        public static string BuildKey(Dictionary<string, string> record, List<string> keyFields)
        {
            StringBuilder key = new StringBuilder();
            foreach (var field in keyFields)
            {
                key.Append(record[field]).Append("|");
            }
            return key.ToString();
        }

    }
}
