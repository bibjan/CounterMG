using Microsoft.Maui.Storage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace counter.Models
{
    public class Counter
    {

        public int Value { get; set; }
        public string FileName { get; set; }
        public string? Name { get; set; }

        private Counter()
        {
            FileName = $"{Path.GetRandomFileName()}.counter.xml";
        }

        public Counter(int startValue) : this()
        {
            Value = startValue;
        }

        public void Save()
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, FileName);
            var file = new XDocument(
                new XElement("Counter",
                    new XElement("Name", Name),
                    new XElement("Value", Value)
                )
            );
            file.Save(path);
        }

        public void Add()
        {
            Value++;
            Save();
        }

        public void Subtract()
        {
            Value--;
            Save();
        }

        public static IEnumerable<Counter> LoadAll()
        {
            var dir = FileSystem.AppDataDirectory;

            if (!Directory.Exists(dir))
            {
                yield break;
            }

            var files = Directory.EnumerateFiles(dir, "*.counter.xml")
                .OrderBy(f => File.GetCreationTime(f));

            foreach (var file in files)
            {
                Counter? parsed = null;
                    var saveFile = XDocument.Load(file);
                    var root = saveFile.Root;
                    if (root != null)
                    {
                        var nameElement = root.Element("Name");
                        string name;
                        if (nameElement != null)
                        {
                            name = nameElement.Value;
                        }
                        else
                        {
                            name = string.Empty;
                        }
                        var valueStr = root.Element("Value")?.Value;
                        if (int.TryParse(valueStr, out var value))
                        {
                            parsed = new Counter(value)
                            {
                                FileName = Path.GetFileName(file),
                                Name = name
                            };
                        }
                    }

                if (parsed != null)
                    yield return parsed;
            }
        }

    }
}
