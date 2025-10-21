using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace AIOService.Utilities
{
    public class FileHelper
    {
        /// <summary>
        /// 从文件中读取所有内容。（如果文件不存在，返回空字符串）。
        ///<para>filePath：完整路径，如D:\Temp\Temp.json</para>
        /// </summary>
        /// <returns></returns>
        public static string Read(string filePath, Encoding encoding = null)
        {
            if (File.Exists(filePath))
            {
                if (encoding == null)
                {
                    encoding = Encoding.UTF8;
                }
                return File.ReadAllText(filePath, encoding);
            }
            return "";
        }
        /// <summary>
        /// 往文件中写内容。（如果文件已存在，则会删除文件再创建。反之直接创建文件）
        /// </summary>
        /// <Param name="filePath">完整路径，如D:\Temp\Temp.json</Param>
        /// <Param name="content">内容。可以\r\n换行。</Param>
        /// <returns></returns>
        public static bool Write(string filePath, string content, Encoding encoding = null)
        {
            if (filePath.StartsWith("~") || filePath.StartsWith("/"))
            {
                //filePath = AppDomain.CurrentDomain.RelativeSearchPath
            }
            File.Delete(filePath);
            using (var fs = new FileStream(filePath, FileMode.Append, FileAccess.Write))
            {
                if (encoding == null)
                {
                    encoding = Encoding.UTF8;
                }
                using (var sw = new StreamWriter(fs, encoding))
                {
                    sw.Write(content);
                    sw.Flush();
                }
            }
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fromDir"></param>
        /// <param name="toDir"></param>
        public static bool Copy(string fromDir, string toDir)
        {
            DirectoryInfo source = new DirectoryInfo(fromDir);
            DirectoryInfo target = new DirectoryInfo(toDir);
            return Copy(source, target);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        public static bool Copy(DirectoryInfo from, DirectoryInfo to)
        {
            if (to.FullName.StartsWith(from.FullName, StringComparison.CurrentCultureIgnoreCase))
            {
                throw new Exception("父目录不能拷贝到子目录！");
            }

            if (!from.Exists)
            {
                return false;
            }

            if (!to.Exists)
            {
                to.Create();
            }

            FileInfo[] files = from.GetFiles();

            for (int i = 0; i < files.Length; i++)
            {
                File.Copy(files[i].FullName, Path.Combine(to.FullName, files[i].Name), true);
            }
            DirectoryInfo[] dirs = from.GetDirectories();

            for (int j = 0; j < dirs.Length; j++)
            {
                Copy(dirs[j].FullName, Path.Combine(to.FullName, dirs[j].Name));
            }
            return true;
        }
        /// <summary>
        /// 根据完整文件路径获取FileStream
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static FileStream ReadStream(string fileName)
        {
            FileStream fileStream = null;
            if (!string.IsNullOrEmpty(fileName) && File.Exists(fileName))
            {
                fileStream = new FileStream(fileName, FileMode.Open);
            }
            return fileStream;
        }

        public static string GetFilesMD5Hash(Stream stream)
        {
            byte[] hash;
            using (IncrementalHash hasher = IncrementalHash.CreateHash(HashAlgorithmName.MD5))
            {
                byte[] retVal;
                using (MD5 md5 = MD5.Create())
                {
                    retVal = md5.ComputeHash(stream);
                }
                hasher.AppendData(retVal);

                hash = hasher.GetHashAndReset();
            }
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hash)
            {
                sb.Append(string.Format("{0:X2}", b));
            }
            return sb.ToString();
        }

        public static Dictionary<string, string> GetMimeTypes()
        {
            return new Dictionary<string, string>
            {
          { ".3gp"   , "video/3gpp"                                                    },
          { ".a"     , "application/octet-stream"                                      },
          { ".ai"    , "application/postscript"                                        },
          { ".aif"   , "audio/x-aiff"                                                  },
          { ".aiff"  , "audio/x-aiff"                                                  },
          { ".asc"   , "application/pgp-signature"                                     },
          { ".asf"   , "video/x-ms-asf"                                                },
          { ".asm"   , "text/x-asm"                                                    },
          { ".asx"   , "video/x-ms-asf"                                                },
          { ".atom"  , "application/atom+xml"                                          },
          { ".au"    , "audio/basic"                                                   },
          { ".avi"   , "video/x-msvideo"                                               },
          { ".bat"   , "application/x-msdownload"                                      },
          { ".bin"   , "application/octet-stream"                                      },
          { ".bmp"   , "image/bmp"                                                     },
          { ".bz2"   , "application/x-bzip2"                                           },
          { ".c"     , "text/x-c"                                                      },
          { ".cab"   , "application/vnd.ms-cab-compressed"                             },
          { ".cc"    , "text/x-c"                                                      },
          { ".chm"   , "application/vnd.ms-htmlhelp"                                   },
          { ".class" ,  "application/octet-stream"                                     },
          { ".com"   , "application/x-msdownload"                                      },
          { ".conf"  , "text/plain"                                                    },
          { ".cpp"   , "text/x-c"                                                      },
          { ".crt"   , "application/x-x509-ca-cert"                                    },
          { ".css"   , "text/css"                                                      },
          { ".csv"   , "text/csv"                                                      },
          { ".cxx"   , "text/x-c"                                                      },
          { ".deb"   , "application/x-debian-package"                                  },
          { ".der"   , "application/x-x509-ca-cert"                                    },
          { ".diff"  , "text/x-diff"                                                   },
          { ".djv"   , "image/vnd.djvu"                                                },
          { ".djvu"  , "image/vnd.djvu"                                                },
          { ".dll"   , "application/x-msdownload"                                      },
          { ".dmg"   , "application/octet-stream"                                      },
          { ".doc"   , "application/msword"                                            },
          { ".dot"   , "application/msword"                                            },
          { ".dtd"   , "application/xml-dtd"                                           },
          { ".dvi"   , "application/x-dvi"                                             },
          { ".ear"   , "application/java-archive"                                      },
          { ".eml"   , "message/rfc822"                                                },
          { ".eps"   , "application/postscript"                                        },
          { ".exe"   , "application/x-msdownload"                                      },
          { ".f"     , "text/x-fortran"                                                },
          { ".f77"   , "text/x-fortran"                                                },
          { ".f90"   , "text/x-fortran"                                                },
          { ".flv"   , "video/x-flv"                                                   },
          { ".for"   , "text/x-fortran"                                                },
          { ".gem"   , "application/octet-stream"                                      },
          { ".gemspec",  "text/x-script.ruby"                                          },
          { ".gif"   , "image/gif"                                                     },
          { ".gz"    , "application/x-gzip"                                            },
          { ".h"     , "text/x-c"                                                      },
          { ".hh"    , "text/x-c"                                                      },
          { ".htm"   , "text/html"                                                     },
          { ".html"  , "text/html"                                                     },
          { ".ico"   , "image/vnd.microsoft.icon"                                      },
          { ".ics"   , "text/calendar"                                                 },
          { ".ifb"   , "text/calendar"                                                 },
          { ".iso"   , "application/octet-stream"                                      },
          { ".jar"   , "application/java-archive"                                      },
          { ".java"  , "text/x-java-source"                                            },
          { ".jnlp"  , "application/x-java-jnlp-file"                                  },
          { ".jpeg"  , "image/jpeg"                                                    },
          { ".jpg"   , "image/jpeg"                                                    },
          { ".js"    , "application/javascript;charset=utf-8"                          },
          { ".json"  , "application/json"                                              },
          { ".log"   , "text/plain;charset=utf-8"                                      },
          { ".m3u"   , "audio/x-mpegurl"                                               },
          { ".m4v"   , "video/mp4"                                                     },
          { ".man"   , "text/troff"                                                    },
          { ".mathml",  "application/mathml+xml"                                       },
          { ".mbox"  , "application/mbox"                                              },
          { ".mdoc"  , "text/troff"                                                    },
          { ".me"    , "text/troff"                                                    },
          { ".mid"   , "audio/midi"                                                    },
          { ".midi"  , "audio/midi"                                                    },
          { ".mime"  , "message/rfc822"                                                },
          { ".mml"   , "application/mathml+xml"                                        },
          { ".mng"   , "video/x-mng"                                                   },
          { ".mov"   , "video/quicktime"                                               },
          { ".mp3"   , "audio/mpeg"                                                    },
          { ".mp4"   , "video/mp4"                                                     },
          { ".mp4v"  , "video/mp4"                                                     },
          { ".mpeg"  , "video/mpeg"                                                    },
          { ".mpg"   , "video/mpeg"                                                    },
          { ".ms"    , "text/troff"                                                    },
          { ".msi"   , "application/x-msdownload"                                      },
          { ".odp"   , "application/vnd.oasis.opendocument.presentation"               },
          { ".ods"   , "application/vnd.oasis.opendocument.spreadsheet"                },
          { ".odt"   , "application/vnd.oasis.opendocument.text"                       },
          { ".ogg"   , "application/ogg"                                               },
          { ".p"     , "text/x-pascal"                                                 },
          { ".pas"   , "text/x-pascal"                                                 },
          { ".pbm"   , "image/x-portable-bitmap"                                       },
          { ".pdf"   , "application/pdf"                                               },
          { ".pem"   , "application/x-x509-ca-cert"                                    },
          { ".pgm"   , "image/x-portable-graymap"                                      },
          { ".pgp"   , "application/pgp-encrypted"                                     },
          { ".pkg"   , "application/octet-stream"                                      },
          { ".pl"    , "text/x-script.perl"                                            },
          { ".pm"    , "text/x-script.perl-module"                                     },
          { ".png"   , "image/png"                                                     },
          { ".pnm"   , "image/x-portable-anymap"                                       },
          { ".ppm"   , "image/x-portable-pixmap"                                       },
          { ".pps"   , "application/vnd.ms-powerpoint"                                 },
          { ".ppt"   , "application/vnd.ms-powerpoint"                                 },
          { ".ps"    , "application/postscript"                                        },
          { ".psd"   , "image/vnd.adobe.photoshop"                                     },
          { ".py"    , "text/x-script.python"                                          },
          { ".qt"    , "video/quicktime"                                               },
          { ".ra"    , "audio/x-pn-realaudio"                                          },
          { ".rake"  , "text/x-script.ruby"                                            },
          { ".ram"   , "audio/x-pn-realaudio"                                          },
          { ".rar"   , "application/x-rar-compressed"                                  },
          { ".rb"    , "text/x-script.ruby"                                            },
          { ".rdf"   , "application/rdf+xml"                                           },
          { ".roff"  , "text/troff"                                                    },
          { ".rpm"   , "application/x-redhat-package-manager"                          },
          { ".rss"   , "application/rss+xml"                                           },
          { ".rtf"   , "application/rtf"                                               },
          { ".ru"    , "text/x-script.ruby"                                            },
          { ".s"     , "text/x-asm"                                                    },
          { ".sgm"   , "text/sgml"                                                     },
          { ".sgml"  , "text/sgml"                                                     },
          { ".sh"    , "application/x-sh"                                              },
          { ".sig"   , "application/pgp-signature"                                     },
          { ".snd"   , "audio/basic"                                                   },
          { ".so"    , "application/octet-stream"                                      },
          { ".svg"   , "image/svg+xml"                                                 },
          { ".svgz"  , "image/svg+xml"                                                 },
          { ".swf"   , "application/x-shockwave-flash"                                 },
          { ".t"     , "text/troff"                                                    },
          { ".tar"   , "application/x-tar"                                             },
          { ".tbz"   , "application/x-bzip-compressed-tar"                             },
          { ".tcl"   , "application/x-tcl"                                             },
          { ".tex"   , "application/x-tex"                                             },
          { ".texi"  , "application/x-texinfo"                                         },
          { ".texinfo",  "application/x-texinfo"                                       },
          { ".text"  , "text/plain"                                                    },
          { ".tif"   , "image/tiff"                                                    },
          { ".tiff"  , "image/tiff"                                                    },
          { ".torrent",  "application/x-bittorrent"                                    },
          { ".tr"    , "text/troff"                                                    },
          { ".txt"   , "text/plain"                                                    },
          { ".vcf"   , "text/x-vcard"                                                  },
          { ".vcs"   , "text/x-vcalendar"                                              },
          { ".vrml"  , "model/vrml"                                                    },
          { ".war"   , "application/java-archive"                                      },
          { ".wav"   , "audio/x-wav"                                                   },
          { ".wma"   , "audio/x-ms-wma"                                                },
          { ".wmv"   , "video/x-ms-wmv"                                                },
          { ".wmx"   , "video/x-ms-wmx"                                                },
          { ".wrl"   , "model/vrml"                                                    },
          { ".wsdl"  , "application/wsdl+xml"                                          },
          { ".xbm"   , "image/x-xbitmap"                                               },
          { ".xhtml" ,  "application/xhtml+xml"                                        },
          { ".xls"   , "application/vnd.ms-excel"                                      },
          { ".xml"   , "application/xml"                                               },
          { ".xpm"   , "image/x-xpixmap"                                               },
          { ".xsl"   , "application/xml"                                               },
          { ".xslt"  , "application/xslt+xml"                                          },
          { ".yaml"  , "text/yaml"                                                     },
          { ".yml"   , "text/yaml"                                                     },
          { ".xlsx"   , "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"                                                     },
          { ".zip"   , "application/zip"                                               }
            };
        }
        /// <summary>
        /// 判断MigrationScripts文件夹是否存在
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static bool IsFolderExists(string filePath)
        {
            return Directory.Exists(filePath);
        }
        /// <summary>
        /// 获得目录下所有文件或指定文件类型文件(包含所有子文件夹)
        /// </summary>
        /// <param name="path">文件夹路径</param>
        /// <param name="extName">扩展名可以多个 例如 .mp3.wma.rm</param>
        /// <returns>List<FileInfo></returns>
        public static List<FileInfo> getFile(string path, string extName, List<FileInfo> lst)
        {
            try
            {
                string[] dir = Directory.GetDirectories(path); //文件夹列表  
                DirectoryInfo fdir = new DirectoryInfo(path);
                FileInfo[] file = fdir.GetFiles();
                if (file.Length != 0 || dir.Length != 0) //当前目录文件或文件夹不为空          
                {
                    foreach (FileInfo f in file) //显示当前目录所有文件  
                    {
                        if (extName.ToLower().IndexOf(f.Extension.ToLower()) >= 0)
                        {
                            lst.Add(f);
                        }
                    }
                }
                return lst;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //迁移文件
        public static bool MoveFile(FileInfo file, string filePath, string fileName)
        {
            try
            {
                file.MoveTo(filePath + "\\" + fileName);   //将文件迁入到Back文件夹中
            }
            // 捕捉异常.
            catch (IOException copyError)
            {
                return false;
            }
            return true;
        }
    }
}
