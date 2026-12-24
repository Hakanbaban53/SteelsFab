using System.Collections;
using System.ComponentModel;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class NoneSortingPropertyDescriptorCollection(PropertyDescriptor[] propertyDescriptor0) : PropertyDescriptorCollection(propertyDescriptor0)
    {
        public override PropertyDescriptorCollection Sort()
        {
            return this;
        }

        public override PropertyDescriptorCollection Sort(string[]? names)
        {
            return this;
        }

        public override PropertyDescriptorCollection Sort(string[]? names, IComparer? comparer)
        {
            return this;
        }

        public override PropertyDescriptorCollection Sort(IComparer? comparer)
        {
            return this;
        }
    }
}
