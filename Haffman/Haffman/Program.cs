using System.Data;
using System.Text;

namespace Haffman
{
    public class Node
    {
        public char letter = default;
        public int occurances;
        public Node left;
        public Node right;

        public Node(int times = 0, char let = default, Node left = null, Node right = null)
        {
            letter = let;
            occurances = times;
            this.left = left;
            this.right = right;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();

            int count = input.Length;
            char[] chars = input.ToCharArray();

            SortedDictionary<char, int> occurances = chars.Aggregate(new SortedDictionary<char, int>(), (dict, ch) =>
            {
                if (dict.ContainsKey(ch))
                {
                    dict[ch]++;
                }
                else
                {
                    dict.Add(ch, 1);
                }
                return dict;
            });

            var descList = occurances.OrderBy(k => k.Value).ToList();

            //************************************************
            // Perform construction of Haffman tree

            List<Node> nodes = new List<Node>();

            foreach (var kvp in descList)
            {
                nodes.Add(new Node(kvp.Value, kvp.Key));
            }

            while (nodes.Count > 1)
            {
                Node left = nodes[0];
                Node right = nodes[1];

                Node parent = new Node(left.occurances + right.occurances, default(char), left, right);

                nodes.Remove(left);
                nodes.Remove(right);

                nodes.Add(parent);

                nodes = nodes.OrderBy(n => n.occurances).ToList();
            }

            Node root = nodes[0];
            Dictionary<char, string> codeMap = new Dictionary<char, string>();

            PassTheTree(root, "", codeMap);

            foreach (var kvp in codeMap)
            {
                Console.WriteLine($"Key : {kvp.Key} : Code : {kvp.Value}");
            }

            //*****************************
            //Encode
            Console.WriteLine("************************************************************");

            string encodedMessage = String.Concat(input.Select(c => codeMap[c]));

            Console.WriteLine(encodedMessage);

            Console.WriteLine("************************************************************");

            Console.WriteLine($"Original msg size in ASCII: {input.Length * 8 / 8} bytes");
            Console.WriteLine($"Max msg size in UTF-8: {input.Length * 32 / 8} bytes");
            Console.WriteLine($"Encoded size: {encodedMessage.Length / 8} bytes*");


            //*****************************
            //Decode
            Console.WriteLine("************************************************************");

            string decoded = Decode(encodedMessage, root);
            Console.WriteLine(decoded);

            if(String.Compare(input, decoded) == 0)
            {
                Console.WriteLine("");
                Console.WriteLine("Strings are the same");
            }
        }

        static public void PassTheTree(Node node, string currentCode, Dictionary<char, string> codeMap)
        {
            if (node == null) return;

            Console.WriteLine($"Node: {node.letter} : Occurs: {node.occurances}");

            if (node.left == null && node.right == null)
            {
                if (node.letter != default(char))
                {
                    codeMap.Add(node.letter, currentCode);
                    return;
                }
            }

            PassTheTree(node.left, currentCode + "0", codeMap);
            PassTheTree(node.right, currentCode + "1", codeMap);
        }

        static public string Decode(string msg, Node root)
        {
            StringBuilder decodedMsg = new StringBuilder();
            Node current = root;

            foreach (char bit in msg)
            {
                if (bit == '0')
                {
                    current = current.left;
                }
                else if (bit == '1')
                {
                    current = current.right;
                }

                if (current.left == null && current.right == null)
                {
                    decodedMsg.Append(current.letter);
                    current = root;
                }
            }

            return decodedMsg.ToString();
        }
    }

}
