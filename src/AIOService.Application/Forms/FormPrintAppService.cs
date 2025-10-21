using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using AIOService.Entities;
using AIOService.Forms.Dto;
using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIOService.Forms
{
    // [AbpAuthorize]
    /// <summary>
    /// 表单打印
    /// </summary>
    public class FormPrintAppService : AIOServiceAppServiceBase, IFormPrintAppService
    {
        IFormRepository _formRepo;
        IRepository<FormPrint> _formPrintRepo;
        public FormPrintAppService(IFormRepository formRepo,
             IRepository<FormPrint> formPrintRepo
            )
        {
            _formRepo = formRepo;
            _formPrintRepo = formPrintRepo;
        }


        public FormPrintDto Get(EntityDto<int> input)
        {
            return ObjectMapper.Map<FormPrintDto>(_formPrintRepo.Get(input.Id));
        }

        public PagedResultDto<FormPrintDto> GetAll(PagedAndSortedResultRequestDto input)
        {
            throw new NotImplementedException();
        }
        public List<FormPrint> GetAllByFormId(string formId)
        {
            return _formPrintRepo.GetAllList(i => i.FormId == formId);
        }


        public FormPrintDto Create(FormPrintDto input)
        {
            return ObjectMapper.Map<FormPrintDto>(_formPrintRepo.Insert(ObjectMapper.Map<FormPrint>(input)));
        }

        public FormPrintDto Update(FormPrintDto input)
        {
            return ObjectMapper.Map<FormPrintDto>(_formPrintRepo.Update(ObjectMapper.Map<FormPrint>(input)));
        }

        public void Delete(EntityDto<int> input)
        {
            _formPrintRepo.Delete(input.Id);
        }
    }
}
