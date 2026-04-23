namespace DesignPatterns.Singleton
{
    public class Singleton
    {
        // 3. mark instance as volatile to ensure a partially initialized instance isn't handed to a concurrent thread
        private static volatile Singleton instance;
        private static readonly object _lock = new();
        private Singleton() { }

        public static Singleton GetInstance()
        {
            // 2. retrieve the value of instance and store in local memory
            Singleton result = instance;
            // 4. Check if the singleton is already set
            if (result == null)
            {
                // 1. lock the creation of the singleton behind a thread safe lock
                // 5. both thread a and b arrive at this point, thread b then acquires the lock
                lock (_lock)
                {
                    result = instance;
                    // 6. thread b checks if the singleton has been set
                    if (result == null)
                    {
                        instance = result = new Singleton();
                    }
                }
            }

            return result;
        }
    }
}
