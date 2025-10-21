using Abp.Application.Services.Dto;
using AIOService.Core.FormEngine;
using AIOService.Dto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace AIOService.Controllers
{
    [Route("api/Field/[action]/{fieldId}")]
    public class FieldController : AIOServiceControllerBase
    {

        FieldValueMgr _fieldValueMgr;

        public FieldController(
            FieldValueMgr fieldValueMgr
        )
        {
            _fieldValueMgr = fieldValueMgr;
        }

        /// <summary>
        /// 创建数据，返回创建数据的主键
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        public PagedResultDto<JObject> Options([FromRoute] string fieldId, [FromBody] QueryFieldOptionsInput input)
        {
            return _fieldValueMgr.GetOptions(fieldId, input.qryStr, input.relaFilters);
        }
    }
    /// <summary>
    /// 查询字段选项入参
    /// </summary>
    public class QueryFieldOptionsInput
    {
        public string qryStr { get; set; }
        /// <summary>
        /// 级联筛选条件
        /// </summary>
        /// <value></value>
        public List<FilterInput> relaFilters { get; set; }
    }
}
