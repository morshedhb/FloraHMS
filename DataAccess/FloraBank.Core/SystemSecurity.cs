using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace FloraBank.Core
{
    public class SystemSecurity : BaseClass
    {
        public static string Decrypt(string cipher)
        {
            string str;
            try
            {
                byte[] buffer = MakeReadable(cipher);
                if (buffer.Length >= 2)
                {
                    DESCryptoServiceProvider provider2 = new DESCryptoServiceProvider();
                    provider2.Key = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e };
                    provider2.IV = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e };
                    MemoryStream stream = new MemoryStream(buffer);
                    CryptoStream stream2 = new CryptoStream(stream, provider2.CreateDecryptor(), CryptoStreamMode.Read);
                    StreamReader reader = new StreamReader(stream2);
                    str = reader.ReadLine();
                    reader.Close();
                    stream2.Close();
                    stream.Close();
                }
                else
                {
                    return cipher;
                }
            }
            catch (Exception)
            {
                str = cipher;
            }
            return str;
        }

        public static string DecryptValue(string cipher) => 
            Decrypt(cipher).Substring(6);

        public static string DesktopDecrypt(string cipher)
        {
            string seed = string.Empty;
            try
            {
                byte[] bytes = Encoding.Convert(Encoding.Unicode, Encoding.Default, Encoding.Unicode.GetBytes(cipher));
                int index = 0;
                while (true)
                {
                    if (index >= bytes.Length)
                    {
                        seed = Encoding.Default.GetChars(bytes).Aggregate<char, string>(seed, (current, loopChar) => current + loopChar.ToString());
                        break;
                    }
                    int num2 = Convert.ToInt32(bytes[index]);
                    if (num2 > 80)
                    {
                        bytes[index] = Convert.ToByte((int) (num2 - 80));
                    }
                    index++;
                }
            }
            catch (Exception)
            {
                seed = cipher;
            }
            return seed;
        }

        public static string DesktopEncrypt(string password)
        {
            string seed = string.Empty;
            try
            {
                password = "Encrypted" + password;
                byte[] bytes = Encoding.Default.GetBytes(password);
                int index = 0;
                while (true)
                {
                    if (index >= bytes.Length)
                    {
                        bytes = Encoding.Convert(Encoding.Default, Encoding.Unicode, bytes);
                        seed = Encoding.Unicode.GetChars(bytes).Aggregate<char, string>(seed, (current, loopChar) => current + loopChar.ToString());
                        break;
                    }
                    int num2 = Convert.ToInt32(bytes[index]) + 80;
                    if (num2 < 0x100)
                    {
                        bytes[index] = Convert.ToByte(num2);
                    }
                    index++;
                }
            }
            catch (Exception)
            {
                seed = password;
            }
            return seed;
        }

        public static string Encrypt(string password)
        {
            try
            {
                password = "Secret" + password;
                DESCryptoServiceProvider provider2 = new DESCryptoServiceProvider();
                provider2.Key = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e };
                provider2.IV = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e };
                MemoryStream stream = new MemoryStream();
                CryptoStream stream2 = new CryptoStream(stream, provider2.CreateEncryptor(), CryptoStreamMode.Write);
                StreamWriter writer = new StreamWriter(stream2);
                writer.WriteLine(password);
                writer.Close();
                stream2.Close();
                byte[] values = stream.ToArray();
                stream.Close();
                return MakeReadable(values);
            }
            catch (Exception)
            {
                return password;
            }
        }

        public static bool IsDesktopEncrypted(string cipher)
        {
            bool flag = false;
            try
            {
                string str = DesktopDecrypt(cipher);
                if ((str.Length >= 9) && (str.Substring(0, 9) == "Encrypted"))
                {
                    flag = true;
                }
            }
            catch (Exception)
            {
                return false;
            }
            return flag;
        }

        public static bool IsDesktopPasswordEqual(string password, string cipher)
        {
            bool flag = false;
            try
            {
                if (DesktopEncrypt(password) == cipher)
                {
                    flag = true;
                }
            }
            catch (Exception)
            {
                return false;
            }
            return flag;
        }

        public static bool IsEncrypted(string cipher)
        {
            bool flag = false;
            try
            {
                string str = Decrypt(cipher);
                if ((str.Length >= 6) && (str.Substring(0, 6) == "Secret"))
                {
                    flag = true;
                }
            }
            catch (Exception)
            {
                return false;
            }
            return flag;
        }

        public static bool IsPasswordEqual(string password, string cipher)
        {
            bool flag = false;
            try
            {
                if (Encrypt(password) == cipher)
                {
                    flag = true;
                }
            }
            catch (Exception)
            {
                return false;
            }
            return flag;
        }

        public static string MakeReadable(byte[] values)
        {
            if (values == null)
            {
                throw new ArgumentNullException("values");
            }
            string str = string.Empty;
            bool flag = true;
            int num = 0;
            foreach (short num2 in values.Select<byte, short>(new Func<byte, short>(Convert.ToInt16)))
            {
                if (!flag)
                {
                    str = str + (num - num2) + ",";
                }
                else
                {
                    str = ((int) num2) + ",";
                    flag = false;
                }
                num = num2;
            }
            if (str.Length > 1)
            {
                str = str.Substring(0, str.Length - 1);
            }
            return str;
        }

        public static byte[] MakeReadable(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }
            string[] strArray = value.Split(new char[] { ',' });
            byte[] buffer = new byte[strArray.Length];
            bool flag = true;
            int num = 0;
            int index = 0;
            foreach (string str in strArray)
            {
                int num3;
                if (!int.TryParse(str, out num3))
                {
                    num3 = 0;
                }
                int num4 = num3;
                if (flag)
                {
                    buffer[index] = Convert.ToByte(num3);
                    flag = false;
                }
                else
                {
                    num4 = num - num3;
                    buffer[index] = Convert.ToByte(num4);
                }
                num = num4;
                index++;
            }
            return buffer;
        }
    }
}

