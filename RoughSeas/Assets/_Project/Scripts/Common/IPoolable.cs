namespace RoughSeas.Common
{
    /// <summary>
    /// An object that is reused instead of destroyed.
    /// </summary>
    public interface IPoolable
    {
        void OnTakenFromPool();
        void OnReturnedToPool();
    }
}
