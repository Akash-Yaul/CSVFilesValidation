using CSVFilesValidation.Core.Models;
using CSVFilesValidation.Core.Utilities;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSVFilesValidation.Core.Services
{
    public class CsvReader
    {
        public Dictionary<string, CsvRecord> Read(string path, List<string> keyFields)
        {
            var records = new Dictionary<string, CsvRecord>();

            using (var reader = new StreamReader(path))
            {
                var headers = reader.ReadLine()?.Split(',');

                while (!reader.EndOfStream)
                {
                    var values = reader.ReadLine()?.Split(',');
                    var fieldMap = new Dictionary<string, string>();

                    for (int i = 0; i < headers?.Length; i++)
                        fieldMap[headers[i]] = i < values.Length ? values[i] : string.Empty;

                    var key = KeyBuilder.BuildKey(fieldMap, keyFields);

                    if (records.ContainsKey(key))
                    {
                        throw new InvalidDataException($"Duplicate primary key detected: {key}");
                    }

                    records.Add(key, new CsvRecord
                    {
                        Key = key,
                        Fields = fieldMap
                    });
                }
            }
            return records;
        }

    }
}
