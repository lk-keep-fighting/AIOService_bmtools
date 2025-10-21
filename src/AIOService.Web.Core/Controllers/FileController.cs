using Abp.Domain.Repositories;
using Abp.UI;
using AIOService.Configuration;
using AIOService.Entities;
using AIOService.Utilities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AIOService.Controllers
{
    [Route("api/[controller]/[action]")]
    public class FileController : AIOServiceControllerBase
    {
        private IHostingEnvironment hostingEnv;
        private readonly IConfigurationRoot _appConfiguration;
        IRepository<FileResource, string> _fileResourceRepository;

        public FileController(IHostingEnvironment env, IRepository<FileResource, string> fileResourceRepository)
        {
            this.hostingEnv = env;
            _fileResourceRepository = fileResourceRepository;
            _appConfiguration = env.GetAppConfiguration();
        }
        [HttpPost]
        public async Task<List<FileResource>> UpLoad()
        {
            IFormFileCollection files = null;
            try
            {
                files = Request.Form.Files;
            }
            catch
            {
                throw new UserFriendlyException("上传文件不能为空!");
            }
            if (files != null && files.Count > 0)
            {
                var allMaxSize = _appConfiguration["File:AllFileMaxSize"];
                var singleMaxSize = _appConfiguration["File:SingleFileMaxSize"];
                var savePath = _appConfiguration["File:SavePath"];

                var allSize = files.Sum(f => f.Length);
                if (allMaxSize != "0" && allSize > int.Parse(allMaxSize) * 1024 * 1024)
                {
                    string info = "单次上传文件过大！单次上传文件不能超过[" + allMaxSize + "]M,当前为[" + (allSize / 1024 * 1024) + "]M";
                    throw new UserFriendlyException(info);
                }
                var singleMaxFiles = files.Where(f => f.Length > int.Parse(singleMaxSize) * 1024 * 1024).ToList();
                if (singleMaxSize != "0" && singleMaxFiles.Count > 0)
                {
                    string info = "单个文件过大！单个文件不能超过[" + singleMaxSize + "]M,文件[" + singleMaxFiles[0].FileName + "]为[" + (singleMaxFiles[0].Length / 1024) + "]M";
                    throw new UserFriendlyException(info);
                }
                // if (Directory.Exists(savePath) == false)//启动时已经做了检查自动创建
                // {
                //     Directory.CreateDirectory(savePath);
                // }

                List<FileResource> retFileResource = new List<FileResource>();
                foreach (var f in files)
                {
                    string id = Guid.NewGuid().ToString();

                    string name = Path.GetFileNameWithoutExtension(f.FileName);
                    string extension = Path.GetExtension(f.FileName);
                    var fileName = name + "__" + id + extension;
                    string saveFilePath = savePath + "/" + fileName;

                    using (FileStream fs = System.IO.File.Create(saveFilePath))
                    {
                        await f.CopyToAsync(fs);
                    }

                    var fileresource = new FileResource()
                    {
                        Id = id,
                        Name = f.FileName,
                        FilePath = saveFilePath
                    };
                    var ret = _fileResourceRepository.Insert(fileresource);
                    retFileResource.Add(ret);
                }

                return retFileResource;
            }
            else
            {
                throw new UserFriendlyException("上传文件不能为空!");
            }
        }
        [HttpPost]
        public IActionResult DownLoad()
        {
            string fileName = Request.Form["fileName"];
            var savePath = _appConfiguration["File:SavePath"];
            var filePath = savePath + @"\" + fileName;
            if (!System.IO.File.Exists(filePath))
            {
                throw new UserFriendlyException("请求下载的文件不存在!");
            }
            var types = FileHelper.GetMimeTypes();
            var ext = Path.GetExtension(filePath).ToLowerInvariant();
            string contentType = ""; //文件后缀不能为空，上传同样
            if (types.Keys.Contains(ext))
            {
                contentType = types[ext];
            }
            FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return File(stream, contentType, Path.GetFileName(filePath));
        }

        [HttpGet]
        public FileStreamResult DownLoad(string fileName)
        {
            var savePath = _appConfiguration["File:SavePath"];
            var filePath = savePath + @"\" + fileName;
            if (!System.IO.File.Exists(filePath))
            {
                throw new UserFriendlyException("请求下载的文件不存在!");
            }
            var types = FileHelper.GetMimeTypes();
            var ext = Path.GetExtension(filePath).ToLowerInvariant();
            string contentType = "";//文件后缀不能为空，上传同样
            if (types.Keys.Contains(ext))
            {
                contentType = types[ext];
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                stream.CopyTo(memory);
            }
            memory.Position = 0;
            FileStreamResult file = new FileStreamResult(memory, contentType);
            file.FileDownloadName = fileName;
            return file;
        }
    }
}
