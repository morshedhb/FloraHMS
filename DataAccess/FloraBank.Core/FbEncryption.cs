using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;


namespace FloraBank.Core
{
    public class FbEncryption
    {
        private class Kdf
        {
            public static byte[] Pbkdf2Sha512(string password, byte[] salt, int keyLen, int iterations)
            {
                using HMACSHA512 hMACSHA = new HMACSHA512(Encoding.UTF8.GetBytes(password));
                byte[] array = new byte[keyLen];
                int num = hMACSHA.HashSize / 8;
                for (int i = 0; i < keyLen; i += num)
                {
                    byte[] bytes = BitConverter.GetBytes(i / num + 1);
                    byte[] array2 = new byte[salt.Length + 4];
                    Array.Reverse((Array)bytes);
                    Array.Copy(salt, array2, salt.Length);
                    Array.Copy(bytes, 0, array2, salt.Length, 4);
                    byte[] array3 = hMACSHA.ComputeHash(array2);
                    byte[] array4 = array3;
                    for (int j = 1; j < iterations; j++)
                    {
                        array3 = hMACSHA.ComputeHash(array3);
                        for (int k = 0; k < array4.Length; k++)
                        {
                            array4[k] ^= array3[k];
                        }
                    }

                    if (i + num > keyLen)
                    {
                        num -= i + num - keyLen;
                    }

                    Array.Copy(array4, 0, array, i, num);
                }

                return array;
            }

            public static byte[] HkdfSha256(byte[] key, byte[] salt, int keyLen)
            {
                byte[] array = new byte[keyLen];
                byte[] array2 = new byte[0];
                int num = 32;
                byte[] key2;
                using (HMACSHA256 hMACSHA = new HMACSHA256(salt))
                {
                    key2 = hMACSHA.ComputeHash(key);
                }

                for (int i = 0; i < keyLen; i += num)
                {
                    Array.Resize(ref array2, array2.Length + 1);
                    array2[^1] = BitConverter.GetBytes(i / num + 1)[0];
                    using (HMACSHA256 hMACSHA2 = new HMACSHA256(key2))
                    {
                        array2 = hMACSHA2.ComputeHash(array2);
                    }

                    if (i + num > keyLen)
                    {
                        num -= i + num - keyLen;
                    }

                    Array.Copy(array2, 0, array, i, num);
                }

                return array;
            }
        }

        private Dictionary<string, CipherMode> modes = new Dictionary<string, CipherMode>
        {
            {
                "CBC",
                CipherMode.CBC
            },
            {
                "CFB",
                CipherMode.CFB
            }
        };

        private int[] sizes = new int[3] { 128, 192, 256 };

        private int saltLen = 16;

        private int ivLen = 16;

        private int macLen = 32;

        private int macKeyLen = 32;

        private string mode;

        private int keyLen;

        private byte[] masterkey;

        public int keyIterations = 30000;

        public bool base64 = true;

        public FbEncryption(string mode = "CBC", int size = 128)
        {
            this.mode = mode.ToUpper();
            keyLen = size / 8;
            if (!modes.ContainsKey(this.mode))
            {
                throw new ArgumentException(mode + " is not supported!");
            }

            if (Array.IndexOf(sizes, size) == -1)
            {
                throw new ArgumentException("Invalid key size!");
            }
        }

        public string Encrypt(byte[] data)
        {
            byte[] array = new byte[16]
            {
                214, 153, 132, 80, 43, 158, 13, 97, 206, 40,
                45, 175, 140, 7, 98, 46
            };
            byte[] array2 = new byte[16]
            {
                78, 27, 118, 14, 255, 67, 215, 172, 4, 131,
                47, 34, 163, 152, 177, 182
            };
            string password = "25AE7C41-6851-4B0B-86B9-13913ADB5B1E";
            try
            {
                byte[][] array3 = Keys(array2, password);
                byte[] key = array3[0];
                byte[] key2 = array3[1];
                byte[] array4;
                using (SymmetricAlgorithm symmetricAlgorithm = Cipher(key, array))
                {
                    using ICryptoTransform cryptoTransform = symmetricAlgorithm.CreateEncryptor();
                    array4 = cryptoTransform.TransformFinalBlock(data, 0, data.Length);
                }

                byte[] array5 = new byte[saltLen + ivLen + array4.Length + macLen];
                Array.Copy(array2, 0, array5, 0, saltLen);
                Array.Copy(array, 0, array5, saltLen, ivLen);
                Array.Copy(array4, 0, array5, saltLen + ivLen, array4.Length);
                byte[] array6 = new byte[ivLen + array4.Length];
                Array.Copy(array5, saltLen, array6, 0, array6.Length);
                byte[] sourceArray = Sign(array6, key2);
                Array.Copy(sourceArray, 0, array5, array5.Length - macLen, macLen);
                if (base64)
                {
                    return Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(Convert.ToBase64String(array5)));
                }

                return Encoding.ASCII.GetString(array5);
            }
            catch (ArgumentException exception)
            {
                ErrorHandler(exception);
            }
            catch (CryptographicException exception2)
            {
                ErrorHandler(exception2);
            }

            return null;
        }

        public string Encrypt(byte[] data, byte[] iv, byte[] salt, string passwordHashKey = null)
        {
            try
            {
                byte[][] array = Keys(salt, passwordHashKey);
                byte[] key = array[0];
                byte[] key2 = array[1];
                byte[] array2;
                using (SymmetricAlgorithm symmetricAlgorithm = Cipher(key, iv))
                {
                    using ICryptoTransform cryptoTransform = symmetricAlgorithm.CreateEncryptor();
                    array2 = cryptoTransform.TransformFinalBlock(data, 0, data.Length);
                }

                byte[] array3 = new byte[saltLen + ivLen + array2.Length + macLen];
                Array.Copy(salt, 0, array3, 0, saltLen);
                Array.Copy(iv, 0, array3, saltLen, ivLen);
                Array.Copy(array2, 0, array3, saltLen + ivLen, array2.Length);
                byte[] array4 = new byte[ivLen + array2.Length];
                Array.Copy(array3, saltLen, array4, 0, array4.Length);
                byte[] sourceArray = Sign(array4, key2);
                Array.Copy(sourceArray, 0, array3, array3.Length - macLen, macLen);
                if (base64)
                {
                    return Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(Convert.ToBase64String(array3)));
                }

                return Encoding.ASCII.GetString(array3);
            }
            catch (ArgumentException exception)
            {
                ErrorHandler(exception);
            }
            catch (CryptographicException exception2)
            {
                ErrorHandler(exception2);
            }

            return null;
        }

        public string Encrypt(string data)
        {
            return Encrypt(Encoding.UTF8.GetBytes(data));
        }

        public string Encrypt(string data, byte[] iv, byte[] salt, string passwordHashKey = null)
        {
            return Encrypt(Encoding.UTF8.GetBytes(data), iv, salt, passwordHashKey);
        }

        public string Decrypt(byte[] data, string passwordHashKey = null)
        {
            try
            {
                if (base64)
                {
                    data = Convert.FromBase64String(Encoding.ASCII.GetString(data));
                }

                if (data.Length - saltLen - ivLen - macLen < 0)
                {
                    throw new ArgumentException("Invalid data size!");
                }

                byte[] array = new byte[saltLen];
                byte[] array2 = new byte[ivLen];
                byte[] array3 = new byte[data.Length - saltLen - ivLen - macLen];
                byte[] array4 = new byte[macLen];
                Array.Copy(data, 0, array, 0, saltLen);
                Array.Copy(data, saltLen, array2, 0, ivLen);
                Array.Copy(data, saltLen + ivLen, array3, 0, array3.Length);
                Array.Copy(data, saltLen + ivLen + array3.Length, array4, 0, macLen);
                byte[][] array5 = Keys(array, passwordHashKey);
                byte[] key = array5[0];
                byte[] key2 = array5[1];
                byte[] array6 = new byte[ivLen + array3.Length];
                Array.Copy(data, saltLen, array6, 0, array6.Length);
                Verify(array6, array4, key2);
                byte[] bytes;
                using (SymmetricAlgorithm symmetricAlgorithm = Cipher(key, array2))
                {
                    using ICryptoTransform cryptoTransform = symmetricAlgorithm.CreateDecryptor();
                    bytes = cryptoTransform.TransformFinalBlock(array3, 0, array3.Length);
                }

                return Encoding.UTF8.GetString(bytes);
            }
            catch (ArgumentException exception)
            {
                ErrorHandler(exception);
            }
            catch (CryptographicException exception2)
            {
                ErrorHandler(exception2);
            }
            catch (FormatException exception3)
            {
                ErrorHandler(exception3);
            }

            return null;
        }

        public string Decrypt(string data, string passwordHashKey = null)
        {
            return Decrypt(Encoding.ASCII.GetBytes(data), passwordHashKey);
        }

        public string EncryptFile(string path, string passwordHashKey = null)
        {
            byte[] array = RandomBytes(saltLen);
            byte[] array2 = RandomBytes(ivLen);
            try
            {
                byte[][] array3 = Keys(array, passwordHashKey);
                byte[] key = array3[0];
                byte[] key2 = array3[1];
                string text = path + ".enc";
                using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write))
                {
                    fileStream.Write(array, 0, saltLen);
                    fileStream.Write(array2, 0, ivLen);
                    RijndaelManaged rijndaelManaged = Cipher(key, array2);
                    ICryptoTransform cryptoTransform = rijndaelManaged.CreateEncryptor();
                    HMACSHA256 hMACSHA = new HMACSHA256(key2);
                    hMACSHA.TransformBlock(array2, 0, array2.Length, null, 0);
                    foreach (object[] item in FileChunks(path))
                    {
                        byte[] array4 = (byte[])item[0];
                        byte[] array5 = new byte[array4.Length];
                        if ((bool)item[1])
                        {
                            array5 = cryptoTransform.TransformFinalBlock(array4, 0, array4.Length);
                        }
                        else
                        {
                            cryptoTransform.TransformBlock(array4, 0, array4.Length, array5, 0);
                        }

                        hMACSHA.TransformBlock(array5, 0, array5.Length, null, 0);
                        fileStream.Write(array5, 0, array5.Length);
                    }

                    hMACSHA.TransformFinalBlock(new byte[0], 0, 0);
                    byte[] hash = hMACSHA.Hash;
                    fileStream.Write(hash, 0, hash.Length);
                    cryptoTransform.Dispose();
                    rijndaelManaged.Dispose();
                    hMACSHA.Dispose();
                }

                return text;
            }
            catch (ArgumentException exception)
            {
                ErrorHandler(exception);
            }
            catch (CryptographicException exception2)
            {
                ErrorHandler(exception2);
            }
            catch (UnauthorizedAccessException exception3)
            {
                ErrorHandler(exception3);
            }
            catch (IOException exception4)
            {
                ErrorHandler(exception4);
            }

            return null;
        }

        public string DecryptFile(string path, string password = null)
        {
            byte[] array = new byte[saltLen];
            byte[] array2 = new byte[ivLen];
            byte[] array3 = new byte[macLen];
            try
            {
                using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    fileStream.Read(array, 0, saltLen);
                    fileStream.Read(array2, 0, ivLen);
                    fileStream.Seek(new FileInfo(path).Length - macLen, SeekOrigin.Begin);
                    fileStream.Read(array3, 0, macLen);
                }

                byte[][] array4 = Keys(array, password);
                byte[] key = array4[0];
                byte[] key2 = array4[1];
                VerifyFile(path, array3, key2);
                string text = Regex.Replace(path, ".enc$", ".dec");
                using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
                {
                    RijndaelManaged rijndaelManaged = Cipher(key, array2);
                    ICryptoTransform cryptoTransform = rijndaelManaged.CreateDecryptor();
                    foreach (object[] item in FileChunks(path, saltLen + ivLen, macLen))
                    {
                        byte[] array5 = (byte[])item[0];
                        byte[] array6 = new byte[array5.Length];
                        if ((bool)item[1])
                        {
                            array6 = cryptoTransform.TransformFinalBlock(array5, 0, array5.Length);
                            fileStream2.Write(array6, 0, array6.Length);
                        }
                        else
                        {
                            int count = cryptoTransform.TransformBlock(array5, 0, array5.Length, array6, 0);
                            fileStream2.Write(array6, 0, count);
                        }
                    }

                    cryptoTransform.Dispose();
                    rijndaelManaged.Dispose();
                }

                return text;
            }
            catch (ArgumentException exception)
            {
                ErrorHandler(exception);
            }
            catch (CryptographicException exception2)
            {
                ErrorHandler(exception2);
            }
            catch (UnauthorizedAccessException exception3)
            {
                ErrorHandler(exception3);
            }
            catch (IOException exception4)
            {
                ErrorHandler(exception4);
            }

            return null;
        }

        public void SetMasterKey(byte[] key, bool raw = false)
        {
            try
            {
                if (!raw)
                {
                    key = Convert.FromBase64String(Encoding.ASCII.GetString(key));
                }

                masterkey = key;
            }
            catch (FormatException exception)
            {
                ErrorHandler(exception);
            }
        }

        public void SetMasterKey(string key)
        {
            SetMasterKey(Encoding.ASCII.GetBytes(key));
        }

        public byte[] GetMasterKey(bool raw = false)
        {
            if (masterkey == null)
            {
                ErrorHandler(new ArgumentException("The key is not set!"));
            }
            else if (!raw)
            {
                return Encoding.ASCII.GetBytes(Convert.ToBase64String(masterkey));
            }

            return masterkey;
        }

        public byte[] RandomKeyGen(int keyLen = 32, bool raw = false)
        {
            masterkey = RandomBytes(keyLen);
            if (!raw)
            {
                return Encoding.ASCII.GetBytes(Convert.ToBase64String(masterkey));
            }

            return masterkey;
        }

        protected virtual void ErrorHandler(Exception exception)
        {
            Console.WriteLine(exception.Message);
        }

        private byte[][] Keys(byte[] salt, string password = null)
        {
            byte[] sourceArray;
            if (password != null)
            {
                sourceArray = Kdf.Pbkdf2Sha512(password, salt, keyLen + macKeyLen, keyIterations);
            }
            else
            {
                if (masterkey == null)
                {
                    throw new ArgumentException("No password or key specified!");
                }

                sourceArray = Kdf.HkdfSha256(masterkey, salt, keyLen + macKeyLen);
            }

            byte[][] array = new byte[2][]
            {
                new byte[keyLen],
                new byte[macKeyLen]
            };
            Array.Copy(sourceArray, 0, array[0], 0, keyLen);
            Array.Copy(sourceArray, keyLen, array[1], 0, macKeyLen);
            return array;
        }

        public byte[] RandomBytes(int size)
        {
            byte[] array = new byte[size];
            using (RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider())
            {
                rNGCryptoServiceProvider.GetBytes(array);
            }

            return array;
        }

        private RijndaelManaged Cipher(byte[] key, byte[] iv)
        {
            return new RijndaelManaged
            {
                KeySize = keyLen * 8,
                BlockSize = 128,
                Mode = modes[mode],
                Padding = ((mode == "CFB") ? PaddingMode.None : PaddingMode.PKCS7),
                FeedbackSize = ((mode == "CFB") ? 8 : 128),
                Key = key,
                IV = iv
            };
        }

        private byte[] Sign(byte[] data, byte[] key)
        {
            using HMACSHA256 hMACSHA = new HMACSHA256(key);
            return hMACSHA.ComputeHash(data);
        }

        private byte[] SignFile(string path, byte[] key, int beg = 0, int end = 0)
        {
            using HMACSHA256 hMACSHA = new HMACSHA256(key);
            foreach (object[] item in FileChunks(path, beg, end))
            {
                byte[] array = (byte[])item[0];
                hMACSHA.TransformBlock(array, 0, array.Length, null, 0);
            }

            hMACSHA.TransformFinalBlock(new byte[0], 0, 0);
            return hMACSHA.Hash;
        }

        private void Verify(byte[] data, byte[] mac, byte[] key)
        {
            byte[] mac2 = Sign(data, key);
            if (!ConstantTimeComparison(mac, mac2))
            {
                throw new ArgumentException("MAC verification failed!");
            }
        }

        private void VerifyFile(string path, byte[] mac, byte[] key)
        {
            byte[] mac2 = SignFile(path, key, saltLen, macLen);
            if (!ConstantTimeComparison(mac, mac2))
            {
                throw new ArgumentException("MAC verification failed!");
            }
        }

        private IEnumerable<object[]> FileChunks(string path, int beg = 0, int end = 0)
        {
            using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            int size = 1024;
            end = (int)fs.Length - end;
            int pos = fs.Read(new byte[beg], 0, beg);
            while (pos < end)
            {
                size = ((end - pos > size) ? size : (end - pos));
                byte[] data = new byte[size];
                pos += fs.Read(data, 0, size);
                yield return new object[2]
                {
                    data,
                    pos == end
                };
            }
        }

        private bool ConstantTimeComparison(byte[] mac1, byte[] mac2)
        {
            int num = mac1.Length ^ mac2.Length;
            for (int i = 0; i < mac1.Length && i < mac2.Length; i++)
            {
                num |= mac1[i] ^ mac2[i];
            }

            return num == 0;
        }
    }
}
