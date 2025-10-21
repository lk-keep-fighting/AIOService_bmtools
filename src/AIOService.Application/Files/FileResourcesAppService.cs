using System;
using System.Collections.Generic;
using System.Text;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Entities;
using Abp.Domain.Repositories;
using AIOService.Files.Dto;
using AIOService.IRepositories;

namespace AIOService.Files
{
  public  class FileResourceAppService : AIOServiceAppServiceBase, IFileResourcesAppService
    {
        // IRepository<FileResource, string> _fileResourcesRepo;
        IFileResourcesRepository _fileResRepo;
        public FileResourceAppService(IFileResourcesRepository fileResRepo)
        {
            _fileResRepo = fileResRepo;
        }
        public FileResourceDto Create(FileResourceDto input)
        {
            input.CreationTime = DateTime.Now;
            input.LastModificationTime = DateTime.Now;
            var res = _fileResRepo.Insert(ObjectMapper.Map<FileResource>(input));
            return ObjectMapper.Map<FileResourceDto>(res);
        }

        public void Delete(EntityDto<string> input)
        {
            _fileResRepo.Delete(input.Id);
        }

        public FileResourceDto Get(EntityDto<string> input)
        {
            FileResource res=new FileResource();
            try
            {
                res = _fileResRepo.Get(input.Id);
            }
            catch (Exception)
            { 
            }
            return ObjectMapper.Map<FileResourceDto>(res);
        }

        public PagedResultDto<FileResourceDto> GetAll(QueryInput input)
        {
            var res = _fileResRepo.GetAllList();
            return ObjectMapper.Map<PagedResultDto<FileResourceDto>>(res);
        }

        public FileResourceDto Update(FileResourceDto input)
        {
            var res = _fileResRepo.Update(ObjectMapper.Map<FileResource>(input));
            return ObjectMapper.Map<FileResourceDto>(res);
        }
    }
}
