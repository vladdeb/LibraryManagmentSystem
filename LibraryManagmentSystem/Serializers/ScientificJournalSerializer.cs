using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Serializers
{
    internal class ScientificJournalSerializer : MagazineSerializer
    {
        public override string TypeName => "Scientific Journal";
        public override string TextSerialize(LibraryItem item)
        {
            ScientificJournal magazine = (ScientificJournal)item;
            return $"{base.TextSerialize(item)}|{magazine.Field}|{magazine.ImpactFactor}";
        }
    }
}
