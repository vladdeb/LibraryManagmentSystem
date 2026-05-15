using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace LibraryManagmentSystem.Serializers
{
    internal class XMLSerializer
    {
        private readonly XmlSerializer _serializer = new XmlSerializer(typeof(List<LibraryItem>));
        public void Serialize(string fileName, List<LibraryItem> items)
        {
            using (FileStream fs = new FileStream(fileName, FileMode.Create))
            {
                _serializer.Serialize(fs, items);
            }
        }

        public List<LibraryItem> Deserialize(string fileName)
        {
            if (!File.Exists(fileName)) return new List<LibraryItem>();

            using (FileStream fs = new FileStream(fileName, FileMode.Open))
            {
                return (List<LibraryItem>)_serializer.Deserialize(fs);
            }
        }
    }
}
