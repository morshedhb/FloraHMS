using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using FloraBank.Core;

namespace FBUtility
{
    public static class FloraEnDe
    {
        //private static string salt = "FlOrASySKeY";
        //public static string Encrypt(string stringValue)
        //{
        //    try
        //    {
        //        byte[] keyArray;
        //        byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(stringValue);

        //        MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
        //        keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(salt));
        //        hashmd5.Clear();

        //        TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
        //        tdes.Key = keyArray;
        //        tdes.Mode = CipherMode.ECB;
        //        tdes.Padding = PaddingMode.PKCS7;

        //        ICryptoTransform cTransform = tdes.CreateEncryptor();
        //        byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
        //        tdes.Clear();

        //        return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        //public static string Decrypt(string stringValue)
        //{
        //    try
        //    {
        //        byte[] keyArray;
        //        byte[] toEncryptArray = Convert.FromBase64String(stringValue);
        //        MD5CryptoServiceProvider objMD5 = new MD5CryptoServiceProvider();
        //        keyArray = objMD5.ComputeHash(UTF8Encoding.UTF8.GetBytes(salt));
        //        objMD5.Clear();

        //        TripleDESCryptoServiceProvider objTriple = new TripleDESCryptoServiceProvider();
        //        objTriple.Key = keyArray;
        //        objTriple.Mode = CipherMode.ECB;
        //        objTriple.Padding = PaddingMode.PKCS7;

        //        ICryptoTransform objTransform = objTriple.CreateDecryptor();
        //        byte[] resultArray = objTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
        //        objTriple.Clear();

        //        return UTF8Encoding.UTF8.GetString(resultArray);
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        //public static bool isEncrypted(string value)
        //{
        //    bool rv = true;
        //    try
        //    {
        //        string a = Decrypt(value);
        //    }
        //    catch (Exception ex)
        //    {
        //        rv = false;
        //    }

        //    return rv;
        //}


        //public static string Encrypt(string password)
        //{
        //    try
        //    {
        //        password = "Secret" + password;
        //        DESCryptoServiceProvider provider = new DESCryptoServiceProvider
        //        {
        //            Key = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e },
        //            IV = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e }
        //        };
        //        MemoryStream stream = new MemoryStream();
        //        CryptoStream stream2 = new CryptoStream(stream, provider.CreateEncryptor(), CryptoStreamMode.Write);
        //        StreamWriter writer = new StreamWriter(stream2);
        //        writer.WriteLine(password);
        //        writer.Close();
        //        stream2.Close();
        //        byte[] values = stream.ToArray();
        //        stream.Close();
        //        return MakeReadable(values);
        //    }
        //    catch (Exception)
        //    {
        //        return password;
        //    }
        //}

        public static string Encrypt(string password)
        {
            try
            {
                password = "Secret" + password;
                DESCryptoServiceProvider cryptoServiceProvider1 = new DESCryptoServiceProvider();
                cryptoServiceProvider1.Key = new byte[8]
        {
          (byte) 203,
          (byte) 139,
          (byte) 248,
          (byte) 99,
          (byte) 17,
          (byte) 143,
          (byte) 101,
          (byte) 94
        };
                cryptoServiceProvider1.IV = new byte[8]
        {
          (byte) 203,
          (byte) 139,
          (byte) 248,
          (byte) 99,
          (byte) 17,
          (byte) 143,
          (byte) 101,
          (byte) 94
        };
                DESCryptoServiceProvider cryptoServiceProvider2 = cryptoServiceProvider1;
                MemoryStream memoryStream = new MemoryStream();
                CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, cryptoServiceProvider2.CreateEncryptor(), CryptoStreamMode.Write);
                StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream);
                streamWriter.WriteLine(password);
                streamWriter.Close();
                cryptoStream.Close();
                byte[] values = memoryStream.ToArray();
                memoryStream.Close();
                return MakeReadable(values);
            }
            catch (Exception ex)
            {
                return password;
            }
        }

        public static string ToEncrypt(this string password)
        {
            return password.DoEncrypt();
            //below code is perfectly working but commentd to centralized code
            //try
            //{
            //    password = "Secret" + password;
            //    DESCryptoServiceProvider provider = new DESCryptoServiceProvider
            //    {
            //        Key = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e },
            //        IV = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e }
            //    };
            //    MemoryStream stream = new MemoryStream();
            //    CryptoStream stream2 = new CryptoStream(stream, provider.CreateEncryptor(), CryptoStreamMode.Write);
            //    StreamWriter writer = new StreamWriter(stream2);
            //    writer.WriteLine(password);
            //    writer.Close();
            //    stream2.Close();
            //    byte[] values = stream.ToArray();
            //    stream.Close();



            //    //FloraBank.Core.Utility.FbEncryption fbEncryptionUtility = new FloraBank.Core.Utility.FbEncryption("cbc");
            //    //var a = fbEncryptionUtility.Decrypt()



            //    return MakeReadable(values);

            //}
            //catch (Exception)
            //{
            //    return password;
            //}
        }

        public static string Decrypt(string cipher)
        {
            string str;
            try
            {
                byte[] buffer = MakeReadable(cipher);
                if (buffer.Length < 2)
                {
                    return cipher;
                }
                DESCryptoServiceProvider provider = new DESCryptoServiceProvider
                {
                    Key = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e },
                    IV = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e }
                };
                MemoryStream stream = new MemoryStream(buffer);
                CryptoStream stream2 = new CryptoStream(stream, provider.CreateDecryptor(), CryptoStreamMode.Read);
                StreamReader reader = new StreamReader(stream2);
                str = reader.ReadLine();
                reader.Close();
                stream2.Close();
                stream.Close();
            }
            catch (Exception)
            {
                str = cipher;
            }
            return str;
        }

        public static string ToDecrypt(this string cipher)
        {
            return cipher.DoDecrypt();

            //below code is perfectly working but commentd to centralized code
            //string str;
            //try
            //{
            //    byte[] buffer = MakeReadable(cipher);
            //    if (buffer.Length < 2)
            //    {
            //        return cipher;
            //    }
            //    DESCryptoServiceProvider provider = new DESCryptoServiceProvider
            //    {
            //        Key = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e },
            //        IV = new byte[] { 0xcb, 0x8b, 0xf8, 0x63, 0x11, 0x8f, 0x65, 0x5e }
            //    };
            //    MemoryStream stream = new MemoryStream(buffer);
            //    CryptoStream stream2 = new CryptoStream(stream, provider.CreateDecryptor(), CryptoStreamMode.Read);
            //    StreamReader reader = new StreamReader(stream2);
            //    str = reader.ReadLine();
            //    reader.Close();
            //    stream2.Close();
            //    stream.Close();
            //}
            //catch (Exception)
            //{
            //    str = cipher;
            //}
            //return str;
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
                if (flag)
                {
                    str = ((int)num2) + ",";
                    flag = false;
                }
                else
                {
                    int num3 = num - num2;
                    str = str + num3 + ",";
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

        public static string DesktopDecrypt(string cipher)
        {
            string seed = string.Empty;
            try
            {
                byte[] bytes = Encoding.Convert(Encoding.Unicode, Encoding.Default, Encoding.Unicode.GetBytes(cipher));
                for (int i = 0; i < bytes.Length; i++)
                {
                    int num2 = Convert.ToInt32(bytes[i]);
                    if (num2 > 80)
                    {
                        bytes[i] = Convert.ToByte((int)(num2 - 80));
                    }
                }
                return Encoding.Default.GetChars(bytes).Aggregate<char, string>(seed, (current, loopChar) => (current + loopChar.ToString()));
            }
            catch (Exception)
            {
                return cipher;
            }
        }

        public static string DesktopEncrypt(string password)
        {
            string seed = string.Empty;
            try
            {
                password = "Encrypted" + password;
                byte[] bytes = Encoding.Default.GetBytes(password);
                for (int i = 0; i < bytes.Length; i++)
                {
                    int num2 = Convert.ToInt32(bytes[i]) + 80;
                    if (num2 < 0x100)
                    {
                        bytes[i] = Convert.ToByte(num2);
                    }
                }
                bytes = Encoding.Convert(Encoding.Default, Encoding.Unicode, bytes);
                return Encoding.Unicode.GetChars(bytes).Aggregate<char, string>(seed, (current, loopChar) => (current + loopChar.ToString()));
            }
            catch (Exception)
            {
                return password;
            }
        }


        //Working methods
        public static string DoEncrypt(this string pass)
        {
            string rv = "";
            rv = SystemSecurity.Encrypt(pass);

            /*
            string EncryptionMethod = "EncryptionMethod".getSettingsValue();
            
            if (EncryptionMethod.isNullOrEmpty())
            {
                rv = SystemSecurity.Encrypt(pass);
            }
            else if (EncryptionMethod == "OLD")
            {
                rv = SystemSecurity.Encrypt(pass);
            }
            else if (EncryptionMethod == "NEW")
            {
                //rv = doEncrypt_New(pass);
                FloraBank.Core.Utility.FbEncryption fbEncryptionUtility = new FloraBank.Core.Utility.FbEncryption("cbc");
                rv = fbEncryptionUtility.Encrypt(pass);
            }
            else
            {
                rv = SystemSecurity.Encrypt(pass);
            }
            */
            return rv;
        }
        public static string DoEncrypt_Log(this string pass)
        {
            string rv = "";
            if (!string.IsNullOrEmpty(pass))
            {
                rv = SystemSecurity.Encrypt(pass.Replace("\r\n", ""));
            }

            return rv;
        }

        //Working methods
        public static string DoDecrypt(this string value)
        {
            return SystemSecurity.Decrypt(value);
        }



        private static string doEncrypt_New(string value)
        {
            string rv = "";

            //string sql = $@"SELECT IV,Salt,PasswordHashKey FROM dbo.User_Login_Key WHERE UserId={userid}";



            return rv;
        }





    }
}
