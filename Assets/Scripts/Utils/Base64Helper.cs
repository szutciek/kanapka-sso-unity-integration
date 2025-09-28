using System;
using System.Text;
using UnityEngine;

public static class Base64Helper
{
    public static string FromBase64(string b64)
    {
        if (string.IsNullOrEmpty(b64))
            return string.Empty;

        try
        {
            int mod4 = b64.Length % 4;
            if (mod4 > 0)
            {
                b64 += new string('=', 4 - mod4);
            }

            byte[] data = Convert.FromBase64String(b64);
            return Encoding.UTF8.GetString(data);
        }
        catch (FormatException ex)
        {
            Debug.LogError("Invalid Base64 string: " + ex.Message);
            return string.Empty;
        }
    }
}
