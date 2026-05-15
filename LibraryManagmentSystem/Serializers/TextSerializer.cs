using LibraryManagmentSystem.Exceptions;
using LibraryManagmentSystem.Factories;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Serializers
{
    internal class TextSerializer : ILibrarySerializer
    {
        private LibraryFactory _factory;
        private Dictionary<string, IItemSerializer> _converters = new();
        public TextSerializer(LibraryFactory factory)
        {
            _factory = factory;
            var serializerTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => typeof(IItemSerializer).IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract);
            foreach (var type in serializerTypes)
            {
                var serializer = (IItemSerializer)Activator.CreateInstance(type);
                _converters.Add(serializer.TypeName, serializer);
            }
        }
        private LibraryItem DeserializeItem(in string serialized)
        {
            string[] data = serialized.Split('|');
            string type = data[0];
            data = data[1..];
            return _factory.CreateItem(type, data);
        }
        public List<LibraryItem> Deserialize(in string filePath)
        {
            string[] serialized = File.ReadAllLines(filePath);
            List<LibraryItem> result = new();
            int i = 0;
            foreach (string line in serialized)
            {
                try
                {
                    result.Add(DeserializeItem(line));
                }
                catch (FactoryNotFoundException e)
                {
                    Console.WriteLine("Line {0}: {1}", i, e.Message);
                }
                catch (FormatException e)
                {
                    Console.WriteLine("Line {0}: wrong format", i); 
                }
                ++i;
            }
            return result;
        }

        public void Serialize(in string filePath, in List<LibraryItem> items)
        {
            List<string> data = new();
            foreach(LibraryItem item in items)
            {
                IItemSerializer serializer;
                _converters.TryGetValue(item.GetTypeName(), out serializer);
                data.Add(serializer.TextSerialize(item));
            }
            try
            {
                File.WriteAllLines(filePath, data);
            }
            catch
            {
                Console.WriteLine("File error");
            }
        }
    }
}
