# =============== Memo C# ==============



#### **===== Lecture des inputs ======**

###### **// Lire une ligne**

###### *string line = Console.ReadLine();*

###### 

###### **// Lire plusieurs entiers séparés par des espaces**

###### *string\[] inputs = Console.ReadLine().Split(' ');*

###### *int a = int.Parse(inputs\[0]);*

###### *int b = int.Parse(inputs\[1]);*

###### 

###### **// Lire N lignes**

###### *int n = int.Parse(Console.ReadLine());*

###### *for (int i = 0; i < n; i++)*

###### *{*

###### *string s = Console.ReadLine();*

###### *// traiter la ligne*

###### *}*





#### **===== Sorties ======**

###### *Console.WriteLine("Hello World");  // sortie simple*

###### *Console.WriteLine($"{a} {b}");     // interpolation de variables*





#### **===== Boucles ======**

###### *// For classique*

###### *for (int i = 0; i < arr.Length; i++)*

###### *{*

###### *Console.WriteLine(arr\[i]);*

###### *}*

###### 

###### *// Foreach*

###### *foreach (var item in arr)*

###### *{*

###### *Console.WriteLine(item);*

###### *}*







#### **===== Collections Utiles ======**

###### *// Liste*

###### *List<int> numbers = new List<int>();*

###### *numbers.Add(5);*

###### *numbers.Sort();*

###### 

###### *// Dictionnaire*

###### *Dictionary<string, int> dict = new Dictionary<string, int>();*

###### *dict\["apple"] = 3;*

###### *if (dict.ContainsKey("apple")) Console.WriteLine(dict\["apple"]);*

###### 

###### *// HashSet (pour éviter les doublons)*

###### *HashSet<int> set = new HashSet<int>();*

###### *set.Add(1);*

###### *set.Add(1); // ignoré*





#### **===== LINQ (rapide et puissant) ======**

###### *using System.Linq;*

###### 

###### *var numbers = new List<int> { 1, 2, 3, 4, 5 };*

###### 

###### *var even = numbers.Where(x => x % 2 == 0);      // 2, 4*

###### *var squared = numbers.Select(x => x \* x);       // 1, 4, 9, 16, 25*

###### *int sum = numbers.Sum();                        // 15*

###### *int max = numbers.Max();                        // 5*

###### *bool anyEven = numbers.Any(x => x % 2 == 0);    // true*

###### *var grouped = numbers.GroupBy(x => x % 2);      // pairs vs impairs*





#### **===== String manipulation ======**

###### *string text = "Hello World";*

###### 

###### *// Split*

###### *string\[] parts = text.Split(' ');*

###### 

###### *// Join*

###### *string joined = string.Join("-", parts);  // "Hello-World"*

###### 

###### *// Substring*

###### *string sub = text.Substring(0, 5);  // "Hello"*

###### 

###### *// StringBuilder (pour beaucoup de concaténations)*

###### *using System.Text;*

###### *StringBuilder sb = new StringBuilder();*

###### *sb.Append("Hello");*

###### *sb.Append(" World");*

###### *Console.WriteLine(sb.ToString());*





#### **===== Tri personnalisé ======**

###### *var arr = new List<int> { 5, 2, 8, 1 };*

###### *arr.Sort(); // croissant*

###### *arr.Sort((x, y) => y.CompareTo(x)); // decroissant*







#### **===== Math utile ======**

###### *Math.Abs(-5);   // 5*

###### *Math.Max(3, 7); // 7*

###### *Math.Min(3, 7); // 3*

###### *Math.Pow(2, 3); // 8*

###### *Math.Sqrt(9);   // 3*

