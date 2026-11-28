public class Solution {

    public string Encode(IList<string> strs) {
        var strbr = new StringBuilder();

        foreach(var str in strs)
        {
            strbr.Append(str.Length).Append('#').Append(str);
        }

        return strbr.ToString();
    }

    public List<string> Decode(string s) {
        var lstStr = new List<string>();

        for(int i = 0; i < s.Length; i++)
        {
            int delimiterIdx = s.IndexOf('#', i);
            int len = int.Parse(s.AsSpan(i, delimiterIdx - i));
            lstStr.Add(s.Substring(delimiterIdx + 1, len));
            i = delimiterIdx + len;
        }

        return lstStr;
   }
}
