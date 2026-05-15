using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Serializers
{
    internal class EBookSerializer : BookSerializer
    {
        public override string TypeName => "EBook";
        public EBookSerializer() { }
        public override string TextSerialize(LibraryItem item)
        {
            EBook eBook = (EBook)item;
            return $"{base.TextSerialize(eBook)}|{eBook.Format}|{eBook.Size}";
        }
    }
}
