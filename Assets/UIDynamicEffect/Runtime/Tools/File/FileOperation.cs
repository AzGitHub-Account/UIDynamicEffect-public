using System.IO;
using System.Text;

namespace UIDynamicEffect.Runtime
{
    public static class FileOperation
    {
#if UNITY_EDITOR
        public static bool Write2File(string path, string content)
        {
            // EnsureFileExists(path);
            EnsureDirectoryExists(path);
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read))
            using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
            {
                sw.WriteLine(content);
            }
            Log.Normal("[FileOperation] write file: " + path);
            return true;
        }


        public static string ReadFile(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }
            return File.ReadAllText(path);
        }

        public static void WriteAllBytes2File(string path, byte[] bytes)
        {
            EnsureDirectoryExists(path);
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read))
            {
                fs.Write(bytes);
            }
            Log.Normal("[FileOperation] write all bytes to file: " + path);
        }

        public static byte[] ReadFileAllBytes(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }
            return File.ReadAllBytes(path);
        }

        public static void EnsureFileExists(string path)
        {
            if (!File.Exists(path))
            {
                EnsureDirectoryExists(path);
                // #if UNITY_EDITOR
                using (File.Create(path))
                {
                    UnityEditor.AssetDatabase.Refresh();
                }
                // #endif
            }
        }

        public static void EnsureDirectoryExists(string path)
        {
            var directorypath = Path.GetDirectoryName(path);
            if (!Directory.Exists(directorypath))
            {
                Directory.CreateDirectory(directorypath);
                Log.Err("[FileOperation] Directory does not exist! create it :" + path);
            }
        }

        public static bool FileExists(string path)
        {
            return File.Exists(path);
        }

        public static void DeleteFile(string path)
        {
            if (File.Exists(path))
                File.Delete(path);

            path = string.Format(ConstPath.STRING_FORMAT_META_SUFFIX, path);
            if (File.Exists(path))
                File.Delete(path);

            Log.Warn("[FileOperation] Delete file : " + path);

            UnityEditor.AssetDatabase.Refresh();
        }
#endif
    }
}