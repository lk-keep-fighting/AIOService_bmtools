using AIOService.Core.FormEngine;
using AIOService.Dto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace AIOService.Controllers
{
    [Route("api/meta-data/field/{fieldId}")]
    public class FieldMetaDataController : AIOServiceControllerBase
    {

        FormMgr _formMgr;

        public FieldMetaDataController(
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
        [HttpGet]
        public FormFieldDtoToUI Get([FromRoute] string fieldId)
        {
            return AutoMapper.Mapper.Map<FormFieldDtoToUI>(_formMgr.GetField(fieldId));
        }
    }
}
