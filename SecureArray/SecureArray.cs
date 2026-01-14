namespace Array;

public class SecureArray : IArray
{
    // FOR TESTING ONLY
    public int NumberOfSecrets = 6;

    public byte GetProbe(int index)
    {
        return probe[index];
    }

    public byte GetSecret(int index)
    {
        return secret[index];
    }

    private byte[] probe = new byte[256 * 4096];
    private byte[] secret = new byte[] { 42, 7, 19, 88, 123, 200 };
    private int secretLength;

    public SecureArray()
    {
        NumberOfSecrets = secret.Length;
        secretLength = secret.Length;

        for (int i = 0; i < probe.Length; i++)
            probe[i] = 1;
    }

    public void Access(int index)
    {
        // Create a Clone of the Index to manipulate without issues
        var indexClone = index;

        //          Bounds-Check Hardening
        // If the Index Clone is Out of the Lower Bound...
        if (indexClone < 0)
        {
            //...Reset it to within Bounds
            indexClone = 0;
        }
        // If the Index Clone is Out of the Lower Bound...
        if (indexClone >= secret.Length)
        {
            //...Reset it to within Bounds
            indexClone = 0;
        }
        // Get the Secret which will be within Bounds
        var secretValue = secret[indexClone];

        //          Constant-Time Access Pattern
        // Access ALL possible Values so that they all are stored in the Cache.
        // This makes it harder to find the Secret Value based on Speed
        for (var i = 0; i < 256; i++)
        {
            //          Data Masking
            // This line of code is equal to:
            // if (i == secretValue) mask = 1;
            // else mask = 0;
            // However the code below does Not Create any Branches, so the CPU does Not Speculate and Leak Data.
            var mask = ((i ^ secretValue) - 1) >> 31;

            // Access ALL Values but Only Increment the Secret by 1
            probe[i * 4096] += (byte)(mask != 0 ? 1 : 0);
        }
    }
}