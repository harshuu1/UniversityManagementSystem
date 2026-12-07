using System.Security.Cryptography;
using Entities.Models.PasswordPolicy;

namespace Services
{
    // Interface 
    public interface IPasswordService
    {
        //string Generate();
        string Generate(PasswordPolicyModel policy);
    }


    public class PasswordService : IPasswordService
    {
        private const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Lower = "abcdefghijklmnopqrstuvwxyz";
        private const string Digits = "0123456789";
        private const string Special = "!@#$%^&*()_-{}:?";

        public string Generate(PasswordPolicyModel policy)
        {
            if (policy == null)
                throw new ArgumentNullException(nameof(policy));

            int min = policy.MinLength;
            int max = policy.MaxLength ?? policy.MinLength;

            int length = RandomNumberGenerator.GetInt32(min, max + 1);

            var chars = new List<char>();
            var allowed = "";

            if (policy.UpperCase)
            {
                chars.Add(Pick(Upper));
                allowed += Upper;
            }

            if (policy.LowerCase)
            {
                chars.Add(Pick(Lower));
                allowed += Lower;
            }

            if (policy.Number)
            {
                chars.Add(Pick(Digits));
                allowed += Digits;
            }

            if (policy.SpecialChar)
            {
                chars.Add(Pick(Special));
                allowed += Special;
            }

            if (string.IsNullOrEmpty(allowed))
                throw new InvalidOperationException("Password policy allows no characters.");

            while (chars.Count < length)
            {
                chars.Add(Pick(allowed));
            }

            Shuffle(chars);
            return new string(chars.ToArray());
        }

        private static char Pick(string source) =>
            source[RandomNumberGenerator.GetInt32(source.Length)];

        private static void Shuffle(List<char> chars)
        {
            for (int i = chars.Count - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }
        }
    }
}
