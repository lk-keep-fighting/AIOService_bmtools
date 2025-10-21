using System;
using System.IO;

namespace AIOService.Utilities
{
    public class PathManager
    {
        #region directory and file name rules

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetFilePathDefined(string path, string fileName)
        {
            return Path.Combine(path, fileName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="extension"></param>
        /// <returns></returns>
        public static string GetFilePathByExtension(string path, string extension)
        {
            return Path.Combine(path, string.Format("{0}-{1}{2}", GetCurrentTime(), GetUniqueString(), extension));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="mark"></param>
        /// <param name="primaryFileName">file name, absolute or virtual filepath </param>
        /// <returns></returns>
        public static string GetFilePathByMarkName(string path, string mark, string primaryFileName)
        {
            return Path.Combine(path, string.Format("{0}-{1}-{2}-{3}{4}",
                Path.GetFileNameWithoutExtension(mark),
                GetCurrentTime(),
                Path.GetFileNameWithoutExtension(primaryFileName),
                GetUniqueString(),
                Path.GetExtension(mark)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="mark"></param>
        /// <param name="primaryFileName">file name, absolute or virtual filepath </param>
        /// <returns></returns>
        public static string GetFilePathByMark(string path, string mark)
        {
            return Path.Combine(path, string.Format("{0}-{1}-{2}{3}",
                Path.GetFileNameWithoutExtension(mark),
                GetCurrentTime(),
                GetUniqueString(),
                Path.GetExtension(mark)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="mark"></param>
        /// <returns></returns>
        public static string GetFilePathByMarkExtension(string path, string mark)
        {
            return Path.Combine(path, string.Format("{0}-{1}-{2}{3}",
                Path.GetFileNameWithoutExtension(mark),
                GetCurrentTime(),
                GetUniqueString(),
                Path.GetExtension(mark)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="primaryFileName">file name, absolute or virtual filepath</param>
        /// <returns></returns>
        public static string GetFilePathByName(string path, string primaryFileName)
        {
            return Path.Combine(path, string.Format("{0}-{1}-{2}{3}",
                GetCurrentTime(),
                Path.GetFileNameWithoutExtension(primaryFileName),
                GetUniqueString(),
                Path.GetExtension(primaryFileName)));
        }

        public static string CreatePath(string path, string mark)
        {
            string newPath = Path.Combine(path, mark);
            if (!Directory.Exists(newPath))
                Directory.CreateDirectory(newPath);
            return newPath;
        }

        public static string CreateTemporaryPath(string path, string mark)
        {
            return CreatePath(path, string.Format("{0}-{1}-{2}", mark, GetCurrentTime(), GetUniqueString()));
        }

        public static string CreateTemporaryPath(string path)
        {
            return CreatePath(path, string.Format("{0}-{1}", GetCurrentTime(), GetUniqueString()));
        }
        #endregion

        #region public delete method
        public static void DeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
            catch
            {

            }
        }

        public static void DeleteFilesByMark(string path, string mark)
        {
            try
            {
                string extensionMark = Path.GetExtension(mark);
                string fileMark = Path.GetFileNameWithoutExtension(mark);
                if (string.IsNullOrEmpty(extensionMark)
                    || string.IsNullOrEmpty(fileMark))
                    return;

                string[] list = Directory.GetFiles(path, fileMark + "-*", SearchOption.TopDirectoryOnly);

                for (int i = 0; i < list.Length; i++)
                    if (list[i].EndsWith(extensionMark))
                        File.Delete(list[i]);
            }
            catch
            {

            }
        }

        public static void DeleteFilesByMark(string mark, string filePath, bool isRemove)
        {
            try
            {
                string path = Path.GetDirectoryName(filePath);

                if (!isRemove)
                {
                    string extensionMark = Path.GetExtension(mark);
                    string fileMark = Path.GetFileNameWithoutExtension(mark);
                    if (string.IsNullOrEmpty(extensionMark)
                        || string.IsNullOrEmpty(fileMark))
                        return;

                    string[] list = Directory.GetFiles(path, fileMark + "-*", SearchOption.TopDirectoryOnly);

                    for (int i = 0; i < list.Length; i++)
                        if (list[i].EndsWith(extensionMark)
                            && !list[i].Equals(filePath))
                            File.Delete(list[i]);
                }
                else
                    DeleteFilesByMark(path, mark);
            }
            catch
            {
            }
        }

        public static void DeletePath(string path)
        {
            try
            {
                if (Directory.Exists(path))
                    Directory.Delete(path, true);
            }

            catch
            {

            }
        }

        public static void DeletePathsByMark(string path, string mark)
        {
            try
            {
                if (string.IsNullOrEmpty(mark))
                    return;

                string[] list = Directory.GetDirectories(path, mark + "-*", SearchOption.TopDirectoryOnly);

                for (int i = 0; i < list.Length; i++)
                    Directory.Delete(list[i], true);
            }
            catch
            {

            }
        }

        public static void DeletePathsByMark(string childPath, string mark, bool isRemove)
        {
            try
            {
                if (string.IsNullOrEmpty(mark))
                    return;

                string path = Path.GetDirectoryName(childPath);

                if (!isRemove)
                {
                    string[] list = Directory.GetDirectories(path, mark + "-*", SearchOption.TopDirectoryOnly);

                    for (int i = 0; i < list.Length; i++)
                        if (!list[i].Equals(childPath))
                            Directory.Delete(list[i], true);
                }
                else
                    DeletePathsByMark(path, mark);
            }
            catch
            {

            }

        }
        #endregion

        #region public method

        public static string GetPath()
        {
            return "";
        }

        public static string GetAbsoluteFilePath(string virtualFile)
        {
            return Path.Combine(GetPath(), virtualFile);
        }

        public static string GetVirtualFilePath(string absoluteFile)
        {
            if (string.IsNullOrEmpty(absoluteFile))
                return absoluteFile;
            return absoluteFile.Remove(0, GetPath().ToCharArray().Length);
        }

        public static string GetTempPath()
        {
            return CreatePath(GetPath(), "Temp");
        }

        /// <summary>
        /// tested
        /// </summary>
        /// <param name="fileName">upload filename</param>
        /// <param name="mark"></param>
        /// <returns></returns>
        public static string GetTempFilePathByName(string fileName, string mark = null)
        {
            if (string.IsNullOrEmpty(mark))
                return GetFilePathByName(GetTempPath(), fileName);
            else
            {
                return GetFilePathByMarkName(GetTempPath(), mark, fileName);
            }
        }

        /// <summary>
        /// tested
        /// </summary>
        /// <param name="mark"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetTempFilePathByMark(string mark, string fileName = null)
        {
            if (string.IsNullOrEmpty(fileName))
                return GetFilePathByMark(GetTempPath(), mark);
            else
            {
                return GetFilePathByMarkName(GetTempPath(), mark, fileName);
            }
        }
        #endregion

        public static string GetCurrentTime()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        public static string GetUniqueString()
        {
            return Guid.NewGuid().ToString();
        }

    }

    public class CustomerPath
    {
        public static class App_Data
        {
            public static string GetPath()
            {
                return Path.Combine(PathManager.GetPath(), "App_Data");
            }

            public static class A
            {
                public static string GetPath()
                {
                    return Path.Combine(App_Data.GetPath(), "A");
                }

                public class A1
                {
                    public static string GetPath()
                    {
                        return Path.Combine(A.GetPath(), "A1");
                    }

                    #region template file
                    public const string TemplateFile = "Template.xlsx";
                    #endregion

                    #region upload file
                    public const string UploadMark = "Upload.xlsx";
                    #endregion

                    #region temprorary path
                    public const string GenerateMark = "Generate";
                    #endregion

                    #region generate file
                    public const string generateFile1Mark = "GenerateFile-{0}-{1}.xlsx";
                    public const string generateFile2Mark = "GenerateFile.xlsx";
                    #endregion
                }

                public class A2
                {
                    public static string GetPath()
                    {
                        return Path.Combine(A.GetPath(), "A1");
                    }
                }
            }

            public static class B
            {
                public static string GetPath()
                {
                    return Path.Combine(App_Data.GetPath(), "B");
                }
            }
        }
    }
}



