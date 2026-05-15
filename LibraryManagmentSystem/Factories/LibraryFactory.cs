using System;
using System.Collections.Generic;
using System.Text;
using LibraryManagmentSystem.Exceptions;

namespace LibraryManagmentSystem.Factories
{
    internal class LibraryFactory
    {
        private Dictionary<int, ILibraryCreator> _creators = new();
        private Dictionary<string, int> _creatorIndex = new();

        public void RegisterCreator(int key, ILibraryCreator creator)
        {
            _creators[key] = creator;
            _creatorIndex[creator.TypeName] = key;
        }

        public LibraryItem CreateItem(int key, int id)
        {
            if (_creators.TryGetValue(key, out var creator))
            {
                return creator.Create(id);
            }
            throw new FactoryNotFoundException(String.Format("Type {0} not found", key));
        }

        public LibraryItem CreateItem(string type, string[] data)
        {
            if(_creatorIndex.TryGetValue(type, out var index))
            {
                if (_creators.TryGetValue(index, out var creator))
                {
                    return creator.Create(data);
                }
                throw new FactoryNotFoundException(String.Format("Type {0} not found", type));
            }
            else
            {
                throw new FactoryNotFoundException();
            }
        }

        public IEnumerable<(int Key, string Name)> GetAvailableTypes()
        {
            foreach (var item in _creators)
                yield return (item.Key, item.Value.TypeName);
        }
    }
}
