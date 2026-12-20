using System.Collections;
using System.ComponentModel;

namespace SteelsCAM.CadCam
{
    public class NoneSortingPropertyDescriptorCollection(PropertyDescriptor[] propertyDescriptor_0) : PropertyDescriptorCollection(propertyDescriptor_0)
    {
        public override PropertyDescriptorCollection Sort()
        {
            return this;
        }

        public override PropertyDescriptorCollection Sort(string[] names)
        {
            return this;
        }

        public override PropertyDescriptorCollection Sort(string[] names, IComparer comparer)
        {
            return this;
        }

        public override PropertyDescriptorCollection Sort(IComparer comparer)
        {
            return this;
        }
    }
}
