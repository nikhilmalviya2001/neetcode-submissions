public class Solution {

    public string Encode(IList<string> strs) {
        var strbldr = new StringBuilder();

        foreach(var str in strs)
            strbldr.Append(str.Length).Append('#').Append(str);

        return strbldr.ToString();
    }

    public List<string> Decode(string s) {
        var result = new List<string>();

        for(int i = 0; i < s.Length; i++)
        {
            int delimiterIndex = s.IndexOf('#', i);
            int length = int.Parse(s.AsSpan(i, delimiterIndex - i));
            result.Add(s.Substring(delimiterIndex+1, length));
            i = delimiterIndex + length;
        }

        return result;
   }
}
