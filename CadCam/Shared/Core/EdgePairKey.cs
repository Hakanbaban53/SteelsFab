internal class EdgePairKey
{
    public string Key { get; private set; }

    public string ReverseKey { get; private set; }

    public bool HasReverse { get; private set; }

    public EdgePairKey(string key)
    {
        Key = ReverseKey = key;
        HasReverse = false;
    }

    public EdgePairKey(string key, string reverseKey)
    {
        Key = key;
        ReverseKey = reverseKey;
        HasReverse = true;
    }
}
