using LibraryManagmentSystem.MenuActions;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Serializers
{
    internal class AudioBookSerializer : BookSerializer
    {
        public override string TypeName => "Audio Book";
        public AudioBookSerializer() { }
        public override string TextSerialize(LibraryItem item)
        {
            AudioBook audioBook = (AudioBook)item;
            return $"{base.TextSerialize(audioBook)}|{audioBook.Duration}|{audioBook.Narrator}";
        }
    }
}
