using AIOService.Core.FormEngine;
using AIOService.Dto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace AIOService.Controllers
{
    [Route("api/meta-data/form")]
    public class FormMetaDataController : AIOServiceControllerBase
    {

        FormMgr _formMgr;

        public FormMetaDataController(
             FormMgr formMgr
        )
        {
            _formMgr = formMgr;
        }

        /// <summary>
        /// 创建数据，返回创建数据的主键
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet("/add/{formId}")]
        public FormDtoToUI Get([FromRoute] string formId)
        {
            return AutoMapper.Mapper.Map<FormDtoToUI>(_formMgr.GetFormAndFields(formId));
        }
        [HttpGet("/list")]
        public FormDtoToUI Get()
        {
            return AutoMapper.Mapper.Map<FormDtoToUI>(_formMgr.FormRepo.GetAll());
        }
    }
}
