namespace DXFLibrary
{
    public struct Data(int int0, object object0)
    {
        public int code = int0;

        public object data = object0;

        public override bool Equals(object obj)
        {
            throw new System.NotImplementedException();
        }

        public override int GetHashCode()
        {
            throw new System.NotImplementedException();
        }

        public static bool operator ==(Data left, Data right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Data left, Data right)
        {
            return !(left == right);
        }
    }
}
