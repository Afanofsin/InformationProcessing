using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace BloomFilter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            int filterSize = 31;
            List<string> words = new List<string>()
            {
                "Salamander@gmail.com",
                "Gecko@gmail.com",
                "larryGoyl@gmail.com",
                "ferdinandAlonso9@gmail.com",
                "dream@gmail.com",
                "follower39@gmail.com",
                "jazzyvibez45@gmail.com",
                "LyraleiTheRunner@gmail.com"
            };

            BloomFilter bloomFilter = new BloomFilter(filterSize);
            foreach (string word in words)
            {
                bloomFilter.Insert(word);
            }

            List<bool> results = new List<bool>();
            List<string> lookUpTable = new List<string>()
            {
                "dream@gmail.com",            // True
                "dre2am@gmail.com",           // False
                "LyraleiTheRunner@gmail.com", // True
                "salamander@gmail.com"   // False
            };

            foreach (var word in lookUpTable)
            {
                results.Add(bloomFilter.Lookup(word));
            }
            results.Add(bloomFilter.Lookup(input));

            for (int i = 0; i < results.Count; i++)
            {
                Console.WriteLine($"{i+1}). Result : {results[i]}");
            }

        }
    }

    class BloomFilter
    {
        private BitArray bitArray;
        private int size;

        private readonly Func<byte[], int>[] hashFunctions;

        public BloomFilter(int size)
        {
            this.size = size;
            bitArray = new BitArray(size);

            hashFunctions = new Func<byte[], int>[]
            {
                data => GetMd5Hash(data),
                data => GetSha1Hash(data),
                data => GetSha256Hash(data)
            };
        }

        public void Insert(string item)
        {
            byte[] itemData = Encoding.UTF8.GetBytes(item);

            Console.Write($"{item} : writing bits: ");

            foreach (var func in hashFunctions)
            {
                int hash = func(itemData);
                bitArray[hash % size] = true;
                Console.Write($"{hash % size} ");
            }
            Console.Write("\n");
        }

        public bool Lookup(string item)
        {
            byte[] itemData = Encoding.UTF8.GetBytes(item);

            Console.Write($"{item} : looking up bits: ");
            foreach (var func in hashFunctions)
            {
                int hash = func(itemData);
                Console.Write($"{hash % size} ");
                if (bitArray[hash % size] == false)
                {
                    Console.Write("\n");
                    Console.WriteLine($"{item} : not in filter");
                    return false;
                }
            }
            Console.Write("\n");

            return true;
        }

        private int GetMd5Hash(byte[] data)
        {
            using (var md5 = MD5.Create())
            {
                var hash = md5.ComputeHash(data);
                return Math.Abs(BitConverter.ToInt32(hash, 0));
            }
        }

        private int GetSha1Hash(byte[] data)
        {
            using (var sha1 = SHA1.Create())
            {
                var hash = sha1.ComputeHash(data);
                return Math.Abs(BitConverter.ToInt32(hash, 4));
            }
        }

        private int GetSha256Hash(byte[] data)
        {
            using (var sha256  = SHA256.Create())
            {
                var hash = sha256.ComputeHash(data);
                return Math.Abs(BitConverter.ToInt32(hash, 8));
            }
        }
    }
}
